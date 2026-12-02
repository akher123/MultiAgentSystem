using MultiAgent.App.Messaging;

namespace MultiAgent.App.State;

public sealed class WorkflowRunState
{
    public required Guid TaskId { get; init; }

    public required Guid CorrelationId { get; init; }

    public required string UserTask { get; init; }

    public WorkflowRunStatus Status { get; set; }

    public string? FailureReason { get; set; }

    public DateTimeOffset StartedAt { get; init; } = DateTimeOffset.UtcNow;

    public DateTimeOffset? CompletedAt { get; set; }

    public List<AgentMessage> Messages { get; } = [];
}