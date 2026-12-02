using MultiAgent.App.Models;

namespace MultiAgent.App.Planning;

public sealed class MockWorkflowPlanner : IWorkflowPlanner
{
    public string Name => "Planner Agent";

    public Task<PlannerResult> CreatePlanAsync(
        string userTask,
        CancellationToken cancellationToken = default)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return Task.FromResult(new PlannerResult
            {
                Success = false,
                ErrorMessage = "Operation was canceled.",
            });
        }

        Console.WriteLine($"[{Name}] Running... (mock plan)");

        var taskType = userTask.Contains("report", StringComparison.OrdinalIgnoreCase)
            ? "research-report"
            : "general";

        var plan = new WorkflowPlan
        {
            TaskType = taskType,
            AgentNamesInOrder =
            [
                AgentRegistry.Research,
                AgentRegistry.Analysis,
                AgentRegistry.Report,
            ],
        };

        return Task.FromResult(new PlannerResult
        {
            Success = true,
            Plan = plan,
        });
    }
}