namespace MultiAgent.App.Tools;

public interface ITool
{
    string Name { get; }

    string Description { get; }

    bool IsConsequential { get; }

    ToolValidationResult ValidateInput(string inputJson);

    ToolValidationResult ValidateOutput(string outputJson);

    Task<ToolInvocationResult> InvokeAsync(string inputJson, CancellationToken cancellationToken = default);
}