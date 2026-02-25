namespace RepoValidator.Core;

public interface IValidationRule
{
    string Name { get; }
    Task<RuleResult> EvaluateAsync(RepoContent content, CancellationToken ct = default);
}