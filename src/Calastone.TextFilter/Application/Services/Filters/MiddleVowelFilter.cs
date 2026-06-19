using Calastone.TextFilter.Application.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calastone.TextFilter.Application.Services.Filters
{
    public class MiddleVowelFilter(ILogger<MiddleVowelFilter> logger) : ITextFilter
    {
        private static readonly HashSet<char> Vowels = new("aeiou");

        public bool ShouldRemove(string word)
        {
            ArgumentNullException.ThrowIfNull(word);

            if (word.Length == 0)
            {
                logger.LogDebug("{FilterName} kept an empty word because there is no middle character.", nameof(MiddleVowelFilter));
                return false;
            }

            var shouldRemove = HasVowelInMiddle(word);

            if (shouldRemove)
            {
                logger.LogDebug("{FilterName} removed word '{Word}' because its middle character(s) contain a vowel.",
                    nameof(MiddleVowelFilter), word);
            }

            return shouldRemove;
        }

        private static bool HasVowelInMiddle(string word)
        {
            if (word.Length % 2 == 1)
            {
                return IsVowel(word[word.Length / 2]);
            }

            var leftMiddleIndex = (word.Length / 2) - 1;
            var rightMiddleIndex = word.Length / 2;

            return IsVowel(word[leftMiddleIndex]) || IsVowel(word[rightMiddleIndex]);
        }

        private static bool IsVowel(char character)
        {
            return Vowels.Contains(char.ToLowerInvariant(character));
        }
    }
}
