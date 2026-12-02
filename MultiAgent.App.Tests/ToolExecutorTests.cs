using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MultiAgent.App.Configuration;
using MultiAgent.App.Tools;
using MultiAgent.App.Tools.Approval;
using MultiAgent.App.Tools.BuiltIn;
using MultiAgent.App.Tools.Mcp;

namespace MultiAgent.App.Tests;

public class ToolExecutorTests
{
    [Fact]
    public async Task Notes_lookup_succeeds_for_allowed_agent()
    {
        var executor = BuildExecutor(approveAll: true);
        var result = await executor.InvokeAsync(
            new ToolInvocationContext { AgentName = "Research Agent" },
            "notes.lookup",
            """{"query":"laptops"}""");

        Assert.True(result.Success);
        Assert.Contains("notes", result.OutputJson, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Export_denied_when_approver_rejects()
    {
        var executor = BuildExecutor(approveAll: false);
        var result = await executor.InvokeAsync(
            new ToolInvocationContext { AgentName = "Report Agent" },
            "export.draft",
            """{"fileName":"draft.md","content":"hello"}""");

        Assert.False(result.Success);
        Assert.True(result.WasDenied);
    }

    [Fact]
    public async Task Analysis_agent_cannot_call_export_tool()
    {
        var executor = BuildExecutor(approveAll: true);
        var result = await executor.InvokeAsync(
            new ToolInvocationContext { AgentName = "Analysis Agent" },
            "export.draft",
            """{"fileName":"draft.md","content":"hello"}""");

        Assert.False(result.Success);
        Assert.Contains("not allowed", result.ErrorMessage!, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Mcp_bridge_lists_registered_tools()
    {
        var provider = BuildProvider(approveAll: true);
        var bridge = provider.GetRequiredService<McpToolBridge>();

        var tools = bridge.ListTools();

        Assert.Equal(2, tools.Count);
        Assert.Contains(tools, t => t.Name == "notes.lookup");
        Assert.Contains(tools, t => t.Name == "export.draft" && t.IsConsequential);
    }

    private static IToolExecutor BuildExecutor(bool approveAll)
    {
        var provider = BuildProvider(approveAll);
        return provider.GetRequiredService<IToolExecutor>();
    }

    private static ServiceProvider BuildProvider(bool approveAll)
    {
        var services = new ServiceCollection();
        services.Configure<ToolsOptions>(o =>
        {
            o.Enabled = true;
            o.McpBridgeEnabled = true;
            o.RequireApprovalForConsequential = true;
        });
        services.AddSingleton<ITool, MockNotesLookupTool>();
        services.AddSingleton<ITool, MockExportDraftTool>();
        services.AddSingleton<IToolRegistry>(sp => new ToolRegistry(sp.GetServices<ITool>()));
        services.AddSingleton<IConsequentialActionApprover>(
            approveAll
                ? new AllowAllConsequentialActionApprover()
                : new DenyAllConsequentialActionApprover());
        services.AddSingleton<IToolExecutor, ToolExecutor>();
        services.AddSingleton<McpToolBridge>();
        return services.BuildServiceProvider();
    }

    private sealed class DenyAllConsequentialActionApprover : IConsequentialActionApprover
    {
        public bool TryApprove(string toolName, string agentName, string actionSummary) => false;
    }
}