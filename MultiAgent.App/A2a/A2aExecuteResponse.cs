namespace MultiAgent.App.A2a;

public sealed class A2aExecuteResponse
{
    public required string AgentName { get; init; }

    public bool Success { get; init; }

    public string Output { get; init; } = string.Empty;

    public string? ErrorMessage { get; init; }

    public long DurationMs { get; init; }
}