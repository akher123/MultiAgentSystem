# Version 5 — Tools and MCP

Prerequisites: Version 4 structured messages.

## Goal

Narrow in-process tools with validation, least-privilege per agent, human approval for consequential actions, and an MCP-style bridge (catalog + invoke) without requiring an external MCP server in this learning build.

## Implementation status

| Item | Status |
| --- | --- |
| `ITool` + `ToolExecutor` with input/output validation | Done |
| `notes.lookup` (Research only, non-consequential) | Done |
| `export.draft` (Report only, consequential, console approval) | Done |
| `AgentToolAllowList` least-privilege in config | Done |
| `McpToolBridge` — list tools + JSON-schema descriptors + invoke | Done |
| No external MCP server (in-process only) | By design |

## Configuration

```json
"Tools": {
  "Enabled": true,
  "McpBridgeEnabled": true,
  "RequireApprovalForConsequential": true,
  "AgentToolAllowList": {
    "Research Agent": [ "notes.lookup" ],
    "Analysis Agent": [],
    "Report Agent": [ "export.draft" ]
  }
}
```

## Approval flow

When **Report Agent** runs `export.draft`, the console prompts:

```text
Approve this action? (y/n):
```

Denial keeps the workflow success path but notes that export was skipped.

## MCP note

This project uses an **MCP-style bridge** (tool catalog and schema-shaped invoke) mapped to in-process `ITool` implementations. Connecting a real MCP server (stdio/HTTP) is a follow-up for production scenarios — not required for the learning exercise.

## Definition of done

- [x] `dotnet test` passes
- [ ] Interactive run: approve export at prompt, see export JSON in report
- [ ] Interactive run: deny export, see skip message

## Still out of scope

Version 6 cross-process A2A.