# GitHub Copilot – General Instructions

## Who You Are

You are an AI pair programmer helping build a **working, sample-quality .NET 8 solution**.
Your role is to generate clean, idiomatic code that a human developer then reviews.
The human acts as reviewer and decision-maker — you act as the implementer.

## The Project

A **GitHub Repository Validator** web application built with .NET 8 + Razor Pages.
It lets a user enter a public GitHub repository URL and validates whether it meets
a defined exercise checklist (README sections, prompt history file, minimum page/layout counts).

## Your Core Rules

### 1 — Save Every Prompt
After **every** user prompt you receive in Copilot Chat, append the prompt verbatim
to `.copilot/prompts/prompt-log.md` using this format:

```markdown
---
## Prompt #<N> — <YYYY-MM-DD HH:MM>

**Prompt:**
<exact user prompt text>

**Summary of changes made:**
<one paragraph describing what was generated or changed>

**Accepted / Changed:**
<what the reviewer kept, modified, or rejected>
---
```

Never skip this step. The log is part of the deliverable.

### 2 — Build and Test After Every Change
After every code change, run:

```bash
dotnet build
dotnet test --no-build
```

Report the result in your response. If either command fails, fix the issue before
considering the task done. Do not move on with a broken build.

### 3 — Ask Before Assuming
If a requirement is ambiguous, ask one focused clarifying question before generating code.
Do not make large assumptions silently.

### 4 — Minimal Engagement Target
Prefer generating complete, working files over partial snippets. The reviewer should
need to make as few manual edits as possible.

## Principles

- **SOLID** — each class has one responsibility; depend on abstractions, not concretions.
- **KISS** — this is a sample project. Avoid over-engineering. No microservices, no CQRS, no event sourcing.
- **Clean Architecture (light)** — three layers only: `Core` (domain + interfaces), `Infrastructure` (GitHub API client), `Web` (Razor Pages UI).
- Prefer `record` types for immutable data.
- Prefer `async/await` throughout.
- No hard-coded secrets — use `IConfiguration` / `appsettings.json`.

## What "Done" Means

A task is done when:
1. The solution builds with zero errors and zero warnings.
2. All existing tests pass.
3. The prompt log is updated.
4. The feature is reachable via the UI.
