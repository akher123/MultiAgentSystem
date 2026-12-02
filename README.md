# Multi-Agent System

A .NET 10 console learning project. You enter a task; the app runs three agents in sequence (Research → Analysis → Report), validates the chain, and prints a final report or a clear failure.

**Version 2** adds optional OpenAI-backed agents. By default all agents stay **mock**; enable OpenAI one agent at a time in `appsettings.json`.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (`net10.0`)
- For OpenAI agents: an [OpenAI API key](https://platform.openai.com/api-keys) and API billing (separate from ChatGPT Plus)

## Build and run

From the repository root:

```bash
dotnet build
dotnet run --project MultiAgent.App
```

Enter a short task when prompted (for example `Research AI laptops`).

## OpenAI setup (Version 2)

NuGet packages used:

- **OpenAI** `2.15.0` — official .NET SDK for the Chat Completions API
- **Microsoft.Extensions.Configuration.*** — `appsettings.json`, environment variables, user secrets

### API key (never commit)

Use **one** of these:

1. Environment variable (recommended for CI and shells):

   ```powershell
   $env:OPENAI_API_KEY = "sk-..."
   ```

2. .NET user secrets (recommended for local dev):

   ```bash
   dotnet user-secrets set "OpenAI:ApiKey" "sk-..." --project MultiAgent.App
   ```

The app also reads `OpenAI:ApiKey` from configuration if set via environment (`OpenAI__ApiKey`).

### Enable AI agents one at a time

Edit [MultiAgent.App/appsettings.json](MultiAgent.App/appsettings.json):

```json
{
  "OpenAI": {
    "Model": "gpt-4o-mini",
    "MaxOutputTokens": 800,
    "RequestTimeoutSeconds": 90
  },
  "Agents": {
    "Research": "OpenAI",
    "Analysis": "Mock",
    "Report": "Mock"
  }
}
```

Valid values: `Mock` or `OpenAI` (case-insensitive).

Startup prints which backend each agent uses. OpenAI agents log model and token usage to the console (for cost awareness).

### Model settings

| Setting | Purpose |
| --- | --- |
| `OpenAI:Model` | Chat model id (default `gpt-4o-mini`) |
| `OpenAI:MaxOutputTokens` | Cap on completion length |
| `OpenAI:RequestTimeoutSeconds` | Per-request timeout |

## Tests

```bash
dotnet test
```

Workflow tests use **mock** agents only. `AiResearchAgentTests` use a fake `IOpenAIService` (no live API calls).

## Manual check (empty input)

Run the app and press Enter without typing a task. You should see a helpful rejection message and **no** agent “Running…” lines.

## Project layout

```text
MultiAgent.App/          Console app, agents, orchestration, OpenAI service
MultiAgent.App.Tests/    xUnit workflow and agent tests
phases/                  Phase-by-phase guides (Version 2+ roadmap)
```

Full specification: [MultiAgentSystem-Development-Plan.md](MultiAgentSystem-Development-Plan.md).

## Version 1 (complete)

Mock-only workflow with sequential orchestration — see [phases/](phases/) Phases 0–5.

## Version 2

- [x] `IOpenAIService` + `OpenAIService` (OpenAI SDK 2.15.0)
- [x] Configuration and secrets for API key and model
- [x] AI implementations for Research, Analysis, and Report (select via config)
- [x] Error handling: timeout, rate limit (429), API errors, cancellation
- [x] Fail-fast if any agent uses OpenAI but the API key is missing (before the task prompt)
- [x] Warning if an agent backend is not `Mock` or `OpenAI`
- [ ] You: add API key, set one agent to `OpenAI`, and run end-to-end (see [phases/Version-2-OpenAI-Integration.md](phases/Version-2-OpenAI-Integration.md))

## Version 3 (Planner)

With **Planner:Enabled** (default in `appsettings.json`), a **Planner Agent** proposes steps before the orchestrator runs. Plans are validated (known agents, supported task types, max steps). Limits: `MaxRetries`, `WorkflowTimeoutSeconds`.

- Mock planner: deterministic Research → Analysis → Report (`research-report` if the task mentions “report”).
- OpenAI planner: set `Planner:Backend` to `OpenAI` (requires API key).

Set `Planner:Enabled` to `false` for the original fixed pipeline without planning. Details: [phases/Version-3-Planner-Manager-Agent.md](phases/Version-3-Planner-Manager-Agent.md).

## Version 4 (Structured messages and state)

Each workflow run gets a **Trace ID** (correlation ID). The orchestrator records `AgentMessage` objects (sender, recipient, type, payload, status) and keeps run state in memory. The console emits **JSON structured logs** for step start, retry, failure, and completion. See [phases/Version-4-Structured-Messages-and-State.md](phases/Version-4-Structured-Messages-and-State.md).

## Version 5 (Tools and MCP-style bridge)

Agents call **narrow tools** through `IToolExecutor` with validation and per-agent allow lists. **Consequential** tools (`export.draft`) require console **y/n** approval. An in-process **MCP-style bridge** lists tools and JSON input schemas — no external MCP server in this repo. See [phases/Version-5-Tools-and-MCP.md](phases/Version-5-Tools-and-MCP.md).

## Version 6 (A2A-style distributed agents)

**MultiAgent.AgentHost** exposes agents over HTTP (`http://localhost:5188`). The console app can call **remote** agents via `RemoteAgentClient` when `A2a:Mode` is `Distributed`. API keys: `AGENT_HOST_API_KEY` (host) and `AGENT_CLIENT_API_KEY` (client). Default remains **InProcess**. See [phases/Version-6-A2A-Distributed-Agents.md](phases/Version-6-A2A-Distributed-Agents.md).

```bash
dotnet run --project MultiAgent.AgentHost   # terminal 1
dotnet run --project MultiAgent.App       # terminal 2 (with Distributed config)
```