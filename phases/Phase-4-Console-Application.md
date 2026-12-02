# Phase 4 — Console application

## Goal

Wire `Program.cs` so a person can type a task and see either a mock final report or a clear failure.

## Preconditions

- Phase 3 builds.
- Agents and the orchestrator already exist.

## Change

Update `MultiAgent.App/Program.cs` only, unless a tiny helper is required to keep `Main` readable.

`Program.cs` should:

1. Print a short header, for example `=== Multi-Agent Learning Project ===`.
2. Prompt: `Enter your task:`.
3. Reject empty or whitespace-only input with a helpful message, and exit before any agent runs.
4. Construct `ResearchAgent`, `AnalysisAgent`, and `ReportAgent` in that order.
5. Construct `AgentOrchestrator` with those agents.
6. Call the orchestrator with the task.
7. Print which agent is running, then either the final report or the failure.

## Success output

Illustrative only. Wording may vary, but the mock label and the completed status are required:

```text
=== Multi-Agent Learning Project ===
Enter your task: Research AI laptops

[Orchestrator] Workflow started.
[Research Agent] Running...
[Analysis Agent] Running...
[Report Agent] Running...

=== FINAL REPORT ===
Sample report based on the mock research and analysis outputs.

Workflow status: Completed
```

The report text must identify itself as mock or demo data. It must not claim that products were researched.

## Failure output

- Name the agent that failed.
- Do not print `Task Completed` or `Workflow status: Completed`.
- Do not print later agents as if they ran.

## Verify

```bash
dotnet build
dotnet run --project MultiAgent.App
```

Try one non-empty task and confirm the three agents appear in order and the status is `Completed`.

## Done when

- A non-empty task produces the mock report and `Workflow status: Completed`.
- Empty input is rejected before the workflow starts.
- Failure text names the failed agent and does not claim completion.
