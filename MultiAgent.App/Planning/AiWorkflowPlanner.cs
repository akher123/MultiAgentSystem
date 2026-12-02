using System.Text.Json;
using MultiAgent.App.Models;
using MultiAgent.App.Services;

namespace MultiAgent.App.Planning;

public sealed class AiWorkflowPlanner : IWorkflowPlanner
{
    private const string SystemPrompt =
        """
        You are a workflow planner for a fixed multi-agent app. Output ONLY JSON (no markdown fences).
        Schema:
        {
          "taskType": "research-report" | "general",
          "steps": [ "Research Agent", "Analysis Agent", "Report Agent" ]
        }
        Rules:
        - Use only these step names exactly: "Research Agent", "Analysis Agent", "Report Agent".
        - Include each agent at most once.
        - Use 1 to 3 steps. Typical full workflow is all three in that order.
        - Choose taskType "research-report" when the user wants findings and a report; otherwise "general".
        - Do not invent tools, code, or agents not listed above.
        """;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    private readonly IOpenAIService _openAi;

    public AiWorkflowPlanner(IOpenAIService openAi)
    {
        _openAi = openAi;
    }

    public string Name => "Planner Agent";

    public async Task<PlannerResult> CreatePlanAsync(
        string userTask,
        CancellationToken cancellationToken = default)
    {
        Console.WriteLine($"[{Name}] Running... (OpenAI)");

        try
        {
            var chat = await _openAi.CompleteChatAsync(
                SystemPrompt,
                $"User request:\n{userTask.Trim()}",
                cancellationToken);

            Console.WriteLine(
                $"[OpenAI] {Name} — model: {chat.Model}, tokens in/out/total: " +
                $"{chat.InputTokenCount}/{chat.OutputTokenCount}/{chat.TotalTokenCount}");

            var plan = ParsePlan(chat.Content);
            if (plan is null)
            {
                return new PlannerResult
                {
                    Success = false,
                    ErrorMessage = "Planner returned JSON that could not be parsed into a workflow plan.",
                };
            }

            return new PlannerResult
            {
                Success = true,
                Plan = plan,
            };
        }
        catch (OperationCanceledException)
        {
            return new PlannerResult
            {
                Success = false,
                ErrorMessage = "Operation was canceled.",
            };
        }
        catch (Exception ex)
        {
            return new PlannerResult
            {
                Success = false,
                ErrorMessage = ex.Message,
            };
        }
    }

    private static WorkflowPlan? ParsePlan(string content)
    {
        var json = content.Trim();
        if (json.StartsWith("```", StringComparison.Ordinal))
        {
            var start = json.IndexOf('{');
            var end = json.LastIndexOf('}');
            if (start < 0 || end <= start)
            {
                return null;
            }

            json = json[start..(end + 1)];
        }

        PlannerJsonDto? dto;
        try
        {
            dto = JsonSerializer.Deserialize<PlannerJsonDto>(json, JsonOptions);
        }
        catch (JsonException)
        {
            return null;
        }

        if (dto is null
            || string.IsNullOrWhiteSpace(dto.TaskType)
            || dto.Steps is null
            || dto.Steps.Count == 0)
        {
            return null;
        }

        return new WorkflowPlan
        {
            TaskType = dto.TaskType.Trim(),
            AgentNamesInOrder = dto.Steps.Select(static s => s.Trim()).ToList(),
        };
    }

    private sealed class PlannerJsonDto
    {
        public string TaskType { get; set; } = string.Empty;

        public List<string> Steps { get; set; } = [];
    }
}