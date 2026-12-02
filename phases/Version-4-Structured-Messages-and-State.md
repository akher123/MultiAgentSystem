# Version 4 — Structured messages and state

Do not start until the planner and orchestrator in Version 3 agree on a validated plan.

## Goal

Replace plain strings between steps with an explicit message contract, and make failures easier to trace.

## Work

- Introduce a message/task contract with task ID, sender, recipient, message type, payload, and status.
- Persist workflow state only if a real need shows up. In-memory state remains acceptable until then.
- Add structured logging and trace or correlation IDs.
- Add bounded retries and clear failure reasons.

## Still out of scope

MCP and cross-process A2A.
