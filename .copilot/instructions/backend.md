# Backend Instructions — .NET 8

## Stack

| Concern | Choice |
|---|---|
| Runtime | .NET 8 |
| Web framework | ASP.NET Core (Razor Pages host) |
| HTTP client | `HttpClient` via `IHttpClientFactory` |
| Serialisation | `System.Text.Json` |
| Testing | xUnit + NSubstitute |
| DI container | Built-in `Microsoft.Extensions.DependencyInjection` |

---

## Project Layout

```
/src
  /RepoValidator.Core          # Domain models, interfaces, validation logic
  /RepoValidator.Infrastructure # GitHub API client, HTTP concerns
  /RepoValidator.Web           # Razor Pages, DI wiring, appsettings
/tests
  /RepoValidator.Core.Tests
  /RepoValidator.Infrastructure.Tests
```

Keep it flat. Do not add more projects unless there is a clear reason.

---

## SOLID in Practice

### Single Responsibility
- One class = one job. `GitHubApiClient` fetches data. `RepoValidationService` applies rules. `CheckResult` holds outcome.
- Page models (`IndexModel`, `ResultModel`) only coordinate — no business logic inline.

### Open/Closed
- Define `IValidationRule` interface. Add new rules by adding new classes, not editing existing ones.

```csharp
public interface IValidationRule
{
    string Name { get; }
    Task<RuleResult> EvaluateAsync(RepoContent content, CancellationToken ct = default);
}
```

### Liskov / Interface Segregation
- Keep interfaces small. `IGitHubClient` exposes only what the app needs (file listing, file content fetch).

### Dependency Inversion
- Page models and services depend on interfaces, not concrete classes.
- Register everything in `Program.cs` via `builder.Services`.

---

## Coding Conventions

```csharp
// ✅ Prefer records for data
public record RepoContent(string Owner, string Repo, IReadOnlyList<string> FilePaths);
public record RuleResult(string RuleName, bool Passed, string Message);

// ✅ Use primary constructors (.NET 8)
public class RepoValidationService(IGitHubClient github, IEnumerable<IValidationRule> rules)
    : IRepoValidationService { ... }

// ✅ Always async, always CancellationToken
public async Task<ValidationReport> ValidateAsync(string repoUrl, CancellationToken ct = default)

// ❌ No magic strings — use constants or options classes
public static class GitHubDefaults
{
    public const string BaseUrl = "https://api.github.com";
    public const string UserAgent = "RepoValidator/1.0";
}
```

---

## GitHub API Client

- Use `IHttpClientFactory` — register a named client `"github"` in `Program.cs`.
- Set `User-Agent` header (GitHub API requires it).
- Only call two endpoints:
  - `GET /repos/{owner}/{repo}/git/trees/HEAD?recursive=1` — file tree
  - `GET /repos/{owner}/{repo}/contents/{path}` — file content (base64 decode)
- Handle `404` (repo not found) and `403`/`429` (rate limit) explicitly with typed exceptions.

```csharp
// Program.cs
builder.Services.AddHttpClient("github", client =>
{
    client.BaseAddress = new Uri(GitHubDefaults.BaseUrl);
    client.DefaultRequestHeaders.UserAgent.ParseAdd(GitHubDefaults.UserAgent);
    client.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
});
```

---

## Validation Rules (Core)

Implement one class per rule. Register all as `IValidationRule` in DI.

| Rule class | What it checks |
|---|---|
| `ReadmeSectionsRule` | README.md exists; contains required headings |
| `PromptLogExistsRule` | `.copilot/prompts/prompt-log.md` exists |
| `MinimumPagesRule` | Counts `.cshtml` files under `/Pages`; must be ≥ 3 |
| `MultipleLayoutsRule` | Counts `_Layout*.cshtml` files; must be ≥ 2 |

Required README headings to check (case-insensitive `Contains`):
- `## Overview` or `# Overview`
- `Prompt`  (covers "Prompt history", "Key prompts", etc.)
- `Tools` or `Models`
- `Insights`

---

## Error Handling

- Use `Result<T>` pattern or typed exceptions — no swallowing exceptions silently.
- Surface user-friendly messages to the UI via `ValidationReport.ErrorMessage`.
- Log errors with `ILogger<T>` at `Warning` or `Error` level.

---

## Testing

- Unit-test each `IValidationRule` in isolation using mock `IGitHubClient`.
- One test class per rule. Name tests: `Given_<state>_When_<action>_Then_<outcome>`.

```csharp
public class ReadmeSectionsRuleTests
{
    [Fact]
    public async Task Given_ReadmeWithAllSections_When_Evaluated_Then_Passes() { ... }

    [Fact]
    public async Task Given_MissingReadme_When_Evaluated_Then_Fails() { ... }
}
```

- Do **not** make real HTTP calls in unit tests. Use `NSubstitute` to mock `IGitHubClient`.
- Integration tests are optional for a sample project.