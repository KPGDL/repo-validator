using System.Text.RegularExpressions;

namespace RepoValidator.Core;

public class RepoValidationService(IGitHubClient github, IEnumerable<IValidationRule> rules)
    : IRepoValidationService
{
    public async Task<ValidationReport> ValidateAsync(string repoUrl, CancellationToken ct = default)
    {
        try
        {
            var (owner, repo) = GitHubHelpers.ParseRepoUrl(repoUrl);
            var filePaths = await github.GetFilePathsAsync(owner, repo, ct);
            string? readmeContent = null;
            if (filePaths.Contains("README.md", StringComparer.OrdinalIgnoreCase))
            {
                readmeContent = await github.GetFileContentAsync(owner, repo, "README.md", ct);
            }
            var content = new RepoContent(owner, repo, filePaths, readmeContent);
            var results = new List<RuleResult>();
            foreach (var rule in rules)
            {
                var result = await rule.EvaluateAsync(content, ct);
                results.Add(result);
            }
            return new ValidationReport(repoUrl, results);
        }
        catch (Exception ex)
        {
            return new ValidationReport(repoUrl, Array.Empty<RuleResult>(), ex.Message);
        }
    }
}