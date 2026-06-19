
using Calastone.TextFilter.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace Calastone.TextFilter.Application.Services.Filters;

public class MinimumLengthFilter(int minimumLength, ILogger<MinimumLengthFilter> logger) : ITextFilter
{
    public bool ShouldRemove(string word)
    {
        ArgumentNullException.ThrowIfNull(word);

        var shouldRemove = word.Length < minimumLength;

        if (shouldRemove)
        {
            logger.LogDebug("{FilterName} removed word '{Word}' because length {WordLength} is less than minimum length {MinimumLength}.",
                nameof(MinimumLengthFilter), word, word.Length, minimumLength);
        }

        return shouldRemove;
    }
}
