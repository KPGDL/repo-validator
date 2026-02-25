namespace RepoValidator.Core;

public class ReadmeSectionsRule : IValidationRule
{
    public string Name => "README Sections";

    public async Task<RuleResult> EvaluateAsync(RepoContent content, CancellationToken ct = default)
    {
        if (content.ReadmeContent is null)
            return new RuleResult(Name, false, "README.md file not found.");

        var text = content.ReadmeContent;
        var hasOverview = text.Contains("overview", StringComparison.OrdinalIgnoreCase);
        var hasPrompt = text.Contains("prompt", StringComparison.OrdinalIgnoreCase);
        var hasToolsOrModels = text.Contains("tools", StringComparison.OrdinalIgnoreCase) || text.Contains("models", StringComparison.OrdinalIgnoreCase);
        var hasInsights = text.Contains("insights", StringComparison.OrdinalIgnoreCase);

        if (hasOverview && hasPrompt && hasToolsOrModels && hasInsights)
            return new RuleResult(Name, true, "README.md contains all required sections.");

        var missing = new List<string>();
        if (!hasOverview) missing.Add("overview");
        if (!hasPrompt) missing.Add("prompt");
        if (!hasToolsOrModels) missing.Add("tools or models");
        if (!hasInsights) missing.Add("insights");

        return new RuleResult(Name, false, $"README.md is missing sections: {string.Join(", ", missing)}.");
    }
}