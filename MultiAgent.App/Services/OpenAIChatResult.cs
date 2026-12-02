namespace MultiAgent.App.Services;

public sealed class OpenAIChatResult
{
    public required string Content { get; init; }

    public string Model { get; init; } = string.Empty;

    public int InputTokenCount { get; init; }

    public int OutputTokenCount { get; init; }

    public int TotalTokenCount { get; init; }
}