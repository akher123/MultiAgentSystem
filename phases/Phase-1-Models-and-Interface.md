# Phase 1 — Models and interface

## Goal

Add the shared result type and the agent contract. Do not implement agents or the orchestrator yet.

## Preconditions

- Phase 0 is done and `dotnet build` succeeds.

## Files to create

- `MultiAgent.App/Models/AgentResult.cs`
- `MultiAgent.App/Agents/IAgent.cs`

`WorkflowResult` belongs in Phase 3. Do not add it here.

## `IAgent`

```csharp
public interface IAgent
{
    string Name { get; }

    Task<AgentResult> ExecuteAsync(
        string input,
        CancellationToken cancellationToken = default);
}
```

## `AgentResult`

Include at least:

- `AgentName` (string)
- `Output` (string)
- `Success` (bool)

Add `ErrorMessage` (string) so a failed step can say what went wrong. Do not add extra status enums, metadata bags, or base classes.

Use a namespace consistent with the project (`MultiAgent.App.Models` / `MultiAgent.App.Agents`). Method signatures stay asynchronous (`Task` / `Task<T>`) even though version 1 does not call external services.

## Verify

```bash
dotnet build
```

## Done when

- Both files exist and the solution builds.
- No agent classes, orchestrator, or OpenAI types were added.

Stop here and review before Phase 2.
