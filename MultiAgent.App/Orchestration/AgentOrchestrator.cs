using MultiAgent.App.Agents;
using MultiAgent.App.Configuration;
using MultiAgent.App.Logging;
using MultiAgent.App.Messaging;
using MultiAgent.App.Models;
using MultiAgent.App.State;

namespace MultiAgent.App.Orchestration;

public sealed class AgentOrchestrator
{
    private readonly IReadOnlyList<IAgent> _defaultOrder;
    private readonly IReadOnlyDictionary<string, IAgent> _agentsByName;
    private readonly IWorkflowStateStore? _stateStore;
    private readonly IWorkflowLogger? _logger;

    public AgentOrchestrator(
        IEnumerable<IAgent> agents,
        IWorkflowStateStore? stateStore = null,
        IWorkflowLogger? logger = null)
    {
        ArgumentNullException.ThrowIfNull(agents);

        _defaultOrder = agents.ToList();
        if (_defaultOrder.Count == 0)
        {
            throw new ArgumentException("At least one agent is required.", nameof(agents));
        }

        _agentsByName = _defaultOrder.ToDictionary(static a => a.Name, static a => a);
        _stateStore = stateStore;
        _logger = logger;
    }

    public Task<WorkflowResult> RunAsync(
        string userTask,
        CancellationToken cancellationToken = default) =>
        RunAsync(
            userTask,
            _defaultOrder.Select(static a => a.Name).ToList(),
            limits: null,
            run: null,
            preludeMessages: null,
            cancellationToken);

    public Task<WorkflowResult> RunAsync(
        string userTask,
        IReadOnlyList<string> agentNamesInOrder,
        PlannerOptions? limits,
        CancellationToken cancellationToken = default) =>
        RunAsync(userTask, agentNamesInOrder, limits, run: null, preludeMessages: null, cancellationToken);

    public async Task<WorkflowResult> RunAsync(
        string userTask,
        IReadOnlyList<string> agentNamesInOrder,
        PlannerOptions? limits,
        WorkflowRunState? run,
        IEnumerable<AgentMessage>? preludeMessages,
        CancellationToken cancellationToken = default)
    {
        var messages = new List<AgentMessage>();
        if (preludeMessages is not null)
        {
            messages.AddRange(preludeMessages);
        }

        run ??= _stateStore?.StartWorkflow(userTask)
                ?? new WorkflowRunState
                {
                    TaskId = Guid.NewGuid(),
                    CorrelationId = Guid.NewGuid(),
                    UserTask = userTask,
                    Status = WorkflowRunStatus.Running,
                };

        var taskId = run.TaskId;
        var correlationId = run.CorrelationId;

        var userMessage = AgentMessage.CreateUserTask(correlationId, taskId, userTask);
        messages.Add(userMessage);
        RecordMessage(taskId, userMessage);

        Log(correlationId, "Information", "WorkflowStarted", "Workflow execution started.", new Dictionary<string, string?>
        {
            ["taskId"] = taskId.ToString(),
            ["stepCount"] = agentNamesInOrder.Count.ToString(),
        });

        var stepResults = new List<AgentResult>();
        var currentPayload = userTask;
        var maxRetries = Math.Max(0, limits?.MaxRetries ?? 0);

        using var workflowTimeoutCts = limits is { WorkflowTimeoutSeconds: > 0 }
            ? new CancellationTokenSource(TimeSpan.FromSeconds(limits.WorkflowTimeoutSeconds))
            : null;

        using var linkedCts = workflowTimeoutCts is null
            ? null
            : CancellationTokenSource.CreateLinkedTokenSource(
                cancellationToken,
                workflowTimeoutCts.Token);

        var ct = linkedCts?.Token ?? cancellationToken;

        foreach (var agentName in agentNamesInOrder)
        {
            if (ct.IsCancellationRequested)
            {
                var timedOut = workflowTimeoutCts?.IsCancellationRequested == true
                               && !cancellationToken.IsCancellationRequested;
                var failureMessage = timedOut
                    ? $"Workflow exceeded the {limits!.WorkflowTimeoutSeconds} second limit."
                    : "Workflow was canceled.";
                return Fail(
                    run,
                    stepResults,
                    messages,
                    correlationId,
                    failedAgentName: null,
                    failureMessage,
                    timedOut ? WorkflowRunStatus.Failed : WorkflowRunStatus.Canceled);
            }

            if (!_agentsByName.TryGetValue(agentName, out var agent))
            {
                var failureMessage = $"Agent \"{agentName}\" is not registered with the orchestrator.";
                return Fail(
                    run,
                    stepResults,
                    messages,
                    correlationId,
                    agentName,
                    failureMessage,
                    WorkflowRunStatus.Failed);
            }

            var request = CreateMessage(
                correlationId,
                taskId,
                sender: "Orchestrator",
                recipient: agent.Name,
                AgentMessageType.StepRequest,
                currentPayload,
                AgentMessageStatus.Processing);
            messages.Add(request);
            RecordMessage(taskId, request);

            Log(correlationId, "Information", "StepStarted", "Dispatching step to agent.", new Dictionary<string, string?>
            {
                ["agent"] = agent.Name,
                ["messageId"] = request.MessageId.ToString(),
            });

            AgentResult? result = null;
            var attempt = 0;
            while (attempt <= maxRetries)
            {
                try
                {
                    result = await agent.ExecuteAsync(currentPayload, ct);
                }
                catch (OperationCanceledException)
                {
                    var timedOut = workflowTimeoutCts?.IsCancellationRequested == true
                                   && !cancellationToken.IsCancellationRequested;
                    var failureMessage = timedOut
                        ? $"Workflow exceeded the {limits!.WorkflowTimeoutSeconds} second limit."
                        : "Step was canceled.";
                    return Fail(
                        run,
                        stepResults,
                        messages,
                        correlationId,
                        agent.Name,
                        failureMessage,
                        WorkflowRunStatus.Canceled);
                }

                if (result.Success && !string.IsNullOrWhiteSpace(result.Output))
                {
                    break;
                }

                attempt++;
                if (attempt <= maxRetries)
                {
                    Log(correlationId, "Warning", "StepRetry", "Retrying failed or empty step output.", new Dictionary<string, string?>
                    {
                        ["agent"] = agent.Name,
                        ["attempt"] = attempt.ToString(),
                        ["maxRetries"] = maxRetries.ToString(),
                    });
                    Console.WriteLine($"[{agent.Name}] Retry {attempt}/{maxRetries}...");
                }
            }

            stepResults.Add(result!);

            var responseStatus = result!.Success && !string.IsNullOrWhiteSpace(result.Output)
                ? AgentMessageStatus.Succeeded
                : AgentMessageStatus.Failed;

            var failureReason = result.Success
                ? string.IsNullOrWhiteSpace(result.Output) ? "Agent returned empty output." : null
                : string.IsNullOrWhiteSpace(result.ErrorMessage)
                    ? "Agent step failed."
                    : result.ErrorMessage;

            var response = CreateMessage(
                correlationId,
                taskId,
                sender: agent.Name,
                recipient: "Orchestrator",
                AgentMessageType.StepResponse,
                result.Output,
                responseStatus,
                failureReason);
            messages.Add(response);
            RecordMessage(taskId, response);

            Log(
                correlationId,
                responseStatus == AgentMessageStatus.Succeeded ? "Information" : "Error",
                "StepCompleted",
                responseStatus == AgentMessageStatus.Succeeded
                    ? "Step completed successfully."
                    : "Step failed.",
                new Dictionary<string, string?>
                {
                    ["agent"] = agent.Name,
                    ["status"] = responseStatus.ToString(),
                    ["failureReason"] = failureReason,
                });

            if (!result.Success || string.IsNullOrWhiteSpace(result.Output))
            {
                return Fail(
                    run,
                    stepResults,
                    messages,
                    correlationId,
                    result.AgentName,
                    failureReason,
                    WorkflowRunStatus.Failed);
            }

            currentPayload = result.Output;
        }

        var completed = stepResults.Count == agentNamesInOrder.Count
                        && stepResults.TrueForAll(static r => r.Success)
                        && !string.IsNullOrWhiteSpace(currentPayload);

        if (completed)
        {
            _stateStore?.CompleteWorkflow(taskId, WorkflowRunStatus.Completed);
            run.Status = WorkflowRunStatus.Completed;
            run.CompletedAt = DateTimeOffset.UtcNow;
            Log(correlationId, "Information", "WorkflowCompleted", "Workflow completed successfully.");
        }

        return new WorkflowResult
        {
            Completed = completed,
            FinalOutput = completed ? currentPayload : string.Empty,
            CorrelationId = correlationId,
            TaskId = taskId,
            Messages = messages,
            FailedAgentName = null,
            StepResults = stepResults,
        };
    }

