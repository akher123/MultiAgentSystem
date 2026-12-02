using System.Text.Json;
using Microsoft.Extensions.Options;
using MultiAgent.App.Configuration;

namespace MultiAgent.App.Tools.Mcp;

/// <summary>
/// MCP-style tool catalog and invoke surface over in-process tools (no external MCP server in this learning build).
/// </summary>
public sealed class McpToolBridge
{
    private readonly IToolRegistry _registry;
    private readonly IToolExecutor _executor;
    private readonly ToolsOptions _options;

    public McpToolBridge(
        IToolRegistry registry,
        IToolExecutor executor,
        IOptions<ToolsOptions> options)
    {
        _registry = registry;
        _executor = executor;
        _options = options.Value;
    }

    public bool IsEnabled => _options.Enabled && _options.McpBridgeEnabled;

    public IReadOnlyList<McpToolDescriptor> ListTools()
    {
        if (!IsEnabled)
        {
            return [];
        }

        return _registry.GetAll()
            .Select(static tool => new McpToolDescriptor
            {
                Name = tool.Name,
                Description = tool.Description,
                IsConsequential = tool.IsConsequential,
                InputSchema = tool.Name switch
                {
                    "notes.lookup" => """{"type":"object","required":["query"],"properties":{"query":{"type":"string","maxLength":80}}}""",
                    "export.draft" => """{"type":"object","required":["fileName","content"],"properties":{"fileName":{"type":"string"},"content":{"type":"string","maxLength":20000}}}""",
                    _ => """{"type":"object"}""",
                },
            })
            .ToList();
    }

    public Task<ToolInvocationResult> CallToolAsync(
        ToolInvocationContext context,
        string toolName,
        JsonElement? arguments,
        CancellationToken cancellationToken = default)
    {
        if (!IsEnabled)
        {
            return Task.FromResult(new ToolInvocationResult
            {
                Success = false,
                ErrorMessage = "MCP bridge is disabled.",
            });
        }

        var inputJson = arguments?.GetRawText() ?? "{}";
        return _executor.InvokeAsync(context, toolName, inputJson, cancellationToken);
    }
}