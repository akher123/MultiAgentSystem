using MultiAgent.App.Configuration;
using MultiAgent.App.Models;
using MultiAgent.App.Planning;

namespace MultiAgent.App.Tests;

public class WorkflowPlanValidatorTests
{
    private static PlannerOptions DefaultOptions() => new();

    [Fact]
    public void Validate_accepts_standard_three_step_plan()
    {
        var plan = new WorkflowPlan
        {
            TaskType = "general",
            AgentNamesInOrder = [AgentRegistry.Research, AgentRegistry.Analysis, AgentRegistry.Report],
        };

        var result = WorkflowPlanValidator.Validate(plan, DefaultOptions());

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void Validate_rejects_unknown_agent()
    {
        var plan = new WorkflowPlan
        {
            TaskType = "general",
            AgentNamesInOrder = ["Unknown Agent"],
        };

        var result = WorkflowPlanValidator.Validate(plan, DefaultOptions());

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.Contains("Unknown Agent"));
    }

    [Fact]
    public void Validate_rejects_too_many_steps()
    {
        var options = new PlannerOptions { MaxSubtasks = 2 };
        var plan = new WorkflowPlan
        {
            TaskType = "general",
            AgentNamesInOrder =
            [
                AgentRegistry.Research,
                AgentRegistry.Analysis,
                AgentRegistry.Report,
            ],
        };

        var result = WorkflowPlanValidator.Validate(plan, options);

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_rejects_unsupported_task_type()
    {
        var plan = new WorkflowPlan
        {
            TaskType = "custom-pipeline",
            AgentNamesInOrder = [AgentRegistry.Research],
        };

        var result = WorkflowPlanValidator.Validate(plan, DefaultOptions());

        Assert.False(result.IsValid);
    }
}