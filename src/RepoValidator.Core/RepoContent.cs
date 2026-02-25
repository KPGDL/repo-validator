namespace RepoValidator.Core;

public record RepoContent(string Owner, string Repo, IReadOnlyList<string> FilePaths, string? ReadmeContent = null);