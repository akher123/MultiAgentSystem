using System.Text.Json;
using MultiAgent.App.Configuration;
using MultiAgent.App.Models;
using MultiAgent.App.Tools;

namespace MultiAgent.App.Agents;

public sealed class ResearchAgent : IAgent
{
    private readonly IToolExecutor? _toolExecutor;
    private readonly ToolsOptions? _toolsOptions;

    public ResearchAgent(IToolExecutor? toolExecutor = null, ToolsOptions? toolsOptions = null)
    {
        _toolExecutor = toolExecutor;
        _toolsOptions = toolsOptions;
    }

    public string Name => "Research Agent";

    public async Task<AgentResult> ExecuteAsync(
        string input,
        CancellationToken cancellationToken = default)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return Failed("Operation was canceled.");
        }

        Console.WriteLine($"[{Name}] Running...");

        var toolNotes = string.Empty;
        if (_toolExecutor is not null
            && _toolsOptions is { Enabled: true }
            && _toolsOptions.IsToolAllowed(Name, "notes.lookup"))
        {
            var query = input.Trim();
            if (query.Length > 80)
            {
                query = query[..80];
            }

            var toolInput = JsonSerializer.Serialize(new { query });
            var toolResult = await _toolExecutor.InvokeAsync(
                new ToolInvocationContext { AgentName = Name },
                "notes.lookup",
                toolInput,
                cancellationToken);

            if (toolResult.Success)
            {
                toolNotes = $"\nTool notes.lookup result:\n{toolResult.OutputJson}\n";
                Console.WriteLine($"[{Name}] Tool notes.lookup succeeded.");
            }
            else
            {
                Console.WriteLine($"[{Name}] Tool notes.lookup skipped: {toolResult.ErrorMessage}");
            }
        }

        var output =
            $"""
            [MOCK RESEARCH — demo data only; no web search was performed]

            Task: {input.Trim()}
            {toolNotes}
            Sample findings:
            - Several laptops are marketed for local AI workloads with 16–32 GB RAM.
            - Integrated NPUs and discrete GPUs are commonly compared for inference speed.
            - Battery life and thermals vary widely across form factors.
            """;

        return new AgentResult
        {
            AgentName = Name,
            Output = output,
            Success = true,
        };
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