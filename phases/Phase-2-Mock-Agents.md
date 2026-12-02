# Phase 2 — Mock agents

## Goal

Add three deterministic agents that implement `IAgent`. Their output is labelled sample data. Nothing in this phase calls a model or the network.

## Preconditions

- Phase 1 is reviewed and `dotnet build` succeeds.

## Files to create

- `MultiAgent.App/Agents/ResearchAgent.cs`
- `MultiAgent.App/Agents/AnalysisAgent.cs`
- `MultiAgent.App/Agents/ReportAgent.cs`

## Behavior of every agent

- Implement `IAgent`.
- Expose a stable `Name` (`Research Agent`, `Analysis Agent`, `Report Agent`).
- On the normal path, return `Success = true` and a non-empty, clearly labelled output.
- Honor `CancellationToken` where practical: if cancellation is requested, do not return a successful result.
- Keep the code readable. No packages.

Suggested normal-path outputs (wording can vary; the mock label cannot):

| Agent | Output must show |
| --- | --- |
| Research | Sample/mock findings for the incoming task. State that this is demo data and that no search was performed. |
| Analysis | A short mock analysis derived from the research text it received. |
| Report | A concise mock report assembled from the analysis text it received. |

Each agent may write a one-line working message such as `[Research Agent] Running...`. Final workflow status stays in `Program.cs` (Phase 4), not in the agents. Do not print `Task Completed` or `Workflow status: Completed` from an agent.

## Verify

```bash
dotnet build
```

## Done when

- All three classes implement `IAgent` and the solution builds.
- Research output cannot be read as a real product search.
- Agents do not mark the overall workflow complete.
