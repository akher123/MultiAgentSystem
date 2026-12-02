# Version 4 — Structured messages and state

Prerequisites: Version 3 planner + orchestrator.

## Goal

Replace plain string handoffs between steps with an explicit message contract, keep workflow state in memory, and add trace/correlation logging.

## Implementation status

| Item | Status |
| --- | --- |
| `AgentMessage` (task ID, correlation ID, sender, recipient, type, payload, status, failure reason) | Done |
| `InMemoryWorkflowStateStore` | Done |
| JSON structured console logging (`ConsoleWorkflowLogger`) | Done |
| Orchestrator emits StepRequest / StepResponse per agent | Done |
| Plan message when planner is enabled | Done |
| Trace ID printed at startup and on completion | Done |
| Bounded retries (from Planner options) with log events | Done |

## Message types

- `UserTask` — user input to orchestrator
- `Plan` — validated planner output
- `StepRequest` / `StepResponse` — orchestrator ↔ agent
- `System` — reserved for future use

## Trace ID

The console prints `Trace ID: {correlationId}` at the start of a run. Structured log lines are JSON with the same `correlationId`.

## Configuration

No extra section required. State is **in-memory only** for this learning project (not persisted to disk).

## Definition of done

- [x] `dotnet test` passes
- [x] Console run shows Trace ID and structured JSON log lines during workflow
- [x] Failed steps include `FailureReason` on response messages and on workflow state

## Still out of scope

MCP, cross-process A2A, database persistence (Version 6).