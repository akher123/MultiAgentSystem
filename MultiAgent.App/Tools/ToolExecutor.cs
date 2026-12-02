using Microsoft.Extensions.Options;
using MultiAgent.App.Configuration;
using MultiAgent.App.Tools.Approval;

namespace MultiAgent.App.Tools;

public interface IToolExecutor
{
    Task<ToolInvocationResult> InvokeAsync(
        ToolInvocationContext context,
        string toolName,
        string inputJson,
        CancellationToken cancellationToken = default);
}

public sealed class ToolExecutor : IToolExecutor
{
    private readonly IToolRegistry _registry;
    private readonly ToolsOptions _options;
    private readonly IConsequentialActionApprover _approver;

    public ToolExecutor(
        IToolRegistry registry,
        IOptions<ToolsOptions> options,
        IConsequentialActionApprover approver)
    {
        _registry = registry;
        _options = options.Value;
        _approver = approver;
    }

    public async Task<ToolInvocationResult> InvokeAsync(
        ToolInvocationContext context,
        string toolName,
        string inputJson,
        CancellationToken cancellationToken = default)
    {
        if (!_options.Enabled)
        {
            return Denied("Tools are disabled in configuration.");
        }

        if (!_options.IsToolAllowed(context.AgentName, toolName))
        {
            return Denied(
                $"Agent \"{context.AgentName}\" is not allowed to use tool \"{toolName}\" (least-privilege policy).");
        }

        if (!_registry.TryGet(toolName, out var tool) || tool is null)
        {
            return Denied($"Unknown tool \"{toolName}\".");
        }

        var inputValidation = tool.ValidateInput(inputJson);
        if (!inputValidation.IsValid)
        {
            return Denied($"Invalid tool input: {string.Join(" ", inputValidation.Errors)}");
        }

        if (tool.IsConsequential && _options.RequireApprovalForConsequential)
        {
            var summary = $"Consequential tool call with input: {TrimForDisplay(inputJson)}";
            if (!_approver.TryApprove(tool.Name, context.AgentName, summary))
            {
                return new ToolInvocationResult
                {
                    Success = false,
                    WasDenied = true,
                    ErrorMessage = "User denied consequential tool action.",
                };
            }
        }

        var result = await tool.InvokeAsync(inputJson, cancellationToken);
        if (!result.Success)
        {
            return result;
        }

        var outputValidation = tool.ValidateOutput(result.OutputJson);
        if (!outputValidation.IsValid)
        {
            return Denied($"Invalid tool output: {string.Join(" ", outputValidation.Errors)}");
        }

        return result;
    }

    private static ToolInvocationResult Denied(string message) =>
        new()
        {
            Success = false,
            WasDenied = true,
            ErrorMessage = message,
        };

    private static string TrimForDisplay(string text)
    {
        const int max = 120;
        var trimmed = text.Trim();
        return trimmed.Length <= max ? trimmed : trimmed[..max] + "...";
    }
}