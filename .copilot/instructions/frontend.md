# Frontend Instructions — Razor Pages (.NET 8)

## Stack

| Concern | Choice |
|---|---|
| UI framework | ASP.NET Core Razor Pages |
| Styling | Bootstrap 5 (CDN, no build step needed) |
| JavaScript | Vanilla JS only — no frameworks, no bundler |
| Layouts | `_Layout.cshtml` (main), `_AdminLayout.cshtml` (admin/results) |

Keep the frontend simple. No npm, no webpack. Razor Pages + Bootstrap is sufficient.

---

## Page Structure

```
/Pages
  /Shared
    _Layout.cshtml          ← Public-facing layout (navbar, footer)
    _AdminLayout.cshtml     ← Results/detail layout (sidebar navigation)
    _ValidationError.cshtml ← Partial: shows error alert
    _CheckItem.cshtml       ← Partial: single rule result row
  Index.cshtml              ← Landing page + repo URL form
  Result.cshtml             ← Validation results page
  About.cshtml              ← What the tool checks + how to use it
  Error.cshtml              ← Generic error page
```

Minimum: 3 content pages + 2 distinct layouts. The above satisfies the exercise requirement.

---

## Layout Rules

### `_Layout.cshtml` (Main)
- Navbar with links: Home, About.
- Footer with app name and year.
- `@RenderBody()` in a centered container.
- `@RenderSection("Scripts", required: false)` before `</body>`.

### `_AdminLayout.cshtml` (Results/Admin)
- Left sidebar with validation category links (jump-to anchors).
- Top bar showing the validated repo URL.
- Main content area with `@RenderBody()`.
- Visually distinct from main layout (darker sidebar, different header colour).

Pages opt in to a layout at the top of the page model:

```csharp
// Result.cshtml.cs
public class ResultModel : PageModel
{
    // ...
}
```

```cshtml
@* Result.cshtml *@
@{
    Layout = "_AdminLayout";
}
```

---

## KISS Principles for UI

- No custom CSS files for the sample. Use Bootstrap utility classes only.
- One `<form>` on the Index page. POST to `/Result` with `repoUrl` as a query param (redirect-after-post).
- Show a spinner while validation is running (simple CSS class toggle via vanilla JS).
- Validation result rows: green checkmark ✅ for pass, red ❌ for fail — use Bootstrap `text-success` / `text-danger`.

---

## Page Model Conventions

```csharp
// ✅ Keep page models thin — no business logic
public class IndexModel(ILogger<IndexModel> logger) : PageModel
{
    [BindProperty]
    [Required]
    [Url(ErrorMessage = "Please enter a valid URL.")]
    public string RepoUrl { get; set; } = string.Empty;

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        return RedirectToPage("Result", new { repoUrl = RepoUrl });
    }
}
```

```csharp
// ✅ Result page calls service, holds report for the view
public class ResultModel(IRepoValidationService validationService) : PageModel
{
    public ValidationReport? Report { get; private set; }

    public async Task<IActionResult> OnGetAsync(string repoUrl, CancellationToken ct)
    {
        Report = await validationService.ValidateAsync(repoUrl, ct);
        return Page();
    }
}
```

---

## Forms and Validation

- Use `asp-for`, `asp-validation-for` tag helpers — no manual HTML attributes.
- Client-side validation: include `_ValidationScriptsPartial.cshtml` where needed.
- Server-side validation is the source of truth.

```cshtml
<form method="post">
    <div class="mb-3">
        <label asp-for="RepoUrl" class="form-label">GitHub Repository URL</label>
        <input asp-for="RepoUrl" class="form-control" placeholder="https://github.com/owner/repo" />
        <span asp-validation-for="RepoUrl" class="text-danger"></span>
    </div>
    <button type="submit" class="btn btn-primary">Validate</button>
</form>
```

---

## Accessibility & UX Basics

- All form inputs must have a `<label>`.
- Use `aria-live="polite"` on the results section so screen readers announce updates.
- Loading state: disable the submit button and show a spinner text while the POST is in flight.

```html
<button type="submit" class="btn btn-primary" id="submitBtn">
    <span id="spinner" class="spinner-border spinner-border-sm d-none" role="status"></span>
    Validate Repository
</button>
```

```javascript
document.querySelector('form').addEventListener('submit', () => {
    document.getElementById('spinner').classList.remove('d-none');
    document.getElementById('submitBtn').disabled = true;
});
```

---

## Routing

Razor Pages uses convention-based routing. No manual route configuration needed for this project.

| URL | Page |
|---|---|
| `/` | `Pages/Index.cshtml` |
| `/Result?repoUrl=...` | `Pages/Result.cshtml` |
| `/About` | `Pages/About.cshtml` |
| `/Error` | `Pages/Error.cshtml` |

Do **not** add controllers or MVC routes. Razor Pages only.