# Multi-Agent AI System with .NET --- Development Plan

> **Purpose:** A learning project for building a small multi-agent
> system in C#/.NET, using Cursor as the coding assistant.
>
> **Approach:** Build the orchestration foundation first with mock
> agents. Add the OpenAI integration only after the first version runs
> successfully.

## 1. Project goal

Build a .NET console application that accepts a task from a user, passes
it through a sequence of specialized agents, validates the results, and
returns a final response.

Example user task:

> Research AI laptops, analyze the findings, and prepare a concise
> report.

The first version is a **mock multi-agent workflow**, not yet an
AI-powered system. Each mock agent performs simple deterministic work so
that the project can demonstrate the control flow and boundaries between
agents without requiring an API key.

## 2. Key concepts and responsibilities

Keep these responsibilities distinct:

-   **Orchestrator:** Ordinary application code that controls execution
    order, passes outputs between agents, handles failures, and decides
    when the workflow ends.
-   **Agent:** A component with one defined responsibility and an
    `ExecuteAsync` operation.
-   **Manager / Planner Agent (later phase):** An AI-powered component
    that interprets a user task and proposes subtasks or a plan. It is
    not required in the first version.
-   **Validator:** Checks whether the required agent steps succeeded and
    whether their outputs are usable.
-   **OpenAI service (later phase):** Encapsulates calls to the OpenAI
    API. Agents use this service rather than each creating their own API
    client.

**Important:** In version 1, do not create a separate Manager Agent. Use
a simple, explicit sequence in the Orchestrator. In a later version, add
a Planner/Manager Agent that proposes a plan, while the Orchestrator
remains responsible for executing and validating that plan.

## 3. High-level architecture

``` mermaid
flowchart TD
    U[User enters a task] --> P[.NET Console / Program.cs]
    P --> O[Agent Orchestrator]
    O --> R[Research Agent]
    R --> A[Analysis Agent]
    A --> W[Report Agent]
    W --> V{Validate results}
    V -->|All required steps succeeded| F[Return final result]
    V -->|A step failed| E[Return a clear failure]
    F --> U
    E --> U
```

Version 1 runs agents sequentially. It does not need MCP, A2A, message
queues, distributed agents, a database, or parallel execution.

## 4. Technology choices

  -----------------------------------------------------------------------
  Area                                Version 1 choice
  ----------------------------------- -----------------------------------
  Language                            C#

  Runtime                             .NET 10 (use the installed SDK;
                                      .NET 8 or 9 can be used if required
                                      by the development environment)

  Application type                    Console application

  Orchestration                       Custom C# code

  Agent implementation                Mock / deterministic agents

  State                               In-memory

  AI model                            None in version 1

  External protocols                  None in version 1
  -----------------------------------------------------------------------

Later, add the OpenAI API through a supported .NET SDK or the official
API over HTTP. ChatGPT subscriptions and API billing are separate; an
API key and API billing may be required.

## 5. Proposed solution structure

``` text
MultiAgentSystem/
├── MultiAgentSystem.sln
└── MultiAgent.App/
    ├── MultiAgent.App.csproj
    ├── Program.cs
    ├── Agents/
    │   ├── IAgent.cs
    │   ├── ResearchAgent.cs
    │   ├── AnalysisAgent.cs
    │   └── ReportAgent.cs
    ├── Models/
    │   ├── AgentResult.cs
    │   └── WorkflowResult.cs
    └── Orchestration/
        └── AgentOrchestrator.cs
```

Keep version 1 small. Do not add folders or abstractions that are not
needed yet.

## 6. Version 1 functional requirements

1.  The console application prompts the user to enter a task.
2.  The application rejects an empty or whitespace-only task with a
    helpful message.
3.  The Orchestrator executes these agents in order:
    1.  Research Agent
    2.  Analysis Agent
    3.  Report Agent
4.  Each agent receives the previous step's output, as well as the
    original task if needed.
5.  Each agent returns a structured result containing at least:
    -   `AgentName`
    -   `Output`
    -   `Success`
6.  If an agent fails, stop the workflow and report which agent failed.
    Do not print "Task Completed".
7.  If all required agents succeed and the final output is non-empty,
    return the final report and mark the workflow completed.
8.  Display clear console messages showing which agent is running.
9.  Use asynchronous method signatures (`Task` / `Task<T>`)
    consistently, even though mock agents do not call external services.
10. Keep the code readable and buildable; avoid unnecessary packages.

## 7. Implementation plan for Cursor

Complete one phase at a time. After each phase, build and run the
application before moving on.

### Phase 0 --- Inspect the environment

-   Check the installed SDK with `dotnet --info` and
    `dotnet --list-sdks`.
-   If .NET 10 is installed, target `net10.0`.
-   Otherwise, use an installed supported SDK and explain the chosen
    target framework.
-   Create the solution and console project.

Suggested commands:

``` bash
mkdir MultiAgentSystem
cd MultiAgentSystem
dotnet new sln -n MultiAgentSystem
dotnet new console -n MultiAgent.App
dotnet sln add MultiAgent.App/MultiAgent.App.csproj
```

### Phase 1 --- Create the core models and interface

Create:

-   `Models/AgentResult.cs`
-   `Agents/IAgent.cs`

Use a common interface such as:

``` csharp
public interface IAgent
{
    string Name { get; }

    Task<AgentResult> ExecuteAsync(
        string input,
        CancellationToken cancellationToken = default);
}
```

