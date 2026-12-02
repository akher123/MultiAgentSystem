using MultiAgent.App.Configuration;

namespace MultiAgent.App.Tests;

public class AgentBackendOptionsTests
{
    [Fact]
    public void GetUnknownBackendWarnings_flags_invalid_values()
    {
        var options = new AgentBackendOptions
        {
            Research = "OpenAI",
            Analysis = "typo",
            Report = "Mock",
        };

        var warnings = options.GetUnknownBackendWarnings();

        Assert.Single(warnings);
        Assert.Contains("Analysis", warnings[0]);
        Assert.Contains("typo", warnings[0]);
    }

    [Fact]
    public void UsesOpenAi_is_true_when_any_agent_is_openai()
    {
        var options = new AgentBackendOptions
        {
            Research = "Mock",
            Analysis = "openai",
            Report = "Mock",
        };

        Assert.True(options.UsesOpenAi);
    }
}