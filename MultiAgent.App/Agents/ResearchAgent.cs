using MultiAgent.App.Models;

namespace MultiAgent.App.Agents;

public sealed class ResearchAgent : IAgent
{
    public string Name => "Research Agent";

    public Task<AgentResult> ExecuteAsync(
        string input,
        CancellationToken cancellationToken = default)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return Task.FromResult(Failed("Operation was canceled."));
        }

        Console.WriteLine($"[{Name}] Running...");

        var output =
            $"""
            [MOCK RESEARCH — demo data only; no web search was performed]

            Task: {input.Trim()}

            Sample findings:
            - Several laptops are marketed for local AI workloads with 16–32 GB RAM.
            - Integrated NPUs and discrete GPUs are commonly compared for inference speed.
            - Battery life and thermals vary widely across form factors.
            """;

        return Task.FromResult(new AgentResult
        {
            AgentName = Name,
            Output = output,
            Success = true,
        });
    }

    private AgentResult Failed(string errorMessage) =>
        new()
        {
            AgentName = Name,
            Output = string.Empty,
            Success = false,
            ErrorMessage = errorMessage,
        };
}