Use a result model with `AgentName`, `Output`, and `Success`. Add an
error message field if useful, but do not over-engineer it.

### Phase 2 --- Implement mock agents

Create `ResearchAgent`, `AnalysisAgent`, and `ReportAgent`.

For now, each agent should: - implement `IAgent`; - print a short
"working" message; - return a deterministic, clearly labelled output; -
return `Success = true` for the normal path; - support cancellation
where practical.

Do not pretend the mock research agent has searched the internet. Its
output should clearly be sample/mock data.

### Phase 3 --- Implement the Orchestrator

Create `Orchestration/AgentOrchestrator.cs`.

The Orchestrator should: - receive the agents through constructor
injection; - execute them in the specified order; - pass each successful
output to the next agent; - stop immediately on failure or
cancellation; - collect the results for inspection; - return a
structured workflow result rather than only writing to the console; -
never mark a failed or incomplete workflow as completed.

Keep console presentation primarily in `Program.cs`, not scattered
throughout the agent classes.

### Phase 4 --- Wire up the console application

In `Program.cs`: - register the three mock agents in order; - construct
the Orchestrator; - read and validate the user's task; - call the
Orchestrator; - display the final result or a clear failure message.

### Phase 5 --- Test the workflow

At minimum, verify:

-   a normal task runs through all three agents in order;
-   empty input is rejected;
-   a simulated Research Agent failure stops later agents from running;
-   a simulated Analysis Agent failure stops the Report Agent;
-   cancellation does not produce a completed status;
-   an empty final report is not treated as success.

Use simple unit tests if practical; otherwise provide a repeatable
manual test procedure.

## 8. Expected version 1 console experience

Example only; the text is illustrative mock output:

``` text
=== Multi-Agent Learning Project ===
Enter your task: Research AI laptops

[Orchestrator] Workflow started.
[Research Agent] Running...
[Analysis Agent] Running...
[Report Agent] Running...

=== FINAL REPORT ===
Sample report based on the mock research and analysis outputs.

Workflow status: Completed
```

The application must label sample output as mock/demo data. It must not
claim to have performed real product research.

## 9. Later development roadmap

Only begin these phases after version 1 builds, runs, and passes its
basic tests.

### Version 2 --- OpenAI integration

-   Add an `IOpenAIService` abstraction and an implementation using the
    current supported OpenAI API.
-   Store the API key in environment variables or .NET user secrets;
    never hard-code or commit secrets.
-   Add model configuration through settings.
-   Replace one mock agent at a time with an AI-backed implementation.
-   Handle timeouts, rate limits, API errors, cancellation, and
    token/cost awareness.
-   Keep API calls outside the Orchestrator.

### Version 3 --- AI planning / Manager Agent

-   Add a Planner/Manager Agent that turns a user request into a
    structured plan.
-   Validate the plan before executing it.
-   Allow only known agent names and supported task types.
-   Keep the Orchestrator in charge of execution; do not let model
    output directly execute arbitrary code.
-   Add limits for the number of subtasks, retries, and total execution
    time.

### Version 4 --- Structured agent messages and state

-   Introduce a structured message/task contract with task ID, sender,
    recipient, message type, payload, and status.
-   Persist workflow state if needed.
-   Add structured logging and trace/correlation IDs.
-   Add bounded retries and clear failure reasons.

### Version 5 --- Tools and MCP

-   Give agents narrowly scoped tools.
-   Explore MCP when agents need standardized access to external tools
    and context.
-   Validate tool inputs and outputs; apply least-privilege access.
-   Require human approval for consequential external actions.

### Version 6 --- A2A / distributed agents

-   Explore A2A only when separate agent services need to communicate
    across process or service boundaries.
-   Add authentication, authorization, transport, timeouts,
    observability, and failure recovery.
-   Do not introduce distributed architecture just for the first
    learning exercise.

## 10. Engineering guardrails

-   Keep the first version small and runnable.
-   Do not add LangChain, LlamaIndex, Azure AI Foundry, or a large agent
    framework to version 1.
-   Do not add MCP or A2A to version 1.
-   Do not claim an agent is AI-powered until it actually calls a model.
-   Do not mark the workflow complete unless all required steps succeed.
-   Never hard-code API keys, passwords, or other secrets.
-   Use dependency injection where it simplifies testing; avoid
    unnecessary architecture layers.
-   Explain any package or framework choice before adding it.
-   Build after each meaningful change and fix compiler errors before
    continuing.

## 11. Definition of done for version 1

Version 1 is complete when:

-   [ ] The solution builds successfully.
-   [ ] The console accepts a non-empty user task.
-   [ ] The three mock agents run in the required order.
-   [ ] Outputs are passed from one agent to the next.
-   [ ] Failure stops the workflow and is reported accurately.
-   [ ] Success is reported only after validation.
-   [ ] The output clearly identifies itself as mock/demo output.
-   [ ] The README explains how to run the project.

## 12. Instructions for Cursor

Use this document as the project specification.

**Work incrementally:**

1.  Inspect the repository and installed .NET SDK first.
2.  Tell me which target framework you selected and why.
3.  Implement Phase 0 and Phase 1 only.
4.  Show the files created or changed and explain their purpose briefly.
5.  Run `dotnet build` and fix any errors.
6.  Wait for my review before proceeding to the next phase.

Do not implement all roadmap phases at once. Do not invent API keys,
model names, or package versions. If an external API or credential is
needed in a later phase, explain the requirement before using it.
