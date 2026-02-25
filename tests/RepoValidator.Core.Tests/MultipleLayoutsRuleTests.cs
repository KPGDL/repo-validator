using Xunit;

using RepoValidator.Core;

using System.Collections.Generic;

public class MultipleLayoutsRuleTests

{

    [Fact]

    public async Task Given_RepoContent_WithMultipleLayouts_When_EvaluateAsync_Then_ReturnsPassed()

    {

        // Arrange

        var rule = new MultipleLayoutsRule();

        var content = new RepoContent("owner", "repo", new List<string> { "Pages/Shared/_Layout.cshtml", "Pages/Shared/_AdminLayout.cshtml" });

        // Act

        var result = await rule.EvaluateAsync(content);

        // Assert

        Assert.True(result.Passed);

    }

    [Fact]

    public async Task Given_RepoContent_WithOneLayout_When_EvaluateAsync_Then_ReturnsFailed()

    {

        // Arrange

        var rule = new MultipleLayoutsRule();

        var content = new RepoContent("owner", "repo", new List<string> { "Pages/Shared/_Layout.cshtml" });

        // Act

        var result = await rule.EvaluateAsync(content);

        // Assert

        Assert.False(result.Passed);

        Assert.Contains("Only 1", result.Message);

    }

    [Fact]

    public async Task Given_RepoContent_WithNoLayouts_When_EvaluateAsync_Then_ReturnsFailed()

    {

        // Arrange

        var rule = new MultipleLayoutsRule();

        var content = new RepoContent("owner", "repo", new List<string> { "Pages/Index.cshtml" });

        // Act

        var result = await rule.EvaluateAsync(content);

        // Assert

        Assert.False(result.Passed);

        Assert.Contains("Only 0", result.Message);

    }

}