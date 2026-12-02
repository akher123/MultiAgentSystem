using MultiAgent.App.Agents;
using MultiAgent.App.Configuration;
using MultiAgent.App.Logging;
using MultiAgent.App.Messaging;
using MultiAgent.App.Orchestration;
using MultiAgent.App.State;

namespace MultiAgent.App.Tests;

public class StructuredWorkflowTests
{
    [Fact]
    public async Task Orchestrator_records_step_request_and_response_messages()
    {
        var store = new InMemoryWorkflowStateStore();
        var orchestrator = new AgentOrchestrator(
            [new ResearchAgent(), new AnalysisAgent(), new ReportAgent()],
            store,
            new ConsoleWorkflowLogger());

        var run = store.StartWorkflow("Research AI laptops");
        var result = await orchestrator.RunAsync(
            "Research AI laptops",
            [ResearchAgentName()],
            new PlannerOptions(),
            run,
            preludeMessages: null);

        Assert.True(result.Completed);
        Assert.NotEqual(Guid.Empty, result.CorrelationId);
        Assert.Contains(result.Messages, m => m.MessageType == AgentMessageType.UserTask);
        Assert.Contains(result.Messages, m => m.MessageType == AgentMessageType.StepRequest);
        Assert.Contains(result.Messages, m => m.MessageType == AgentMessageType.StepResponse);

        var stored = store.GetRun(run.TaskId);
        Assert.NotNull(stored);
        Assert.Equal(WorkflowRunStatus.Completed, stored!.Status);
        Assert.True(stored.Messages.Count >= result.Messages.Count - 1);
    }

    [Fact]
    public async Task Failed_step_sets_message_failure_reason_and_run_status()
    {
        var store = new InMemoryWorkflowStateStore();
        var orchestrator = new AgentOrchestrator(
            [new ResearchAgent()],
            store);

        var run = store.StartWorkflow("task");
        var result = await orchestrator.RunAsync(
            "task",
            ["Missing Agent"],
            new PlannerOptions(),
            run,
            preludeMessages: null);

        Assert.False(result.Completed);
        Assert.Equal(WorkflowRunStatus.Failed, store.GetRun(run.TaskId)!.Status);
        Assert.False(string.IsNullOrEmpty(result.FailureMessage));
        Assert.Equal("Missing Agent", result.FailedAgentName);
    }

    private static string ResearchAgentName() => "Research Agent";
}