using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MultiAgent.App.Agents;
using MultiAgent.App.Composition;
using MultiAgent.App.Configuration;
using MultiAgent.App.Services;
using MultiAgent.App.Tests.Support;

namespace MultiAgent.App.Tests;

public class AgentPipelineFactoryTests
{
    [Fact]
    public void CreateAgents_uses_mock_research_when_backend_is_mock()
    {
        var provider = BuildProvider(new AgentBackendOptions());

        var agents = AgentPipelineFactory.CreateAgents(provider);

        Assert.Equal(3, agents.Count);
        Assert.IsType<ResearchAgent>(agents[0]);
        Assert.IsType<AnalysisAgent>(agents[1]);
        Assert.IsType<ReportAgent>(agents[2]);
    }

    [Fact]
    public void CreateAgents_uses_ai_research_when_backend_is_openai()
    {
        var provider = BuildProvider(
            new AgentBackendOptions { Research = "OpenAI" },
            registerOpenAi: true);

        var agents = AgentPipelineFactory.CreateAgents(provider);

        Assert.IsType<AiResearchAgent>(agents[0]);
        Assert.IsType<AnalysisAgent>(agents[1]);
    }

    [Fact]
    public void OpenAIStartupValidator_fails_when_api_key_missing()
    {
        var provider = BuildProvider(
            new AgentBackendOptions { Research = "OpenAI" },
            registerOpenAi: true,
            apiKey: null);

        var ready = OpenAIStartupValidator.TryEnsureReady(provider, out var error);

        Assert.False(ready);
        Assert.Contains("API key", error!, StringComparison.OrdinalIgnoreCase);
    }

    private static ServiceProvider BuildProvider(
        AgentBackendOptions backends,
        bool registerOpenAi = false,
        string? apiKey = "test-key")
    {
        var services = new ServiceCollection();
        services.AddSingleton(Options.Create(backends));
        services.AddSingleton(Options.Create(new OpenAIOptions { ApiKey = apiKey }));

        if (registerOpenAi)
        {
            services.AddSingleton<IOpenAIService, FakeOpenAIService>();
        }

        return services.BuildServiceProvider();
    }
}