    private WorkflowResult Fail(
        WorkflowRunState run,
        List<AgentResult> stepResults,
        List<AgentMessage> messages,
        Guid correlationId,
        string? failedAgentName,
        string? failureMessage,
        WorkflowRunStatus status)
    {
        _stateStore?.CompleteWorkflow(run.TaskId, status, failureMessage);
        run.Status = status;
        run.FailureReason = failureMessage;
        run.CompletedAt = DateTimeOffset.UtcNow;

        Log(correlationId, "Error", "WorkflowFailed", failureMessage ?? "Workflow failed.", new Dictionary<string, string?>
        {
            ["agent"] = failedAgentName,
            ["status"] = status.ToString(),
        });

        return new WorkflowResult
        {
            Completed = false,
            FinalOutput = string.Empty,
            CorrelationId = correlationId,
            TaskId = run.TaskId,
            Messages = messages,
            FailedAgentName = failedAgentName,
            FailureMessage = failureMessage,
            StepResults = stepResults,
        };
    }

    private void RecordMessage(Guid taskId, AgentMessage message) =>
        _stateStore?.AppendMessage(taskId, message);

    private static AgentMessage CreateMessage(
        Guid correlationId,
        Guid taskId,
        string sender,
        string recipient,
        AgentMessageType type,
        string payload,
        AgentMessageStatus status,
        string? failureReason = null) =>
        new()
        {
            MessageId = Guid.NewGuid(),
            TaskId = taskId,
            CorrelationId = correlationId,
            Sender = sender,
            Recipient = recipient,
            MessageType = type,
            Payload = payload,
            Status = status,
            FailureReason = failureReason,
        };

    private void Log(
        Guid correlationId,
        string level,
        string eventName,
        string message,
        IReadOnlyDictionary<string, string?>? properties = null)
    {
        _logger?.Log(new WorkflowLogEntry
        {
            CorrelationId = correlationId,
            Level = level,
            Event = eventName,
            Message = message,
            Properties = properties ?? new Dictionary<string, string?>(),
        });
    }
}