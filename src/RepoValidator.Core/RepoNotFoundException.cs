namespace RepoValidator.Core;

public class RepoNotFoundException : Exception
{
    public RepoNotFoundException(string message) : base(message) { }
}