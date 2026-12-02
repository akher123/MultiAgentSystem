using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MultiAgent.App.Agents;
using MultiAgent.App.Composition;
using MultiAgent.App.Configuration;
using MultiAgent.App.Models;
using MultiAgent.App.Logging;
using MultiAgent.App.Messaging;
using MultiAgent.App.Orchestration;
using MultiAgent.App.Planning;
using MultiAgent.App.Services;
using MultiAgent.App.A2a;
using MultiAgent.App.State;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .AddEnvironmentVariables()
    .AddUserSecrets(typeof(Program).Assembly, optional: true)
    .Build();

var services = new ServiceCollection();

services.Configure<OpenAIOptions>(configuration.GetSection(OpenAIOptions.SectionName));
services.Configure<AgentBackendOptions>(configuration.GetSection(AgentBackendOptions.SectionName));
services.Configure<PlannerOptions>(configuration.GetSection(PlannerOptions.SectionName));
services.Configure<ToolsOptions>(configuration.GetSection(ToolsOptions.SectionName));
services.Configure<A2aOptions>(configuration.GetSection(A2aOptions.SectionName));
services.AddMultiAgentTools();

services.PostConfigure<A2aOptions>(options =>
{
    if (string.IsNullOrWhiteSpace(options.ApiKey))
    {
        options.ApiKey = Environment.GetEnvironmentVariable("AGENT_CLIENT_API_KEY");
    }
});

services.AddHttpClient(RemoteAgentClient.HttpClientName, (sp, client) =>
{
    var options = sp.GetRequiredService<IOptions<A2aOptions>>().Value;
    client.Timeout = TimeSpan.FromSeconds(Math.Max(1, options.RequestTimeoutSeconds));
});

services.PostConfigure<OpenAIOptions>(options =>
{
    if (string.IsNullOrWhiteSpace(options.ApiKey))
    {
        options.ApiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
    }
});

var agentBackends = new AgentBackendOptions();
configuration.GetSection(AgentBackendOptions.SectionName).Bind(agentBackends);

var plannerOptions = new PlannerOptions();
configuration.GetSection(PlannerOptions.SectionName).Bind(plannerOptions);

var toolsOptions = new ToolsOptions();
configuration.GetSection(ToolsOptions.SectionName).Bind(toolsOptions);

var a2aOptions = new A2aOptions();
configuration.GetSection(A2aOptions.SectionName).Bind(a2aOptions);

var needsOpenAi = agentBackends.UsesOpenAi
                  || (plannerOptions.Enabled && PlannerOptions.IsOpenAi(plannerOptions.Backend));

if (needsOpenAi)
{
    services.AddSingleton<IOpenAIService, OpenAIService>();
}

var provider = services.BuildServiceProvider();

Console.WriteLine("=== Multi-Agent Learning Project ===");
PrintAgentBackends(agentBackends);
PrintPlanner(plannerOptions);
PrintTools(provider, toolsOptions);
PrintA2a(a2aOptions);

foreach (var warning in agentBackends.GetUnknownBackendWarnings())
{
    Console.WriteLine($"Warning: {warning}");
}

if (needsOpenAi && !OpenAIStartupValidator.TryEnsureReady(provider, out var openAiError))
{
    Console.WriteLine(openAiError);
    return;
}

Console.Write("Enter your task: ");

var task = Console.ReadLine();
if (string.IsNullOrWhiteSpace(task))
{
    Console.WriteLine("A task is required. Enter a short description of what you want the workflow to process.");
    return;
}

IReadOnlyList<IAgent> agents;
try
{
    agents = AgentPipelineFactory.CreateAgents(provider);
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
    return;
}

var stateStore = new InMemoryWorkflowStateStore();
var workflowLogger = new ConsoleWorkflowLogger();
var workflowRun = stateStore.StartWorkflow(task);
List<AgentMessage> preludeMessages = [];

Console.WriteLine($"Trace ID: {workflowRun.CorrelationId}");

var orchestrator = new AgentOrchestrator(agents, stateStore, workflowLogger);
IReadOnlyList<string> steps;
PlannerOptions runLimits = plannerOptions;

