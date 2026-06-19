using Calastone.TextFilter.Application.Interfaces;
using Calastone.TextFilter.Infrastructure;
using Microsoft.Extensions.Logging;

namespace Calastone.TextFilter.Application.Services
{

    public class TextFilteringWorkflowService : ITextFilteringWorkflowService
    {
        private readonly IFileReaderService _fileReader;
        private readonly ITextFilterService _textFilterService;
        private readonly ILogger<TextFilteringWorkflowService> _logger;

        public TextFilteringWorkflowService(IFileReaderService fileReader, ITextFilterService textFilterService, ILogger<TextFilteringWorkflowService> logger)
        {
            _fileReader = fileReader ?? throw new ArgumentNullException(nameof(fileReader));
            _textFilterService = textFilterService ?? throw new ArgumentNullException(nameof(textFilterService));
            _logger = logger ?? throw new ArgumentNullException(nameof(_logger));
        }
        public async Task RunAsync(string inputFilePath, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Text filter application started.");

            var input = await _fileReader.ReadAsync(inputFilePath, cancellationToken);

            if(string.IsNullOrWhiteSpace(input))
            {
                _logger.LogWarning("Input file is empty or contains only whitespace.");
                _logger.LogInformation("Text filter application completed with no output due to empty input.");
                 throw new NullReferenceException("Input file is empty or contains only whitespace.");
            }

            var words = input.Split(
                [' ', '\r', '\n', '\t'],
                StringSplitOptions.RemoveEmptyEntries)
            .ToList();

            _logger.LogInformation("Tokenized input into {WordCount} words.", words.Count);


            var filteredWords = _textFilterService.Apply(words);

            Console.WriteLine(string.Join(' ', filteredWords));

            _logger.LogInformation("Text filter application completed successfully. Output word count: {WordCount}.", filteredWords.Count);
        }
    }
}
