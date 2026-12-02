using MultiAgent.App.Agents;
using MultiAgent.App.Models;

namespace MultiAgent.App.Orchestration;

public sealed class AgentOrchestrator
{
    private readonly IReadOnlyList<IAgent> _agents;

    public AgentOrchestrator(IEnumerable<IAgent> agents)
    {
        ArgumentNullException.ThrowIfNull(agents);

        _agents = agents.ToList();
        if (_agents.Count == 0)
        {
            throw new ArgumentException("At least one agent is required.", nameof(agents));
        }
    }

    public async Task<WorkflowResult> RunAsync(
        string userTask,
        CancellationToken cancellationToken = default)
    {
        var stepResults = new List<AgentResult>();
        var currentInput = userTask;

        foreach (var agent in _agents)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                return Incomplete(stepResults);
            }

            AgentResult result;
            try
            {
                result = await agent.ExecuteAsync(currentInput, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                return Incomplete(stepResults, agent.Name);
            }

            stepResults.Add(result);

            if (!result.Success)
            {
                return Incomplete(stepResults, result.AgentName);
            }

            if (string.IsNullOrWhiteSpace(result.Output))
            {
                return Incomplete(stepResults, result.AgentName);
            }

            currentInput = result.Output;
        }

        var completed = stepResults.Count == _agents.Count
                        && stepResults.TrueForAll(static r => r.Success)
                        && !string.IsNullOrWhiteSpace(currentInput);

        return new WorkflowResult
        {
            Completed = completed,
            FinalOutput = completed ? currentInput : string.Empty,
            FailedAgentName = null,
            StepResults = stepResults,
        };
    }

    private static WorkflowResult Incomplete(
        List<AgentResult> stepResults,
        string? failedAgentName = null) =>
        new()
        {
            Completed = false,
            FinalOutput = string.Empty,
            FailedAgentName = failedAgentName,
            StepResults = stepResults,
        };
}