# Version 2 — OpenAI integration

Prerequisites: version 1 (Phases 0–5) builds, runs, and passes tests.

## Goal

Call the OpenAI API from one agent at a time, behind a service the agents share. The orchestrator still does not talk to the API.

## Implementation status

| Item | Status |
| --- | --- |
| `IOpenAIService` + `OpenAIService` (NuGet **OpenAI** 2.15.0) | Done |
| API key via `OPENAI_API_KEY`, user secrets `OpenAI:ApiKey`, or config env override | Done |
| Model settings in `appsettings.json` (`OpenAI` section) | Done |
| Per-agent `Mock` / `OpenAI` in `Agents` section | Done |
| `AiResearchAgent`, `AiAnalysisAgent`, `AiReportAgent` | Done |
| Timeouts, 429 rate limit, API errors, cancellation | Done |
| Token counts logged per OpenAI agent step | Done |
| Fail-fast API key check **before** task prompt when any agent uses OpenAI | Done |
| Warning when agent backend is neither `Mock` nor `OpenAI` | Done |
| Orchestrator unchanged (no API calls) | Done |

## Enable OpenAI (one agent at a time)

1. Set API key (never commit):

   ```bash
   dotnet user-secrets set "OpenAI:ApiKey" "sk-..." --project MultiAgent.App
   ```

   Or environment variable `OPENAI_API_KEY`.

2. Edit [MultiAgent.App/appsettings.json](../MultiAgent.App/appsettings.json):

   ```json
   "Agents": {
     "Research": "OpenAI",
     "Analysis": "Mock",
     "Report": "Mock"
   }
   ```

3. Run and verify token lines:

   ```bash
   dotnet run --project MultiAgent.App
   ```

4. After Research works, set `Analysis` to `OpenAI`, then `Report`.

See [README.md](../README.md) for full options.

## Definition of done (Version 2)

- [x] `dotnet test` passes without a live API key
- [ ] Live run: Research = `OpenAI`, others `Mock` — workflow completes
- [ ] Live run: enable Analysis, then Report (one step at a time)
- [x] Secrets and configuration documented
- [x] Fail-fast when OpenAI is enabled but key is missing

## Still out of scope

Planner/Manager agent, structured message bus, persistence, MCP, and A2A (Versions 3–6).