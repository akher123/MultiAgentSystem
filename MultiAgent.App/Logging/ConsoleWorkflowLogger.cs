using System.Text.Json;

namespace MultiAgent.App.Logging;

public sealed class ConsoleWorkflowLogger : IWorkflowLogger
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = false };

    public void Log(WorkflowLogEntry entry)
    {
        var payload = new
        {
            ts = DateTimeOffset.UtcNow,
            correlationId = entry.CorrelationId,
            level = entry.Level,
            eventName = entry.Event,
            message = entry.Message,
            properties = entry.Properties,
        };

        Console.WriteLine(JsonSerializer.Serialize(payload, JsonOptions));
    }
}