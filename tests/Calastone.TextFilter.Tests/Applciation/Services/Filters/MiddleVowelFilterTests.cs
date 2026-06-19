using Calastone.TextFilter.Application.Services.Filters;
using Microsoft.Extensions.Logging;
using Moq;

namespace Calastone.TextFilter.Tests;

public class MiddleVowelFilterTests
{
    private readonly Mock<ILogger<MiddleVowelFilter>> _loggerMock = new();

    private readonly MiddleVowelFilter _middleVowelFilter;

    public MiddleVowelFilterTests()
    {
        _middleVowelFilter = new MiddleVowelFilter(_loggerMock.Object);
    }
  
    [Theory]
    [InlineData("clean")]
    [InlineData("what")]
    [InlineData("currently")]
    public void GivenWordWithVowelInMiddle_WhenShouldRemoveIsCalled_ThenTrueIsReturned(string word)
    {
        var result = _middleVowelFilter.ShouldRemove(word);

        Assert.True(result);
    }

    [Theory]
    [InlineData("the")]
    [InlineData("rather")]
    public void GivenWordWithoutVowelInMiddle_WhenShouldRemoveIsCalled_ThenFalseIsReturned(string word)
    {
        var result = _middleVowelFilter.ShouldRemove(word);

        Assert.False(result);
    }
}