namespace MultiAgent.App.Logging;

public interface IWorkflowLogger
{
    void Log(WorkflowLogEntry entry);
}