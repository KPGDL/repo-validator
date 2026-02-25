namespace RepoValidator.Infrastructure;

public class GitHubApiException : Exception
{
    public GitHubApiException(string message) : base(message) { }
    public GitHubApiException(string message, Exception inner) : base(message, inner) { }
}