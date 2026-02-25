namespace RepoValidator.Infrastructure;

public class RepoNotFoundException : GitHubApiException
{
    public RepoNotFoundException(string owner, string repo) 
        : base($"Repository {owner}/{repo} not found.") { }
}