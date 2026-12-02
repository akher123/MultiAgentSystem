namespace MultiAgent.App.Tools;

public sealed class ToolRegistry : IToolRegistry
{
    private readonly Dictionary<string, ITool> _tools;

    public ToolRegistry(IEnumerable<ITool> tools)
    {
        _tools = tools.ToDictionary(static t => t.Name, static t => t, StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyCollection<ITool> GetAll() => _tools.Values;

    public bool TryGet(string toolName, out ITool? tool) =>
        _tools.TryGetValue(toolName, out tool);
}