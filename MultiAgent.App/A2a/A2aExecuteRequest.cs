namespace MultiAgent.App.A2a;

public sealed class A2aExecuteRequest
{
    public Guid CorrelationId { get; init; }

    public Guid TaskId { get; init; }

    public required string Input { get; init; }
}