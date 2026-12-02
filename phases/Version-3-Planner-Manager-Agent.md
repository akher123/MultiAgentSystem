# Version 3 — Planner / Manager agent

Prerequisites: Version 2 code is in place (OpenAI agents optional).

## Goal

A Planner turns a user request into a structured, validated plan. The orchestrator executes that plan only. Model output never runs arbitrary code.

## Implementation status

| Item | Status |
| --- | --- |
| `IWorkflowPlanner` + mock and OpenAI planners | Done |
| `WorkflowPlan` + validation (known agents, task types, max steps) | Done |
| `PlannerOptions` limits (max subtasks, retries, workflow timeout) | Done |
| Orchestrator runs planned agent order; retries and timeout | Done |
| Planner does not execute agents | Done |
| Config in `appsettings.json` `Planner` section | Done |

## Configuration

```json
"Planner": {
  "Enabled": true,
  "Backend": "Mock",
  "MaxSubtasks": 3,
  "MaxRetries": 0,
  "WorkflowTimeoutSeconds": 300,
  "SupportedTaskTypes": [ "research-report", "general" ]
}
```

- **Backend:** `Mock` (default deterministic 3-step plan) or `OpenAI` (JSON plan from model; requires API key).
- Set **Enabled:** `false` to restore the fixed Research → Analysis → Report path without planning.

## Allowed agents (only)

- `Research Agent`
- `Analysis Agent`
- `Report Agent`

Each may appear at most once in a plan.

## OpenAI planner

Set `"Backend": "OpenAI"` and configure the API key (same as Version 2). The model must return JSON with `taskType` and `steps`; invalid JSON or agents are rejected before execution.

## Definition of done

- [x] `dotnet test` passes
- [ ] Console run with mock planner shows validated plan and completes workflow
- [ ] Optional: OpenAI planner with key (after mock works)

## Still out of scope

Distributed agents, MCP, and a general tool runtime (Versions 5–6).