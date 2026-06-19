using Calastone.TextFilter.Application.Services.Filters;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Calastone.TextFilter.Tests;

public class ContainsLetterTFilterTests
{
    private  readonly Mock<ILogger<ContainsLetterFilter>> _loggerMock = new();

    private readonly ContainsLetterFilter _containsLetterFilter;

    public ContainsLetterTFilterTests()
    {
        _containsLetterFilter = new ContainsLetterFilter('t', _loggerMock.Object);
    }

    [Theory]
    [InlineData("test")]
    [InlineData("Rabbit")]
    [InlineData("thought")]
    public void GivenWordContainingLetterT_WhenShouldRemoveIsCalled_ThenTrueIsReturned(string word)
    {
        var result = _containsLetterFilter.ShouldRemove(word);

        Assert.True(result);
    }

    [Theory]
    [InlineData("Alice")]
    [InlineData("orange")]
    public void GivenWordNotContainingLetterT_WhenShouldRemoveIsCalled_ThenFalseIsReturned(string word)
    {
        var result = _containsLetterFilter.ShouldRemove(word);

        Assert.False(result);
    }
}
