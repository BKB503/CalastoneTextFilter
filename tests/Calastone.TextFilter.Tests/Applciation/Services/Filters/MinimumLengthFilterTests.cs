using Calastone.TextFilter.Application.Services.Filters;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Calastone.TextFilter.Tests;

public class MinimumLengthFilterTests
{
    private readonly Mock<ILogger<MinimumLengthFilter>> _loggerMock = new();

    private readonly MinimumLengthFilter _minimumLengthFilter;

    public MinimumLengthFilterTests()
    {
        _minimumLengthFilter = new MinimumLengthFilter(3, _loggerMock.Object);
    }
 
    [Theory]
    [InlineData("a")]
    [InlineData("an")]
    public void GivenWordLengthLessThanThree_WhenShouldRemoveIsCalled_ThenTrueIsReturned(string word)
    {
        var result = _minimumLengthFilter.ShouldRemove(word);

        Assert.True(result);
    }

    [Theory]
    [InlineData("the")]
    [InlineData("Alice")]
    public void GivenWordLengthThreeOrMore_WhenShouldRemoveIsCalled_ThenFalseIsReturned(string word)
    {
        var result = _minimumLengthFilter.ShouldRemove(word);

        Assert.False(result);
    }
}
