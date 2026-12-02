namespace MultiAgent.App.Tools;

public sealed class ToolInvocationContext
{
    public required string AgentName { get; init; }

    public Guid CorrelationId { get; init; } = Guid.Empty;
}