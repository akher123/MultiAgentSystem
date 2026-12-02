namespace MultiAgent.App.Models;

public sealed class AgentResult
{
    public required string AgentName { get; init; }

    public required string Output { get; init; }

    public required bool Success { get; init; }

    public string ErrorMessage { get; init; } = string.Empty;
}