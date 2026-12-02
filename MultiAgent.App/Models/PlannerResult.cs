namespace MultiAgent.App.Models;

public sealed class PlannerResult
{
    public bool Success { get; init; }

    public WorkflowPlan? Plan { get; init; }

    public string ErrorMessage { get; init; } = string.Empty;
}