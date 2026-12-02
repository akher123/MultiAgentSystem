namespace MultiAgent.App.Models;

public sealed class WorkflowPlan
{
    public required string TaskType { get; init; }

    public required IReadOnlyList<string> AgentNamesInOrder { get; init; }
}