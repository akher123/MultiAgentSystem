using MultiAgent.App.Agents;
using MultiAgent.App.Configuration;
using MultiAgent.App.Models;
using MultiAgent.App.Orchestration;
using MultiAgent.App.Planning;
using MultiAgent.App.Tests.Support;

namespace MultiAgent.App.Tests;

public class PlannedWorkflowTests
{
    [Fact]
    public async Task Mock_planner_produces_valid_plan_for_task()
    {
        var planner = new MockWorkflowPlanner();

        var result = await planner.CreatePlanAsync("Prepare a short report on laptops");

        Assert.True(result.Success);
        Assert.NotNull(result.Plan);
        Assert.Equal("research-report", result.Plan.TaskType);
        Assert.Equal(3, result.Plan.AgentNamesInOrder.Count);
    }

    [Fact]
    public async Task Orchestrator_runs_subset_of_agents_from_plan()
    {
        var orchestrator = new AgentOrchestrator(
        [
            new StubAgent("Research Agent", (_, _) => StubAgent.Succeed("Research Agent", "r-out")),
            new StubAgent("Analysis Agent", (_, _) => StubAgent.Succeed("Analysis Agent", "a-out")),
            new StubAgent("Report Agent", (_, _) => StubAgent.Succeed("Report Agent", "final")),
        ]);

        var steps = new[] { AgentRegistry.Research, AgentRegistry.Report };
        var workflow = await orchestrator.RunAsync("task", steps, new PlannerOptions());

        Assert.True(workflow.Completed);
        Assert.Equal("final", workflow.FinalOutput);
        Assert.Equal(2, workflow.StepResults.Count);
        Assert.Equal(AgentRegistry.Research, workflow.StepResults[0].AgentName);
        Assert.Equal(AgentRegistry.Report, workflow.StepResults[1].AgentName);
    }

    [Fact]
    public async Task Invalid_plan_agent_name_fails_at_orchestrator_when_not_validated()
    {
        var orchestrator = new AgentOrchestrator([new ResearchAgent()]);

        var workflow = await orchestrator.RunAsync(
            "task",
            ["Not A Real Agent"],
            new PlannerOptions());

        Assert.False(workflow.Completed);
        Assert.Equal("Not A Real Agent", workflow.FailedAgentName);
    }
}