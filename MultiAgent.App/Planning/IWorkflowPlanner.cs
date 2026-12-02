using MultiAgent.App.Models;

namespace MultiAgent.App.Planning;

public interface IWorkflowPlanner
{
    string Name { get; }

    Task<PlannerResult> CreatePlanAsync(
        string userTask,
        CancellationToken cancellationToken = default);
}