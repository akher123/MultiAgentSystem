using MultiAgent.App.Models;

namespace MultiAgent.App.Agents;

public interface IAgent
{
    string Name { get; }

    Task<AgentResult> ExecuteAsync(
        string input,
        CancellationToken cancellationToken = default);
}