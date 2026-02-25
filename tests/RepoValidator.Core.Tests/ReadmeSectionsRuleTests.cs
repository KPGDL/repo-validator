using Xunit;

using RepoValidator.Core;

using System.Collections.Generic;

public class ReadmeSectionsRuleTests

{

    [Fact]

    public async Task Given_ValidRepoContent_WithTools_When_EvaluateAsync_Then_ReturnsPassed()

    {

        // Arrange

        var rule = new ReadmeSectionsRule();

        var content = new RepoContent("owner", "repo", new List<string> { "README.md" }, "This README has overview, prompt, tools, insights sections.");

        // Act

        var result = await rule.EvaluateAsync(content);

        // Assert

        Assert.True(result.Passed);

    }

    [Fact]

    public async Task Given_ValidRepoContent_WithModels_When_EvaluateAsync_Then_ReturnsPassed()

    {

        // Arrange

        var rule = new ReadmeSectionsRule();

        var content = new RepoContent("owner", "repo", new List<string> { "README.md" }, "This README has overview, prompt, models, insights sections.");

        // Act

        var result = await rule.EvaluateAsync(content);

        // Assert

        Assert.True(result.Passed);

    }

    [Fact]

    public async Task Given_RepoContent_WithoutReadme_When_EvaluateAsync_Then_ReturnsFailed()

    {

        // Arrange

        var rule = new ReadmeSectionsRule();

        var content = new RepoContent("owner", "repo", new List<string> { "README.md" }, null);

        // Act

        var result = await rule.EvaluateAsync(content);

        // Assert

        Assert.False(result.Passed);

        Assert.Contains("not found", result.Message);

    }

    [Fact]

    public async Task Given_RepoContent_MissingSections_When_EvaluateAsync_Then_ReturnsFailed()

    {

        // Arrange

        var rule = new ReadmeSectionsRule();

        var content = new RepoContent("owner", "repo", new List<string> { "README.md" }, "This README has overview and prompt.");

        // Act

        var result = await rule.EvaluateAsync(content);

        // Assert

        Assert.False(result.Passed);

        Assert.Contains("missing sections", result.Message);

    }

}