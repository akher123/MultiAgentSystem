namespace MultiAgent.App.Tools.Approval;

public sealed class ConsoleConsequentialActionApprover : IConsequentialActionApprover
{
    public bool TryApprove(string toolName, string agentName, string actionSummary)
    {
        Console.WriteLine();
        Console.WriteLine("=== TOOL APPROVAL REQUIRED ===");
        Console.WriteLine($"Agent: {agentName}");
        Console.WriteLine($"Tool: {toolName}");
        Console.WriteLine(actionSummary);
        Console.Write("Approve this action? (y/n): ");

        var response = Console.ReadLine();
        return string.Equals(response, "y", StringComparison.OrdinalIgnoreCase)
               || string.Equals(response, "yes", StringComparison.OrdinalIgnoreCase);
    }
}