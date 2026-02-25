namespace RepoValidator.Core;

public class RateLimitException : Exception
{
    public RateLimitException(string message) : base(message) { }
}