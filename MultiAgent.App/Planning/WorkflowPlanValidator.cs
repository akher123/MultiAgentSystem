using MultiAgent.App.Configuration;
using MultiAgent.App.Models;

namespace MultiAgent.App.Planning;

public static class WorkflowPlanValidator
{
    public static PlanValidationResult Validate(WorkflowPlan plan, PlannerOptions options)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(plan.TaskType))
        {
            errors.Add("Plan task type is required.");
        }
        else if (!options.SupportedTaskTypes.Contains(
                     plan.TaskType,
                     StringComparer.OrdinalIgnoreCase))
        {
            errors.Add(
                $"Task type \"{plan.TaskType}\" is not supported. Allowed: {string.Join(", ", options.SupportedTaskTypes)}.");
        }

        if (plan.AgentNamesInOrder.Count == 0)
        {
            errors.Add("Plan must include at least one agent step.");
        }

        if (plan.AgentNamesInOrder.Count > options.MaxSubtasks)
        {
            errors.Add(
                $"Plan has {plan.AgentNamesInOrder.Count} steps; maximum is {options.MaxSubtasks}.");
        }

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var name in plan.AgentNamesInOrder)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                errors.Add("Plan contains an empty agent name.");
                continue;
            }

            if (!AgentRegistry.All.Contains(name))
            {
                errors.Add($"Unknown agent \"{name}\". Allowed: {string.Join(", ", AgentRegistry.All)}.");
            }

            if (!seen.Add(name))
            {
                errors.Add($"Duplicate agent step \"{name}\" is not allowed.");
            }
        }

        return new PlanValidationResult
        {
            IsValid = errors.Count == 0,
            Errors = errors,
        };
    }
}