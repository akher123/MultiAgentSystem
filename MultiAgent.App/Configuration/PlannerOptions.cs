namespace MultiAgent.App.Configuration;

public sealed class PlannerOptions
{
    public const string SectionName = "Planner";

    public bool Enabled { get; set; } = true;

    public string Backend { get; set; } = "Mock";

    public int MaxSubtasks { get; set; } = 3;

    public int MaxRetries { get; set; } = 0;

    public int WorkflowTimeoutSeconds { get; set; } = 300;

    public string[] SupportedTaskTypes { get; set; } = ["research-report", "general"];

    public static bool IsOpenAi(string? backend) =>
        string.Equals(backend, "OpenAI", StringComparison.OrdinalIgnoreCase);
}