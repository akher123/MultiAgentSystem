using Microsoft.Extensions.DependencyInjection;
using MultiAgent.App.Tools;
using MultiAgent.App.Tools.Approval;
using MultiAgent.App.Tools.BuiltIn;
using MultiAgent.App.Tools.Mcp;

namespace MultiAgent.App.Composition;

public static class ToolServiceRegistration
{
    public static IServiceCollection AddMultiAgentTools(this IServiceCollection services)
    {
        services.AddSingleton<ITool, MockNotesLookupTool>();
        services.AddSingleton<ITool, MockExportDraftTool>();
        services.AddSingleton<IToolRegistry>(sp =>
            new ToolRegistry(sp.GetServices<ITool>()));
        services.AddSingleton<IConsequentialActionApprover, ConsoleConsequentialActionApprover>();
        services.AddSingleton<IToolExecutor, ToolExecutor>();
        services.AddSingleton<McpToolBridge>();
        return services;
    }
}