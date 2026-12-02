namespace MultiAgent.App.State;

public interface IWorkflowStateStore
{
    WorkflowRunState StartWorkflow(string userTask, Guid? taskId = null);

    void AppendMessage(Guid taskId, Messaging.AgentMessage message);

    void CompleteWorkflow(Guid taskId, WorkflowRunStatus status, string? failureReason = null);

    WorkflowRunState? GetRun(Guid taskId);
}