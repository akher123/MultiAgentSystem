namespace MultiAgent.App.Models;

public sealed class PlanValidationResult
{
    public bool IsValid { get; init; }

    public IReadOnlyList<string> Errors { get; init; } = [];
}