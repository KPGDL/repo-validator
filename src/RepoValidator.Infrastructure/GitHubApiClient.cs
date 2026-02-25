using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Http;

namespace RepoValidator.Infrastructure;

public class GitHubApiClient(IHttpClientFactory httpClientFactory) : Core.IGitHubClient
{
    private readonly HttpClient httpClient = httpClientFactory.CreateClient("github");

    public async Task<IReadOnlyList<string>> GetFilePathsAsync(string owner, string repo, CancellationToken ct = default)
    {
        var url = $"/repos/{owner}/{repo}/git/trees/HEAD?recursive=1";
        var response = await httpClient.GetAsync(url, ct);
        if (response.StatusCode == HttpStatusCode.NotFound)
            throw new Core.RepoNotFoundException($"Repository {owner}/{repo} not found.");
        if (response.StatusCode == HttpStatusCode.Forbidden || response.StatusCode == (HttpStatusCode)429)
            throw new Core.RateLimitException("GitHub API rate limit exceeded.");
        response.EnsureSuccessStatusCode();

        var treeResponse = await response.Content.ReadFromJsonAsync<TreeResponse>(ct);
        var filePaths = treeResponse?.Tree
            .Where(t => t.Type == "blob")
            .Select(t => t.Path)
            .ToList() ?? new List<string>();
        return filePaths;
    }

    public async Task<string> GetFileContentAsync(string owner, string repo, string path, CancellationToken ct = default)
    {
        var url = $"/repos/{owner}/{repo}/contents/{path}";
        var response = await httpClient.GetAsync(url, ct);
        if (response.StatusCode == HttpStatusCode.NotFound)
            throw new Core.RepoNotFoundException($"Repository {owner}/{repo} not found or file {path} not found.");
        if (response.StatusCode == HttpStatusCode.Forbidden || response.StatusCode == (HttpStatusCode)429)
            throw new Core.RateLimitException("GitHub API rate limit exceeded.");
        response.EnsureSuccessStatusCode();

        var contentResponse = await response.Content.ReadFromJsonAsync<ContentResponse>(ct);
        if (contentResponse?.Content is null)
            return string.Empty;
        var bytes = Convert.FromBase64String(contentResponse.Content.Replace("\n", ""));
        return System.Text.Encoding.UTF8.GetString(bytes);
    }

    private record TreeResponse(IReadOnlyList<TreeItem> Tree);
    private record TreeItem(string Path, string Type);
    private record ContentResponse(string? Content);
}