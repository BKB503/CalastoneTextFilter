using Calastone.TextFilter.Infrastructure;
using Microsoft.Extensions.Logging;
using Moq;

namespace Calastone.TextFilter.Tests.Infrastructure
{
    public class FileReaderServiceTests
    {
        private static readonly Mock<ILogger<FileReaderService>> LoggerMock = new();

        private static readonly FileReaderService fileReaderService = new(LoggerMock.Object);

        [Fact]
        public async Task GivenExistingTextFile_WhenReadAsyncIsCalled_ThenFileContentShouldBeReturned()
        {
            var filePath = Path.Combine(AppContext.BaseDirectory,"TestData", "sample-input.txt");

            var content = await fileReaderService.ReadAsync(filePath);

            Assert.Equal("Alice was here test", content);
           
        }

        [Fact]
        public async Task GivenMissingTextFile_WhenReadAsyncIsCalled_ThenFileNotFoundExceptionShouldBeThrown()
        {
            
            await Assert.ThrowsAsync<FileNotFoundException>(() => fileReaderService.ReadAsync("missing-input-file.txt"));
        }
    }
}
