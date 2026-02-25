using Xunit;

using RepoValidator.Core;

using System.Collections.Generic;

public class PromptLogExistsRuleTests

{

    [Fact]

    public async Task Given_RepoContent_WithPromptLog_When_EvaluateAsync_Then_ReturnsPassed()

    {

        // Arrange

        var rule = new PromptLogExistsRule();

        var content = new RepoContent("owner", "repo", new List<string> { ".copilot/prompts/prompt-log.md" });

        // Act

        var result = await rule.EvaluateAsync(content);

        // Assert

        Assert.True(result.Passed);

    }

    [Fact]

    public async Task Given_RepoContent_WithoutPromptLog_When_EvaluateAsync_Then_ReturnsFailed()

    {

        // Arrange

        var rule = new PromptLogExistsRule();

        var content = new RepoContent("owner", "repo", new List<string> { "README.md" });

        // Act

        var result = await rule.EvaluateAsync(content);

        // Assert

        Assert.False(result.Passed);

        Assert.Contains("not found", result.Message);

    }

}