namespace MultiAgent.App.Tools;

public sealed class ToolValidationResult
{
    public bool IsValid { get; init; }

    public IReadOnlyList<string> Errors { get; init; } = [];

    public static ToolValidationResult Success() => new() { IsValid = true };

    public static ToolValidationResult Failure(params string[] errors) =>
        new() { IsValid = false, Errors = errors };
}