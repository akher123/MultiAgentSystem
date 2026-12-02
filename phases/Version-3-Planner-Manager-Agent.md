# Version 3 — Planner / Manager agent

Do not start until Version 2 is working for the agents that were switched to the API.

## Goal

Let a Planner/Manager agent turn a user request into a structured plan. The orchestrator still executes and validates that plan. Model output never runs arbitrary code.

## Work

- Add a Planner/Manager agent that proposes subtasks or a plan.
- Validate the plan before any step runs.
- Allow only known agent names and supported task types.
- Cap the number of subtasks, retries, and total execution time.
- Keep execution, failure handling, and the completed/not-completed decision in the orchestrator.

## Still out of scope

Distributed agents, MCP, and a general tool runtime.
