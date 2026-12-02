using MultiAgent.App.Models;

namespace MultiAgent.App.Agents;

public sealed class AnalysisAgent : IAgent
{
    public string Name => "Analysis Agent";

    public Task<AgentResult> ExecuteAsync(
        string input,
        CancellationToken cancellationToken = default)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return Task.FromResult(Failed("Operation was canceled."));
        }

        Console.WriteLine($"[{Name}] Running...");

        var summaryLength = input.Length;
        var output =
            $"""
            [MOCK ANALYSIS — derived from mock research text; not AI-generated]

            Reviewed prior step ({summaryLength} characters of input).
            Themes: RAM headroom for models, accelerator choice (NPU vs GPU), and portability trade-offs.
            Mock conclusion: prioritize RAM and cooling if running larger models locally; verify NPU support for lighter workloads.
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