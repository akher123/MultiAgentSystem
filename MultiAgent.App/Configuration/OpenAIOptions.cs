namespace MultiAgent.App.Configuration;

public sealed class OpenAIOptions
{
    public const string SectionName = "OpenAI";

    public string? ApiKey { get; set; }

    public string Model { get; set; } = "gpt-4o-mini";

    public int MaxOutputTokens { get; set; } = 800;

    public int RequestTimeoutSeconds { get; set; } = 90;
}