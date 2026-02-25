using System;

namespace RepoValidator.Core;

public static class GitHubHelpers
{
    public static (string owner, string repo) ParseRepoUrl(string url)
    {
        var uri = new Uri(url);
        var segments = uri.AbsolutePath.Trim('/').Split('/');
        if (segments.Length < 2)
            throw new ArgumentException("Invalid GitHub URL format.");
        return (segments[0], segments[1]);
    }
}