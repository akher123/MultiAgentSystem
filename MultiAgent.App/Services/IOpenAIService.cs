namespace MultiAgent.App.Services;

public interface IOpenAIService
{
    Task<OpenAIChatResult> CompleteChatAsync(
        string systemPrompt,
        string userPrompt,
        CancellationToken cancellationToken = default);
}