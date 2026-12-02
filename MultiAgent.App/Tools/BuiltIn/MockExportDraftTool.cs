using System.Text.Json;
using System.Text.RegularExpressions;

namespace MultiAgent.App.Tools.BuiltIn;

public sealed partial class MockExportDraftTool : ITool
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public string Name => "export.draft";

    public string Description => "Export a draft report to a simulated local file (consequential — requires approval).";

    public bool IsConsequential => true;

    public ToolValidationResult ValidateInput(string inputJson)
    {
        try
        {
            var dto = JsonSerializer.Deserialize<ExportInput>(inputJson, JsonOptions);
            if (dto is null || string.IsNullOrWhiteSpace(dto.FileName))
            {
                return ToolValidationResult.Failure("Field \"fileName\" is required.");
            }

            if (!SafeFileName().IsMatch(dto.FileName))
            {
                return ToolValidationResult.Failure(
                    "fileName must be a simple file name (letters, numbers, dash, underscore, dot) with no paths.");
            }

            if (dto.Content.Length > 20_000)
            {
                return ToolValidationResult.Failure("content exceeds 20,000 characters.");
            }

            return ToolValidationResult.Success();
        }
        catch (JsonException)
        {
            return ToolValidationResult.Failure("Input must be JSON: {\"fileName\":\"...\",\"content\":\"...\"}.");
        }
    }

    public ToolValidationResult ValidateOutput(string outputJson)
    {
        try
        {
            var dto = JsonSerializer.Deserialize<ExportOutput>(outputJson, JsonOptions);
            return dto is not null && !string.IsNullOrWhiteSpace(dto.ExportId)
                ? ToolValidationResult.Success()
                : ToolValidationResult.Failure("Output must include exportId.");
        }
        catch (JsonException)
        {
            return ToolValidationResult.Failure("Output must be valid JSON.");
        }
    }

    public Task<ToolInvocationResult> InvokeAsync(string inputJson, CancellationToken cancellationToken = default)
    {
        var dto = JsonSerializer.Deserialize<ExportInput>(inputJson, JsonOptions)!;
        var exportId = Guid.NewGuid().ToString("N")[..12];
        var output = JsonSerializer.Serialize(new ExportOutput
        {
            ExportId = exportId,
            FileName = dto.FileName,
            Message = $"[MOCK EXPORT] Draft recorded as {dto.FileName} (not written to disk in this learning build).",
        });

        return Task.FromResult(new ToolInvocationResult
        {
            Success = true,
            OutputJson = output,
        });
    }

    [GeneratedRegex(@"^[a-zA-Z0-9._-]+\.[a-zA-Z0-9]+$|^[a-zA-Z0-9._-]+$")]
    private static partial Regex SafeFileName();

    private sealed class ExportInput
    {
        public string FileName { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;
    }

    private sealed class ExportOutput
    {
        public string ExportId { get; set; } = string.Empty;

        public string FileName { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;
    }
}