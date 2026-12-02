# Multi-Agent System — Phase Guides

Learning project: a .NET 10 console app that takes one user task, runs three mock agents in order, validates the result, and prints a final report or a clear failure.

Work one phase at a time. Build and run before starting the next phase. Version 1 is Phases 0–5. Versions 2–6 stay closed until version 1 builds, runs, and passes its checks.

**Environment:** .NET SDK `10.0.403` is installed. Target `net10.0`. The workspace is already `d:\Assignment\MultiAgentSystem`. Create the solution in this folder. Do not create another `MultiAgentSystem` directory inside it.

| Order | Guide | Outcome |
| --- | --- | --- |
| 0 | [Phase 0 — Solution and project](Phase-0-Solution-and-Project.md) | Solution and console project build |
| 1 | [Phase 1 — Models and interface](Phase-1-Models-and-Interface.md) | `AgentResult` and `IAgent` |
| 2 | [Phase 2 — Mock agents](Phase-2-Mock-Agents.md) | Research, Analysis, and Report agents |
| 3 | [Phase 3 — Orchestrator](Phase-3-Orchestrator.md) | Sequential fail-fast workflow |
| 4 | [Phase 4 — Console application](Phase-4-Console-Application.md) | Prompt, validation, and printed result |
| 5 | [Phase 5 — Test the workflow](Phase-5-Test-the-Workflow.md) | Checks and a short README |

Stop after Phase 1 and review before Phase 2.

Later roadmap (do not start yet):

- [Version 2 — OpenAI integration](Version-2-OpenAI-Integration.md)
- [Version 3 — Planner / Manager agent](Version-3-Planner-Manager-Agent.md)
- [Version 4 — Structured messages and state](Version-4-Structured-Messages-and-State.md)
- [Version 5 — Tools and MCP](Version-5-Tools-and-MCP.md)
- [Version 6 — A2A / distributed agents](Version-6-A2A-Distributed-Agents.md)

Source specification: [MultiAgentSystem-Development-Plan.md](../MultiAgentSystem-Development-Plan.md).
