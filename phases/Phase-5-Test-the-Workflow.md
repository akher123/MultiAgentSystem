# Phase 5 — Test the workflow

## Goal

Prove the version 1 rules with repeatable checks, then add a short README. Version 1 is finished only when this list is true.

## Preconditions

- Phase 4 runs a normal task end to end.

## Cases to verify

| Case | Expected result |
| --- | --- |
| Normal task, for example `Research AI laptops` | Research, then Analysis, then Report. Final output is non-empty mock text. Status is Completed. |
| Empty or whitespace task | Rejected with a helpful message. No agent runs. |
| Simulated Research failure | Analysis and Report do not run. Status is not Completed. The message names Research. |
| Simulated Analysis failure | Report does not run. Status is not Completed. The message names Analysis. |
| Cancellation | Status is not Completed. |
| Empty final report | Treated as failure, not success. |

Prefer a small `MultiAgent.App.Tests` project (xUnit or the test framework already comfortable on this machine) if the tests stay direct: call the orchestrator, do not scrape the console. If a test project would add more machinery than the app, write the same cases as a manual procedure in the README and follow it once.

For the failure and empty-report cases, inject a test double that implements `IAgent` and returns `Success = false` or an empty `Output`. Do not permanently break the mock agents to force a failure.

## README

Add `README.md` at the workspace root with:

- what the app is (mock multi-agent console workflow, not a live model)
- prerequisite: .NET 10 SDK
- how to build: `dotnet build`
- how to run: `dotnet run --project MultiAgent.App`
- the version 1 checklist below

## Definition of done

- [ ] The solution builds successfully.
- [ ] The console accepts a non-empty user task.
- [ ] The three mock agents run in the required order.
- [ ] Outputs are passed from one agent to the next.
- [ ] Failure stops the workflow and is reported accurately.
- [ ] Success is reported only after validation.
- [ ] The output clearly identifies itself as mock/demo output.
- [ ] The README explains how to run the project.

## Out of scope

Do not start OpenAI, a Planner agent, MCP, A2A, persistence, or extra frameworks in this phase. Those are Versions 2–6.
