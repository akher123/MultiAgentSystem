namespace MultiAgent.App.Configuration;

public sealed class AgentBackendOptions
{
    public const string SectionName = "Agents";

    public string Research { get; set; } = "Mock";

    public string Analysis { get; set; } = "Mock";

    public string Report { get; set; } = "Mock";

    public bool UsesOpenAi =>
        IsOpenAi(Research) || IsOpenAi(Analysis) || IsOpenAi(Report);

    public static bool IsOpenAi(string? backend) =>
        string.Equals(backend, "OpenAI", StringComparison.OrdinalIgnoreCase);

    public static bool IsMock(string? backend) =>
        string.IsNullOrWhiteSpace(backend)
        || string.Equals(backend, "Mock", StringComparison.OrdinalIgnoreCase);

    public IReadOnlyList<string> GetUnknownBackendWarnings()
    {
        var warnings = new List<string>();
        AddIfUnknown(warnings, "Research", Research);
        AddIfUnknown(warnings, "Analysis", Analysis);
        AddIfUnknown(warnings, "Report", Report);
        return warnings;
    }

    private static void AddIfUnknown(List<string> warnings, string role, string? backend)
    {
        if (IsMock(backend) || IsOpenAi(backend))
        {
            return;
        }

        warnings.Add(
            $"Agents:{role} value \"{backend}\" is not Mock or OpenAI; that step will use the Mock agent.");
    }
}