using Microsoft.Extensions.Logging;

namespace Calastone.TextFilter.Infrastructure
{
    public interface IFileReaderService
    {
        Task<string> ReadAsync(string path, CancellationToken cancellationToken = default);
    }

    public class FileReaderService(ILogger<FileReaderService> logger) : IFileReaderService
    {
        public async Task<string> ReadAsync(string path, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                logger.LogError("Input file path is missing.");
                throw new ArgumentException("Input file path is required.", nameof(path));
            }

            logger.LogInformation("Reading input file from path: {InputFilePath}.", path);

            if (!File.Exists(path))
            {
                logger.LogError("Input file was not found at path: {InputFilePath}.", path);
                throw new FileNotFoundException("Input file was not found.", path);
            }

            var content = await File.ReadAllTextAsync(path, cancellationToken);
            logger.LogInformation("Input file read successfully. Character count: {CharacterCount}.", content.Length);

            return content;
        }
    }
}
