using MultiAgent.App.Services;

namespace MultiAgent.App.Tests.Support;

internal sealed class FakeOpenAIService : IOpenAIService
{
    private readonly Func<string, string, CancellationToken, OpenAIChatResult> _handler;

    public FakeOpenAIService(
        Func<string, string, CancellationToken, OpenAIChatResult>? handler = null)
    {
        _handler = handler ?? ((_, user, _) => new OpenAIChatResult
        {
            Content = $"fake-response-for:{user[..Math.Min(user.Length, 40)]}",
            Model = "fake-model",
            InputTokenCount = 1,
            OutputTokenCount = 2,
            TotalTokenCount = 3,
        });
    }

    public Task<OpenAIChatResult> CompleteChatAsync(
        string systemPrompt,
        string userPrompt,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(_handler(systemPrompt, userPrompt, cancellationToken));
}