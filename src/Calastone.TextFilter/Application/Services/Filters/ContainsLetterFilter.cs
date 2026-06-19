using Calastone.TextFilter.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace Calastone.TextFilter.Application.Services.Filters
{
    public class ContainsLetterFilter(char letter, ILogger<ContainsLetterFilter> logger) : ITextFilter
    {
        public bool ShouldRemove(string word)
        {
            ArgumentNullException.ThrowIfNull(word);

            var shouldRemove = word.Contains(letter, StringComparison.OrdinalIgnoreCase);

            if (shouldRemove)
            {
                logger.LogDebug("{FilterName} removed word '{Word}' because it contains letter '{Letter}'.",
                    nameof(ContainsLetterFilter), word, letter);
            }

            return shouldRemove;
        }
    }
}
