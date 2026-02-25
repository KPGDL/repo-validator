namespace RepoValidator.Core;

public enum ValidationStatus { FullPass, PartialPass, Fail }

public record ValidationReport(string RepoUrl, IReadOnlyList<RuleResult> Results, string? ErrorMessage = null)
{
    public ValidationStatus Status => Results.All(r => r.Passed) ? ValidationStatus.FullPass :
                                      Results.Count(r => r.Passed) >= 2 ? ValidationStatus.PartialPass :
                                      ValidationStatus.Fail;
}