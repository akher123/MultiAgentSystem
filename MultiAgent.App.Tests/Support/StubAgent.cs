using MultiAgent.App.Agents;
using MultiAgent.App.Models;

namespace MultiAgent.App.Tests.Support;

internal sealed class StubAgent : IAgent
{
    private readonly Func<string, CancellationToken, AgentResult> _execute;

    public StubAgent(string name, Func<string, CancellationToken, AgentResult> execute)
    {
        Name = name;
        _execute = execute;
    }

    public string Name { get; }

    public string? LastInput { get; private set; }

    public int ExecuteCount { get; private set; }

    public Task<AgentResult> ExecuteAsync(
        string input,
        CancellationToken cancellationToken = default)
    {
        LastInput = input;
        ExecuteCount++;
        return Task.FromResult(_execute(input, cancellationToken));
    }

    public static AgentResult Succeed(string agentName, string output) =>
        new()
        {
            AgentName = agentName,
            Output = output,
            Success = true,
        };

    public static AgentResult Fail(string agentName, string error = "Simulated failure.") =>
        new()
        {
            AgentName = agentName,
            Output = string.Empty,
            Success = false,
            ErrorMessage = error,
        };
}