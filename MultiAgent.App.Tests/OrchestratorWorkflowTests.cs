using MultiAgent.App.Agents;
using MultiAgent.App.Orchestration;
using MultiAgent.App.Tests.Support;

namespace MultiAgent.App.Tests;

public class OrchestratorWorkflowTests
{
    private static AgentOrchestrator CreateDefaultOrchestrator() =>
      new(
      [
          new ResearchAgent(),
          new AnalysisAgent(),
          new ReportAgent(),
      ]);

    [Fact]
    public async Task NormalTask_runs_all_agents_in_order_and_completes()
    {
        var result = await CreateDefaultOrchestrator().RunAsync("Research AI laptops");

        Assert.True(result.Completed);
        Assert.False(string.IsNullOrWhiteSpace(result.FinalOutput));
        Assert.Equal(3, result.StepResults.Count);
        Assert.Equal("Research Agent", result.StepResults[0].AgentName);
        Assert.Equal("Analysis Agent", result.StepResults[1].AgentName);
        Assert.Equal("Report Agent", result.StepResults[2].AgentName);
        Assert.Contains("demo", result.FinalOutput, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Research_failure_stops_before_later_agents()
    {
        var analysis = new StubAgent("Analysis Agent", (_, _) => StubAgent.Succeed("Analysis Agent", "analysis"));
        var report = new StubAgent("Report Agent", (_, _) => StubAgent.Succeed("Report Agent", "report"));

        var orchestrator = new AgentOrchestrator(
        [
            new StubAgent("Research Agent", (_, _) => StubAgent.Fail("Research Agent")),
            analysis,
            report,
        ]);

        var result = await orchestrator.RunAsync("task");

        Assert.False(result.Completed);
        Assert.Equal("Research Agent", result.FailedAgentName);
        Assert.Single(result.StepResults);
        Assert.Equal(0, analysis.ExecuteCount);
        Assert.Equal(0, report.ExecuteCount);
    }

    [Fact]
    public async Task Analysis_failure_stops_before_report()
    {
        var report = new StubAgent("Report Agent", (_, _) => StubAgent.Succeed("Report Agent", "report"));

        var orchestrator = new AgentOrchestrator(
        [
            new StubAgent("Research Agent", (_, _) => StubAgent.Succeed("Research Agent", "research-out")),
            new StubAgent("Analysis Agent", (_, _) => StubAgent.Fail("Analysis Agent")),
            report,
        ]);

        var result = await orchestrator.RunAsync("task");

        Assert.False(result.Completed);
        Assert.Equal("Analysis Agent", result.FailedAgentName);
        Assert.Equal(2, result.StepResults.Count);
        Assert.Equal(0, report.ExecuteCount);
    }

    [Fact]
    public async Task Cancellation_does_not_complete()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        var result = await CreateDefaultOrchestrator().RunAsync("task", cts.Token);

        Assert.False(result.Completed);
        Assert.Empty(result.FinalOutput);
        Assert.Empty(result.StepResults);
    }

    [Fact]
    public async Task Empty_output_on_success_is_not_completed()
    {
        var orchestrator = new AgentOrchestrator(
        [
            new StubAgent("Research Agent", (_, _) => StubAgent.Succeed("Research Agent", "research")),
            new StubAgent("Analysis Agent", (_, _) => StubAgent.Succeed("Analysis Agent", "analysis")),
            new StubAgent("Report Agent", (_, _) => StubAgent.Succeed("Report Agent", "   ")),
        ]);

        var result = await orchestrator.RunAsync("task");

        Assert.False(result.Completed);
        Assert.Equal("Report Agent", result.FailedAgentName);
        Assert.Equal(3, result.StepResults.Count);
    }

    [Fact]
    public async Task Successful_output_is_passed_to_the_next_agent()
    {
        const string researchOutput = "research-payload";
        var analysis = new StubAgent(
            "Analysis Agent",
            (input, _) => StubAgent.Succeed("Analysis Agent", $"seen:{input}"));

        var orchestrator = new AgentOrchestrator(
        [
            new StubAgent("Research Agent", (_, _) => StubAgent.Succeed("Research Agent", researchOutput)),
            analysis,
            new StubAgent("Report Agent", (input, _) => StubAgent.Succeed("Report Agent", $"report:{input}")),
        ]);

        var result = await orchestrator.RunAsync("user-task");

        Assert.True(result.Completed);
        Assert.Equal(researchOutput, analysis.LastInput);
        Assert.Equal($"seen:{researchOutput}", result.StepResults[1].Output);
    }
}