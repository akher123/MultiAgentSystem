using MultiAgent.App.Messaging;

namespace MultiAgent.App.Models;

public sealed class WorkflowResult
{
    public bool Completed { get; init; }

    public string FinalOutput { get; init; } = string.Empty;

    public Guid CorrelationId { get; init; }

    public Guid TaskId { get; init; }

    public IReadOnlyList<AgentMessage> Messages { get; init; } = [];

    public string? FailedAgentName { get; init; }

    public string? FailureMessage { get; init; }

    public IReadOnlyList<AgentResult> StepResults { get; init; } = [];
}