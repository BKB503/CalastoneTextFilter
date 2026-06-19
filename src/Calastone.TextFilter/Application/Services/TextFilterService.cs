using Calastone.TextFilter.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace Calastone.TextFilter.Application.Services
{
    public class TextFilterService : ITextFilterService
    {
        private readonly IReadOnlyList<ITextFilter> _filters;
        private readonly ILogger<TextFilterService> _logger;

        public TextFilterService(
            IEnumerable<ITextFilter> filters,
            ILogger<TextFilterService> logger)
        {
            _filters = filters.ToArray();
            _logger = logger;
        }

        public IReadOnlyList<string> Apply(IEnumerable<string> words)
        {
            ArgumentNullException.ThrowIfNull(words);

            var currentWords = words.ToList();

            _logger.LogInformation(
                "Starting text filtering with {WordCount} words and {FilterCount} filters.",
                currentWords.Count,
                _filters.Count);

            foreach (var filter in _filters)
            {
                var beforeCount = currentWords.Count;

                currentWords = currentWords
                    .Where(word => !filter.ShouldRemove(word))
                    .ToList();

                var removedCount = beforeCount - currentWords.Count;

                _logger.LogInformation(
                    "{FilterName} removed {RemovedCount} words. Remaining words: {RemainingCount}.",
                    filter.GetType().Name,
                    removedCount,
                    currentWords.Count);
            }

            _logger.LogInformation(
                "Completed text filtering. Final word count: {WordCount}.",
                currentWords.Count);

            return currentWords;
        }
    }
}
