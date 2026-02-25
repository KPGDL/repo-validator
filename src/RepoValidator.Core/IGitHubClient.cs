namespace RepoValidator.Core;

public interface IGitHubClient
{
    Task<IReadOnlyList<string>> GetFilePathsAsync(string owner, string repo, CancellationToken ct = default);
    Task<string> GetFileContentAsync(string owner, string repo, string path, CancellationToken ct = default);
}