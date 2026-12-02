using System.Collections.Concurrent;
using MultiAgent.App.Messaging;

namespace MultiAgent.App.State;

public sealed class InMemoryWorkflowStateStore : IWorkflowStateStore
{
    private readonly ConcurrentDictionary<Guid, WorkflowRunState> _runs = new();

    public WorkflowRunState StartWorkflow(string userTask, Guid? taskId = null)
    {
        var id = taskId ?? Guid.NewGuid();
        var state = new WorkflowRunState
        {
            TaskId = id,
            CorrelationId = id,
            UserTask = userTask,
            Status = WorkflowRunStatus.Running,
        };

        _runs[id] = state;
        return state;
    }

    public void AppendMessage(Guid taskId, AgentMessage message)
    {
        if (_runs.TryGetValue(taskId, out var run))
        {
            lock (run.Messages)
            {
                run.Messages.Add(message);
            }
        }
    }

    public void CompleteWorkflow(Guid taskId, WorkflowRunStatus status, string? failureReason = null)
    {
        if (_runs.TryGetValue(taskId, out var run))
        {
            run.Status = status;
            run.FailureReason = failureReason;
            run.CompletedAt = DateTimeOffset.UtcNow;
        }
    }

    public WorkflowRunState? GetRun(Guid taskId) =>
        _runs.TryGetValue(taskId, out var run) ? run : null;
}