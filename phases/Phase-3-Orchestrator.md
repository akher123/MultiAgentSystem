# Phase 3 — Orchestrator

## Goal

Run the agents in a fixed order, pass each successful output forward, and stop on the first failure. Return a structured workflow result. Console layout stays in `Program.cs`.

## Preconditions

- Phase 2 builds.
- There is still no separate Manager or Planner agent. The sequence is explicit in the orchestrator.

## Files to create

- `MultiAgent.App/Orchestration/AgentOrchestrator.cs`
- `MultiAgent.App/Models/WorkflowResult.cs`

## `WorkflowResult`

Include enough to report the outcome without parsing console text:

- whether the workflow completed
- the final output (empty when it did not complete)
- which agent failed, when one did
- the collected per-agent results, in execution order

`Completed` is true only when every required agent returned `Success` and the final output is non-empty.

## Orchestrator rules

- Receive the agents through the constructor, already in execution order: Research, Analysis, Report.
- Execute them one after another. No parallel work, queues, or retries.
- Pass each successful `Output` as the next agent's input.
- Keep the original user task available when an agent needs it (for example as the first input, or as a separate argument if the signature from Phase 1 is extended in a small, explicit way).
- On `Success == false`, cancellation, or an empty final report: stop immediately.
- Do not run later agents after a failure.
- Never set `Completed` for a failed, cancelled, or empty result.
- Return `WorkflowResult`. Do not own the user-facing report layout here.

## Verify

```bash
dotnet build
```

## Done when

- The orchestrator can be constructed with the three mock agents.
- A failed step prevents every later agent from running.
- A failed or incomplete run cannot be reported as completed.
- The solution builds.
