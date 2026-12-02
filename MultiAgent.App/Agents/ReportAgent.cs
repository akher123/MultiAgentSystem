using System.Text.Json;
using MultiAgent.App.Configuration;
using MultiAgent.App.Models;
using MultiAgent.App.Tools;

namespace MultiAgent.App.Agents;

public sealed class ReportAgent : IAgent
{
    private readonly IToolExecutor? _toolExecutor;
    private readonly ToolsOptions? _toolsOptions;

    public ReportAgent(IToolExecutor? toolExecutor = null, ToolsOptions? toolsOptions = null)
    {
        _toolExecutor = toolExecutor;
        _toolsOptions = toolsOptions;
    }

    public string Name => "Report Agent";

    public async Task<AgentResult> ExecuteAsync(
        string input,
        CancellationToken cancellationToken = default)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return Failed("Operation was canceled.");
        }

        Console.WriteLine($"[{Name}] Running...");

        var body =
            $"""
            Sample report based on the mock research and analysis outputs.
            (This entire document is demo data — not product research.)

            Executive summary (mock):
            For local AI use, mock analysis suggests balancing memory, accelerator type, and thermals.
            Use this report only to exercise the multi-agent workflow.

            Analysis excerpt (trimmed for display):
            {TrimForReport(input)}
            """;

        var exportFooter = string.Empty;
        if (_toolExecutor is not null
            && _toolsOptions is { Enabled: true }
            && _toolsOptions.IsToolAllowed(Name, "export.draft"))
        {
            var exportInput = JsonSerializer.Serialize(new
            {
                fileName = "workflow-report-draft.md",
                content = body,
            });

            var toolResult = await _toolExecutor.InvokeAsync(
                new ToolInvocationContext { AgentName = Name },
                "export.draft",
                exportInput,
                cancellationToken);

            if (toolResult.Success)
            {
                exportFooter = $"\n\n{toolResult.OutputJson}";
                Console.WriteLine($"[{Name}] Tool export.draft succeeded.");
            }
            else if (toolResult.WasDenied)
            {
                exportFooter = "\n\n[export.draft not run — user denied approval]";
                Console.WriteLine($"[{Name}] Tool export.draft denied.");
            }
            else
            {
                return Failed(toolResult.ErrorMessage ?? "export.draft failed.");
            }
        }

        return new AgentResult
        {
            AgentName = Name,
            Output = body + exportFooter,
            Success = true,
        };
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