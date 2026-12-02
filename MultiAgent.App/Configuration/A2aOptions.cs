namespace MultiAgent.App.Configuration;

public sealed class A2aOptions
{
    public const string SectionName = "A2a";

    public string Mode { get; set; } = "InProcess";

    public string BaseUrl { get; set; } = "http://localhost:5188";

    public string? ApiKey { get; set; }

    public int RequestTimeoutSeconds { get; set; } = 60;

    public int MaxTransportRetries { get; set; } = 1;

    public Dictionary<string, bool> RemoteAgents { get; set; } =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["Research Agent"] = false,
            ["Analysis Agent"] = false,
            ["Report Agent"] = false,
        };

    public static bool IsDistributed(string? mode) =>
        string.Equals(mode, "Distributed", StringComparison.OrdinalIgnoreCase);

    public bool UseRemote(string agentName) =>
        IsDistributed(Mode)
        && RemoteAgents.TryGetValue(agentName, out var remote)
        && remote;
}