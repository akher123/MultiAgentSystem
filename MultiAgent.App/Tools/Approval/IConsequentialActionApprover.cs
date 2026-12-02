namespace MultiAgent.App.Tools.Approval;

public interface IConsequentialActionApprover
{
    bool TryApprove(string toolName, string agentName, string actionSummary);
}