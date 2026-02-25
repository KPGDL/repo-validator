namespace RepoValidator.Infrastructure;

public class RateLimitException : GitHubApiException
{
    public RateLimitException(string message) : base(message) { }
}