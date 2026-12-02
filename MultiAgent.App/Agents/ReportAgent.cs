using MultiAgent.App.Models;

namespace MultiAgent.App.Agents;

public sealed class ReportAgent : IAgent
{
    public string Name => "Report Agent";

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
            Sample report based on the mock research and analysis outputs.
            (This entire document is demo data — not product research.)

            Executive summary (mock):
            For local AI use, mock analysis suggests balancing memory, accelerator type, and thermals.
            Use this report only to exercise the multi-agent workflow.

            Analysis excerpt (trimmed for display):
            {TrimForReport(input)}
            """;

        return Task.FromResult(new AgentResult
        {
            AgentName = Name,
            Output = output,
            Success = true,
        });
    }

    private static string TrimForReport(string text)
    {
        const int maxLength = 200;
        var trimmed = text.Trim();
        if (trimmed.Length <= maxLength)
        {
            return trimmed;
        }

        return trimmed[..maxLength] + "...";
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