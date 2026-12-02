namespace MultiAgent.App.Planning;

public static class AgentRegistry
{
    public const string Research = "Research Agent";
    public const string Analysis = "Analysis Agent";
    public const string Report = "Report Agent";

    public static readonly IReadOnlySet<string> All =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            Research,
            Analysis,
            Report,
        };
}