namespace MultiAgent.App.Tools;

public interface IToolRegistry
{
    IReadOnlyCollection<ITool> GetAll();

    bool TryGet(string toolName, out ITool? tool);
}