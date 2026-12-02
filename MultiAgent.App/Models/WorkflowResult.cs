namespace MultiAgent.App.Models;

public sealed class WorkflowResult
{
    public bool Completed { get; init; }

    public string FinalOutput { get; init; } = string.Empty;

    public string? FailedAgentName { get; init; }

    public IReadOnlyList<AgentResult> StepResults { get; init; } = [];
}