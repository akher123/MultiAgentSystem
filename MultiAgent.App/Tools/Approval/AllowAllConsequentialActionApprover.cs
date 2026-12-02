namespace MultiAgent.App.Tools.Approval;

public sealed class AllowAllConsequentialActionApprover : IConsequentialActionApprover
{
    public bool TryApprove(string toolName, string agentName, string actionSummary) => true;
}