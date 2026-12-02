# Version 2 — OpenAI integration

Do not start until version 1 (Phases 0–5) builds, runs, and passes its checks.

## Goal

Call the OpenAI API from one agent at a time, behind a service the agents share. The orchestrator still does not talk to the API.

## Work

- Add an `IOpenAIService` abstraction and one implementation that uses the current supported OpenAI .NET SDK, or the official HTTP API if no supported SDK fits.
- Explain the package and version before adding it. Do not invent package versions.
- Read the API key from an environment variable or .NET user secrets. Never hard-code it and never commit it.
- Put the model name and related settings in configuration.
- Replace one mock agent at a time with an AI-backed implementation. Leave the others as mocks until that one replacement works.
- Handle timeouts, rate limits, API errors, cancellation, and token or cost awareness.
- Keep API calls outside the orchestrator.
- Do not describe an agent as AI-powered until it actually calls a model.

## Still out of scope

Planner/Manager agent, structured message bus, persistence, MCP, and A2A.