if (plannerOptions.Enabled)
{
    Console.WriteLine();
    var planner = PlannerFactory.Create(provider, plannerOptions);
    var planResult = await planner.CreatePlanAsync(task);

    if (!planResult.Success || planResult.Plan is null)
    {
        Console.WriteLine($"Planning failed: {planResult.ErrorMessage}");
        Console.WriteLine();
        Console.WriteLine("Workflow status: Not completed");
        return;
    }

    var validation = WorkflowPlanValidator.Validate(planResult.Plan, plannerOptions);
    if (!validation.IsValid)
    {
        Console.WriteLine("Plan validation failed:");
        foreach (var error in validation.Errors)
        {
            Console.WriteLine($"  - {error}");
        }

        Console.WriteLine();
        Console.WriteLine("Workflow status: Not completed");
        return;
    }

    PrintPlan(planResult.Plan);
    steps = planResult.Plan.AgentNamesInOrder;

    var planMessage = new AgentMessage
    {
        MessageId = Guid.NewGuid(),
        TaskId = workflowRun.TaskId,
        CorrelationId = workflowRun.CorrelationId,
        Sender = "Planner Agent",
        Recipient = "Orchestrator",
        MessageType = AgentMessageType.Plan,
        Payload =
            $"taskType={planResult.Plan.TaskType}; steps={string.Join(" | ", planResult.Plan.AgentNamesInOrder)}",
        Status = AgentMessageStatus.Succeeded,
    };
    preludeMessages.Add(planMessage);
    stateStore.AppendMessage(workflowRun.TaskId, planMessage);
}
else
{
    steps = agents.Select(static a => a.Name).ToList();
    runLimits = plannerOptions;
}

Console.WriteLine();
Console.WriteLine("[Orchestrator] Workflow started.");

var result = await orchestrator.RunAsync(
    task,
    steps,
    runLimits,
    workflowRun,
    preludeMessages);

Console.WriteLine();

if (result.Completed)
{
    Console.WriteLine("=== FINAL REPORT ===");
    Console.WriteLine(result.FinalOutput);
    Console.WriteLine();
    Console.WriteLine($"Workflow status: Completed (trace {result.CorrelationId}, messages: {result.Messages.Count})");
    return;
}

if (!string.IsNullOrEmpty(result.FailureMessage))
{
    Console.WriteLine(result.FailureMessage);
}

if (!string.IsNullOrEmpty(result.FailedAgentName))
{
    Console.WriteLine($"Workflow failed at: {result.FailedAgentName}");
}

var lastStep = result.StepResults.LastOrDefault();
if (lastStep is { Success: false } && !string.IsNullOrEmpty(lastStep.ErrorMessage))
{
    Console.WriteLine(lastStep.ErrorMessage);
}

Console.WriteLine();
Console.WriteLine("Workflow status: Not completed");

static void PrintAgentBackends(AgentBackendOptions options)
{
    Console.WriteLine(
        $"Agent backends — Research: {options.Research}, Analysis: {options.Analysis}, Report: {options.Report}");
    if (options.UsesOpenAi)
    {
        Console.WriteLine(
            "OpenAI agents call the API (billing applies). Key: OPENAI_API_KEY or user secret OpenAI:ApiKey.");
    }
}

static void PrintPlanner(PlannerOptions options)
{
    var state = options.Enabled
        ? $"enabled ({options.Backend})"
        : "disabled (fixed Research → Analysis → Report)";
    Console.WriteLine(
        $"Planner — {state}; max steps: {options.MaxSubtasks}, retries: {options.MaxRetries}, timeout: {options.WorkflowTimeoutSeconds}s");
}

static void PrintPlan(WorkflowPlan plan)
{
    Console.WriteLine($"Validated plan — task type: {plan.TaskType}");
    Console.WriteLine("Steps: " + string.Join(" → ", plan.AgentNamesInOrder));
}

static void PrintA2a(A2aOptions options)
{
    var mode = A2aOptions.IsDistributed(options.Mode) ? "Distributed" : "InProcess";
    Console.WriteLine($"A2A — mode: {mode}, base URL: {options.BaseUrl}");
    if (A2aOptions.IsDistributed(options.Mode))
    {
        foreach (var (agent, remote) in options.RemoteAgents)
        {
            if (remote)
            {
                Console.WriteLine($"  - remote: {agent}");
            }
        }
    }
}

static void PrintTools(IServiceProvider provider, ToolsOptions options)
{
    if (!options.Enabled)
    {
        Console.WriteLine("Tools — disabled");
        return;
    }

    Console.WriteLine("Tools — enabled (least-privilege per agent)");
    var bridge = provider.GetRequiredService<MultiAgent.App.Tools.Mcp.McpToolBridge>();
    if (bridge.IsEnabled)
    {
        Console.WriteLine("MCP-style bridge — enabled (in-process catalog, no external MCP server)");
        foreach (var tool in bridge.ListTools())
        {
            var flag = tool.IsConsequential ? ", consequential" : "";
            Console.WriteLine($"  - {tool.Name}{flag}: {tool.Description}");
        }
    }
    else
    {
        Console.WriteLine("MCP-style bridge — disabled");
    }
}