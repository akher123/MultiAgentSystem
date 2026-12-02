namespace MultiAgent.App.Logging;

public sealed class WorkflowLogEntry
{
    public required Guid CorrelationId { get; init; }

    public required string Level { get; init; }

    public required string Event { get; init; }

    public required string Message { get; init; }

    public IReadOnlyDictionary<string, string?> Properties { get; init; } =
        new Dictionary<string, string?>();
}