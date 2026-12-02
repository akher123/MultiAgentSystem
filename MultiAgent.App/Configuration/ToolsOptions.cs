namespace MultiAgent.App.Configuration;

public sealed class ToolsOptions
{
    public const string SectionName = "Tools";

    public bool Enabled { get; set; } = true;

    public bool McpBridgeEnabled { get; set; } = true;

    public bool RequireApprovalForConsequential { get; set; } = true;

    public Dictionary<string, string[]> AgentToolAllowList { get; set; } =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["Research Agent"] = ["notes.lookup"],
            ["Analysis Agent"] = [],
            ["Report Agent"] = ["export.draft"],
        };

    public bool IsToolAllowed(string agentName, string toolName)
    {
        if (!Enabled)
        {
            return false;
        }

        if (!AgentToolAllowList.TryGetValue(agentName, out var allowed))
        {
            return false;
        }

        return allowed.Contains(toolName, StringComparer.OrdinalIgnoreCase);
    }
}