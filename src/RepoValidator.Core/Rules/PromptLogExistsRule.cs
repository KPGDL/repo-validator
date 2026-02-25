namespace RepoValidator.Core;

public class PromptLogExistsRule : IValidationRule

{

    public string Name => "Prompt Log Exists";

    public Task<RuleResult> EvaluateAsync(RepoContent content, CancellationToken ct = default)

    {

        var hasPromptLog = content.FilePaths.Any(p => p.Contains("prompt", StringComparison.OrdinalIgnoreCase));

        if (hasPromptLog)

            return Task.FromResult(new RuleResult(Name, true, "Prompt-related file or directory found."));

        return Task.FromResult(new RuleResult(Name, false, "No prompt-related file or directory found."));

    }

}