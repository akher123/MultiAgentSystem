namespace MultiAgent.App.Tools;

public sealed class ToolInvocationResult
{
    public bool Success { get; init; }

    public string OutputJson { get; init; } = "{}";

    public string? ErrorMessage { get; init; }

    public bool WasDenied { get; init; }
}