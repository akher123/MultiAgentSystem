# Multi-Agent System (Version 1)

A .NET 10 console learning project. You enter a task; the app runs three **mock** agents in sequence (Research → Analysis → Report), validates the chain, and prints a final report or a clear failure. Output is labelled demo data. There is no OpenAI call, web search, or external API in this version.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (this repo targets `net10.0`)

Check your install:

```bash
dotnet --list-sdks
```

## Build and run

From the repository root:

```bash
dotnet build
dotnet run --project MultiAgent.App
```

Enter a short task when prompted (for example `Research AI laptops`).

## Tests

```bash
dotnet test
```

Tests exercise `AgentOrchestrator` with real mock agents and injected stubs. They do not depend on console scraping.

## Manual check (empty input)

The automated tests do not drive `stdin`. Once, run the app and press Enter without typing a task. You should see a helpful rejection message and **no** agent “Running…” lines.

## Project layout

```text
MultiAgent.App/          Console app, agents, models, orchestrator
MultiAgent.App.Tests/    xUnit workflow tests
phases/                  Phase-by-phase build guides
```

Full specification: [MultiAgentSystem-Development-Plan.md](MultiAgentSystem-Development-Plan.md).

## Version 1 definition of done

- [x] The solution builds successfully.
- [x] The console accepts a non-empty user task.
- [x] The three mock agents run in the required order.
- [x] Outputs are passed from one agent to the next.
- [x] Failure stops the workflow and is reported accurately.
- [x] Success is reported only after validation.
- [x] The output clearly identifies itself as mock/demo output.
- [x] The README explains how to run the project.

## What is not in version 1

OpenAI integration, Planner/Manager agent, persistence, MCP, and A2A are described under [phases/](phases/) for later versions only.