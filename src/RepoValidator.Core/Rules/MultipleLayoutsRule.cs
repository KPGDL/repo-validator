namespace RepoValidator.Core;

public class MultipleLayoutsRule : IValidationRule

{

    private static readonly string[] LayoutExtensions = [".cshtml", ".jsx", ".tsx", ".vue", ".js"];

    public string Name => "Multiple Layouts";

    public Task<RuleResult> EvaluateAsync(RepoContent content, CancellationToken ct = default)

    {

        var layoutCount = content.FilePaths.Count(p => IsLayoutFile(p));

        if (layoutCount >= 2)

            return Task.FromResult(new RuleResult(Name, true, $"Found {layoutCount} layout files (minimum 2 required)."));

        return Task.FromResult(new RuleResult(Name, false, $"Only {layoutCount} layout files found (minimum 2 required)."));

    }

    private static bool IsLayoutFile(string path)

    {

        var fileName = System.IO.Path.GetFileName(path);

        var directory = System.IO.Path.GetDirectoryName(path)?.Replace("\\", "/");

        var extension = System.IO.Path.GetExtension(path);

        bool inPagesDir = directory?.Contains("pages", StringComparison.OrdinalIgnoreCase) == true;

        return LayoutExtensions.Contains(extension) && inPagesDir;

    }

}