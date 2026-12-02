using MultiAgent.App.Agents;
using MultiAgent.App.Orchestration;

Console.WriteLine("=== Multi-Agent Learning Project ===");
Console.Write("Enter your task: ");

var task = Console.ReadLine();
if (string.IsNullOrWhiteSpace(task))
{
    Console.WriteLine("A task is required. Enter a short description of what you want the workflow to process.");
    return;
}

var orchestrator = new AgentOrchestrator(
[
    new ResearchAgent(),
    new AnalysisAgent(),
    new ReportAgent(),
]);

Console.WriteLine();
Console.WriteLine("[Orchestrator] Workflow started.");

var result = await orchestrator.RunAsync(task);

Console.WriteLine();

if (result.Completed)
{
    Console.WriteLine("=== FINAL REPORT ===");
    Console.WriteLine(result.FinalOutput);
    Console.WriteLine();
    Console.WriteLine("Workflow status: Completed");
    return;
}

if (!string.IsNullOrEmpty(result.FailedAgentName))
{
    Console.WriteLine($"Workflow failed at: {result.FailedAgentName}");
}

var lastStep = result.StepResults.LastOrDefault();
if (lastStep is { Success: false } && !string.IsNullOrEmpty(lastStep.ErrorMessage))
{
    Console.WriteLine(lastStep.ErrorMessage);
}

Console.WriteLine();
Console.WriteLine("Workflow status: Not completed");