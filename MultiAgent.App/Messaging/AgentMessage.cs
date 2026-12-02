namespace MultiAgent.App.Messaging;

public sealed class AgentMessage
{
    public required Guid MessageId { get; init; }

    public required Guid TaskId { get; init; }

    public required Guid CorrelationId { get; init; }

    public required string Sender { get; init; }

    public required string Recipient { get; init; }

    public required AgentMessageType MessageType { get; init; }

    public required string Payload { get; init; }

    public required AgentMessageStatus Status { get; init; }

    public string? FailureReason { get; init; }

    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;

    public static AgentMessage CreateUserTask(Guid correlationId, Guid taskId, string userTask) =>
        new()
        {
            MessageId = Guid.NewGuid(),
            TaskId = taskId,
            CorrelationId = correlationId,
            Sender = "User",
            Recipient = "Orchestrator",
            MessageType = AgentMessageType.UserTask,
            Payload = userTask,
            Status = AgentMessageStatus.Succeeded,
        };
}