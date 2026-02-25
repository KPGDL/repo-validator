namespace RepoValidator.Core;

public interface IRepoValidationService
{
    Task<ValidationReport> ValidateAsync(string repoUrl, CancellationToken ct = default);
}