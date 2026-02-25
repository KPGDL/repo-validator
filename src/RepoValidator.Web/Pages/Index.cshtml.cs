using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace RepoValidator.Web.Pages;

public class IndexModel(ILogger<IndexModel> logger) : PageModel
{
    [BindProperty]
    [Required]
    public string RepoUrl { get; set; } = string.Empty;

    public void OnGet()
    {
        logger.LogInformation("OnGet called");
    }

    public IActionResult OnPost()
    {
        logger.LogInformation("OnPost called with RepoUrl: {RepoUrl}", RepoUrl);

        if (!ModelState.IsValid)
        {
            logger.LogInformation("ModelState is invalid");
            foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
            {
                logger.LogInformation("Model error: {Error}", error.ErrorMessage);
            }
            return Page();
        }

        if (!IsValidGitHubUrl(RepoUrl))
        {
            logger.LogInformation("Invalid GitHub URL: {RepoUrl}", RepoUrl);
            ModelState.AddModelError("RepoUrl", "Please enter a valid GitHub repository URL (e.g., https://github.com/owner/repo).");
            return Page();
        }

        logger.LogInformation("Redirecting to Result with RepoUrl: {RepoUrl}", RepoUrl);
        return RedirectToPage("Result", new { repoUrl = RepoUrl });
    }

    private static bool IsValidGitHubUrl(string url)
    {
        if (string.IsNullOrWhiteSpace(url)) return false;
        return Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
               uri.Scheme == Uri.UriSchemeHttps &&
               uri.Host == "github.com" &&
               uri.AbsolutePath.Trim('/').Split('/').Length == 2;
    }
}