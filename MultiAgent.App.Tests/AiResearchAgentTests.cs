using MultiAgent.App.Agents;
using MultiAgent.App.Tests.Support;

namespace MultiAgent.App.Tests;

public class AiResearchAgentTests
{
    [Fact]
    public async Task ExecuteAsync_returns_labeled_ai_output_on_success()
    {
        var agent = new AiResearchAgent(new FakeOpenAIService());

        var result = await agent.ExecuteAsync("Plan a study routine");

        Assert.True(result.Success);
        Assert.Contains("AI RESEARCH", result.Output);
        Assert.Contains("OpenAI", result.Output);
    }

    [Fact]
    public async Task ExecuteAsync_returns_failure_when_service_throws()
    {
        var agent = new AiResearchAgent(new FakeOpenAIService((_, _, _) =>
            throw new InvalidOperationException("API down")));

        var result = await agent.ExecuteAsync("task");

        Assert.False(result.Success);
        Assert.Equal("API down", result.ErrorMessage);
    }
}