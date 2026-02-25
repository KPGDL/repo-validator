using System.IO;

namespace RepoValidator.Core;

public class MinimumPagesRule : IValidationRule

{

    private static readonly string[] PageExtensions = [".cshtml", ".jsx", ".tsx", ".vue", ".html", ".js"];

    public string Name => "Minimum Pages";

    public Task<RuleResult> EvaluateAsync(RepoContent content, CancellationToken ct = default)

    {

        var pageCount = content.FilePaths.Count(p => IsPageFile(p));

        if (pageCount >= 3)

            return Task.FromResult(new RuleResult(Name, true, $"Found {pageCount} pages (minimum 3 required)."));

        return Task.FromResult(new RuleResult(Name, false, $"Only {pageCount} pages found (minimum 3 required)."));

    }

    private static bool IsPageFile(string path)

    {

        if (!path.Contains("Pages/") && !path.Contains("src/") && !path.Contains("components/")) return false;

        var fileName = Path.GetFileName(path);

        if (fileName.StartsWith("_")) return false;

        var extension = Path.GetExtension(path);

        return PageExtensions.Contains(extension);

    }

}