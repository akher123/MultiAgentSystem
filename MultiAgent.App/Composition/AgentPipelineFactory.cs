using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MultiAgent.App.A2a;
using MultiAgent.App.Agents;
using MultiAgent.App.Configuration;
using MultiAgent.App.Services;
using MultiAgent.App.Tools;

namespace MultiAgent.App.Composition;

public static class AgentPipelineFactory
{
    public static IReadOnlyList<IAgent> CreateAgents(IServiceProvider services)
    {
        var backends = services.GetRequiredService<IOptions<AgentBackendOptions>>().Value;
        var openAi = services.GetService<IOpenAIService>();
        var toolExecutor = services.GetService<IToolExecutor>();
        var toolsOptions = services.GetService<IOptions<ToolsOptions>>()?.Value;
        var a2aOptions = services.GetService<IOptions<A2aOptions>>()?.Value;
        var httpClientFactory = services.GetService<IHttpClientFactory>();

        return
        [
            CreateResearch(backends, openAi, toolExecutor, toolsOptions, a2aOptions, httpClientFactory),
            CreateAnalysis(backends, openAi, a2aOptions, httpClientFactory),
            CreateReport(backends, openAi, toolExecutor, toolsOptions, a2aOptions, httpClientFactory),
        ];
    }

    private static IAgent CreateResearch(
        AgentBackendOptions backends,
        IOpenAIService? openAi,
        IToolExecutor? toolExecutor,
        ToolsOptions? toolsOptions,
        A2aOptions? a2aOptions,
        IHttpClientFactory? httpClientFactory)
    {
        const string name = "Research Agent";
        IAgent local = AgentBackendOptions.IsOpenAi(backends.Research)
            ? new AiResearchAgent(RequireOpenAi(openAi))
            : new ResearchAgent(toolExecutor, toolsOptions);
        return WrapRemote(name, local, a2aOptions, httpClientFactory);
    }

    private static IAgent CreateAnalysis(
        AgentBackendOptions backends,
        IOpenAIService? openAi,
        A2aOptions? a2aOptions,
        IHttpClientFactory? httpClientFactory)
    {
        const string name = "Analysis Agent";
        IAgent local = AgentBackendOptions.IsOpenAi(backends.Analysis)
            ? new AiAnalysisAgent(RequireOpenAi(openAi))
            : new AnalysisAgent();
        return WrapRemote(name, local, a2aOptions, httpClientFactory);
    }

    private static IAgent CreateReport(
        AgentBackendOptions backends,
        IOpenAIService? openAi,
        IToolExecutor? toolExecutor,
        ToolsOptions? toolsOptions,
        A2aOptions? a2aOptions,
        IHttpClientFactory? httpClientFactory)
    {
        const string name = "Report Agent";
        IAgent local = AgentBackendOptions.IsOpenAi(backends.Report)
            ? new AiReportAgent(RequireOpenAi(openAi))
            : new ReportAgent(toolExecutor, toolsOptions);
        return WrapRemote(name, local, a2aOptions, httpClientFactory);
    }

    private static IAgent WrapRemote(
        string agentName,
        IAgent local,
        A2aOptions? a2aOptions,
        IHttpClientFactory? httpClientFactory)
    {
        if (a2aOptions is null
            || httpClientFactory is null
            || !a2aOptions.UseRemote(agentName))
        {
            return local;
        }

        return new RemoteAgentClient(
            agentName,
            httpClientFactory,
            Options.Create(a2aOptions));
    }

    private static IOpenAIService RequireOpenAi(IOpenAIService? openAi) =>
        openAi ?? throw new InvalidOperationException(
            "An agent is set to OpenAI but IOpenAIService is not registered. Check configuration and API key.");
}