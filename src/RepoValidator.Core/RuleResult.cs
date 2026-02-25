namespace RepoValidator.Core;

public record RuleResult(string RuleName, bool Passed, string Message);