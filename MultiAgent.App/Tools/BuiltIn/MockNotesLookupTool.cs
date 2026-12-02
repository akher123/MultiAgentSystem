using System.Text.Json;

namespace MultiAgent.App.Tools.BuiltIn;

public sealed class MockNotesLookupTool : ITool
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public string Name => "notes.lookup";

    public string Description => "Look up canned demo notes for a topic keyword (no live web access).";

    public bool IsConsequential => false;

    public ToolValidationResult ValidateInput(string inputJson)
    {
        try
        {
            var dto = JsonSerializer.Deserialize<NotesInput>(inputJson, JsonOptions);
            if (dto is null || string.IsNullOrWhiteSpace(dto.Query))
            {
                return ToolValidationResult.Failure("Field \"query\" is required.");
            }

            if (dto.Query.Length > 80)
            {
                return ToolValidationResult.Failure("Field \"query\" must be at most 80 characters.");
            }

            return ToolValidationResult.Success();
        }
        catch (JsonException)
        {
            return ToolValidationResult.Failure("Input must be JSON: {\"query\":\"...\"}.");
        }
    }

    public ToolValidationResult ValidateOutput(string outputJson)
    {
        try
        {
            var dto = JsonSerializer.Deserialize<NotesOutput>(outputJson, JsonOptions);
            return dto?.Notes is { Count: > 0 }
                ? ToolValidationResult.Success()
                : ToolValidationResult.Failure("Output must include a non-empty \"notes\" array.");
        }
        catch (JsonException)
        {
            return ToolValidationResult.Failure("Output must be valid JSON.");
        }
    }

    public Task<ToolInvocationResult> InvokeAsync(string inputJson, CancellationToken cancellationToken = default)
    {
        var dto = JsonSerializer.Deserialize<NotesInput>(inputJson, JsonOptions)!;
        var query = dto.Query.Trim();

        var notes = new List<string>
        {
            $"[demo] Topic \"{query}\": consider RAM and thermals for local workloads.",
            "[demo] Mock note — not from a live search index.",
        };

        var output = JsonSerializer.Serialize(new NotesOutput { Notes = notes });
        return Task.FromResult(new ToolInvocationResult
        {
            Success = true,
            OutputJson = output,
        });
    }

    private sealed class NotesInput
    {
        public string Query { get; set; } = string.Empty;
    }

    private sealed class NotesOutput
    {
        public List<string> Notes { get; set; } = [];
    }
}