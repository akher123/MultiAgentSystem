using System.ClientModel;
using Microsoft.Extensions.Options;
using MultiAgent.App.Configuration;
using OpenAI;
using OpenAI.Chat;

namespace MultiAgent.App.Services;

public sealed class OpenAIService : IOpenAIService
{
    private readonly OpenAIOptions _options;
    private readonly ChatClient _chatClient;

    public OpenAIService(IOptions<OpenAIOptions> options)
    {
        _options = options.Value;

        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            throw new InvalidOperationException(
                "OpenAI API key is not configured. Set the OPENAI_API_KEY environment variable " +
                "or OpenAI:ApiKey in user secrets (see README).");
        }

        var client = new OpenAIClient(_options.ApiKey);
        _chatClient = client.GetChatClient(_options.Model);
    }

    public async Task<OpenAIChatResult> CompleteChatAsync(
        string systemPrompt,
        string userPrompt,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(systemPrompt);
        ArgumentException.ThrowIfNullOrWhiteSpace(userPrompt);

        using var timeoutCts = new CancellationTokenSource(
            TimeSpan.FromSeconds(Math.Max(1, _options.RequestTimeoutSeconds)));
        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
            cancellationToken,
            timeoutCts.Token);

        var completionOptions = new ChatCompletionOptions
        {
            MaxOutputTokenCount = Math.Max(1, _options.MaxOutputTokens),
        };

        try
        {
            var response = await _chatClient.CompleteChatAsync(
                [
                    ChatMessage.CreateSystemMessage(systemPrompt),
                    ChatMessage.CreateUserMessage(userPrompt),
                ],
                completionOptions,
                linkedCts.Token);

            var completion = response.Value;
            var text = ExtractText(completion);

            if (string.IsNullOrWhiteSpace(text))
            {
                throw new InvalidOperationException("The model returned an empty response.");
            }

            var usage = completion.Usage;
            return new OpenAIChatResult
            {
                Content = text,
                Model = _options.Model,
                InputTokenCount = usage?.InputTokenCount ?? 0,
                OutputTokenCount = usage?.OutputTokenCount ?? 0,
                TotalTokenCount = usage?.TotalTokenCount ?? 0,
            };
        }
        catch (OperationCanceledException) when (timeoutCts.IsCancellationRequested)
        {
            throw new TimeoutException(
                $"OpenAI request timed out after {_options.RequestTimeoutSeconds} seconds.");
        }
        catch (ClientResultException ex) when (ex.Status == 429)
        {
            throw new InvalidOperationException(
                "OpenAI rate limit reached. Wait a moment and try again.", ex);
        }
        catch (ClientResultException ex)
        {
            throw new InvalidOperationException(
                $"OpenAI API error ({ex.Status}): {ex.Message}", ex);
        }
    }

    private static string ExtractText(ChatCompletion completion)
    {
        if (!string.IsNullOrWhiteSpace(completion.Refusal))
        {
            return completion.Refusal;
        }

        if (completion.Content is null || completion.Content.Count == 0)
        {
            return string.Empty;
        }

        return string.Concat(
            completion.Content
                .Where(static part => part.Kind == ChatMessageContentPartKind.Text && part.Text is not null)
                .Select(static part => part.Text));
    }
}