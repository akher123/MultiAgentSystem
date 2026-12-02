using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using MultiAgent.App.A2a;
using MultiAgent.App.Agents;
using MultiAgent.App.Models;

var builder = WebApplication.CreateBuilder(args);

var apiKey = builder.Configuration["A2aHost:ApiKey"]
             ?? Environment.GetEnvironmentVariable("AGENT_HOST_API_KEY")
             ?? string.Empty;

var allowedAgents = builder.Configuration
    .GetSection("A2aHost:AllowedAgents")
    .Get<string[]>() ?? ["Research Agent", "Analysis Agent", "Report Agent"];

var agents = new Dictionary<string, IAgent>(StringComparer.OrdinalIgnoreCase)
{
    ["Research Agent"] = new ResearchAgent(),
    ["Analysis Agent"] = new AnalysisAgent(),
    ["Report Agent"] = new ReportAgent(),
};

var app = builder.Build();

app.MapGet("/a2a/v1/health", () => Results.Json(new { status = "ok", service = "MultiAgent.AgentHost" }));

app.MapPost("/a2a/v1/agents/{agentName}/execute", async (
    string agentName,
    A2aExecuteRequest request,
    HttpContext httpContext) =>
{
    if (!Authorize(httpContext, apiKey))
    {
        return Results.Unauthorized();
    }

    if (!allowedAgents.Contains(agentName, StringComparer.OrdinalIgnoreCase))
    {
        return Results.Forbid();
    }

    if (!agents.TryGetValue(agentName, out var agent))
    {
        return Results.NotFound(new { error = $"Agent \"{agentName}\" is not hosted here." });
    }

    var correlationId = httpContext.Request.Headers[A2aHeaderNames.CorrelationId].FirstOrDefault()
                        ?? request.CorrelationId.ToString();
    var taskId = httpContext.Request.Headers[A2aHeaderNames.TaskId].FirstOrDefault()
                 ?? request.TaskId.ToString();

    app.Logger.LogInformation(
        "A2A execute agent={Agent} correlationId={CorrelationId} taskId={TaskId}",
        agentName,
        correlationId,
        taskId);

    var stopwatch = Stopwatch.StartNew();
    var result = await agent.ExecuteAsync(request.Input, httpContext.RequestAborted);
    stopwatch.Stop();

    var response = new A2aExecuteResponse
    {
        AgentName = agent.Name,
        Success = result.Success,
        Output = result.Output,
        ErrorMessage = string.IsNullOrWhiteSpace(result.ErrorMessage) ? null : result.ErrorMessage,
        DurationMs = stopwatch.ElapsedMilliseconds,
    };

    return Results.Json(response);
});

app.Run();

static bool Authorize(HttpContext context, string configuredKey)
{
    if (string.IsNullOrWhiteSpace(configuredKey))
    {
        return true;
    }

    if (!context.Request.Headers.TryGetValue(A2aHeaderNames.ApiKey, out var provided) || string.IsNullOrEmpty(provided))
    {
        return false;
    }

    return FixedTimeEquals(provided.ToString(), configuredKey);
}

static bool FixedTimeEquals(string a, string b)
{
    var aBytes = Encoding.UTF8.GetBytes(a);
    var bBytes = Encoding.UTF8.GetBytes(b);
    return aBytes.Length == bBytes.Length && CryptographicOperations.FixedTimeEquals(aBytes, bBytes);
}