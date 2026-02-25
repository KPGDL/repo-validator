using Xunit;

using RepoValidator.Core;

using System.Collections.Generic;

public class MinimumPagesRuleTests

{

    [Fact]

    public async Task Given_RepoContent_WithEnoughPages_When_EvaluateAsync_Then_ReturnsPassed()

    {

        // Arrange

        var rule = new MinimumPagesRule();

        var content = new RepoContent("owner", "repo", new List<string> { "Pages/Index.cshtml", "Pages/Result.cshtml", "Pages/About.cshtml" });

        // Act

        var result = await rule.EvaluateAsync(content);

        // Assert

        Assert.True(result.Passed);

    }

    [Fact]

    public async Task Given_RepoContent_WithPartialLayouts_When_EvaluateAsync_Then_IgnoresPartials()

    {

        // Arrange

        var rule = new MinimumPagesRule();

        var content = new RepoContent("owner", "repo", new List<string> { "Pages/Index.cshtml", "Pages/_Layout.cshtml", "Pages/About.cshtml" });

        // Act

        var result = await rule.EvaluateAsync(content);

        // Assert

        Assert.False(result.Passed); // Only 2 non-partial pages

    }

    [Fact]

    public async Task Given_RepoContent_WithFewPages_When_EvaluateAsync_Then_ReturnsFailed()

    {

        // Arrange

        var rule = new MinimumPagesRule();

        var content = new RepoContent("owner", "repo", new List<string> { "Pages/Index.cshtml" });

        // Act

        var result = await rule.EvaluateAsync(content);

        // Assert

        Assert.False(result.Passed);

        Assert.Contains("Only 1", result.Message);

    }

}