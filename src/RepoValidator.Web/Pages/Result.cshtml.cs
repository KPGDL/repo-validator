using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RepoValidator.Core;

namespace RepoValidator.Web.Pages;

public class ResultModel(IRepoValidationService validationService) : PageModel
{
    public ValidationReport? Report { get; private set; }

    public async Task<IActionResult> OnGetAsync(string repoUrl, CancellationToken ct)
    {
        Report = await validationService.ValidateAsync(repoUrl, ct);
        return Page();
    }
}