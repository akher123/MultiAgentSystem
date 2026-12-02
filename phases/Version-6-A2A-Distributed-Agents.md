# Version 6 — A2A / distributed agents

Prerequisites: Version 5 tools and stable orchestration.

## Goal

Run selected agents in a **separate process** over HTTP (A2A-style), with API-key authorization, timeouts, transport retries, and correlation headers for observability.

## Implementation status

| Item | Status |
| --- | --- |
| `MultiAgent.AgentHost` — HTTP service on port 5188 | Done |
| `POST /a2a/v1/agents/{name}/execute` + `GET /a2a/v1/health` | Done |
| `RemoteAgentClient` implements `IAgent` over HTTP | Done |
| Headers: `X-Agent-Api-Key`, `X-Correlation-Id`, `X-Task-Id` | Done |
| `A2aOptions`: `InProcess` vs `Distributed`, per-agent remote flags | Done |
| Transport timeout and bounded retry | Done |
| Host agent allow list + optional API key | Done |

## Try distributed mode

**Terminal 1 — agent host**

```bash
$env:AGENT_HOST_API_KEY = "dev-shared-key"
dotnet run --project MultiAgent.AgentHost
```

**Terminal 2 — console (client)**

Set in `appsettings.json` or environment:

```json
"A2a": {
  "Mode": "Distributed",
  "ApiKey": "dev-shared-key",
  "RemoteAgents": {
    "Research Agent": true,
    "Analysis Agent": true,
    "Report Agent": true
  }
}
```

```bash
$env:AGENT_CLIENT_API_KEY = "dev-shared-key"
dotnet run --project MultiAgent.App
```

Research/Analysis/Report lines show `(A2A remote)` when remote is enabled.

## Default

`A2a:Mode` is **InProcess** — same single-machine workflow as before; no host required.

## Still out of scope

Full Google A2A protocol compliance, mutual TLS, and multi-host production deployment (follow-up learning).