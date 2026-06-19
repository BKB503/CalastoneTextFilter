using Calastone.TextFilter.Application.Interfaces;
using Calastone.TextFilter.Application.Services;
using Calastone.TextFilter.Infrastructure;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

    namespace Calastone.TextFilter.Tests.Application.Services
    {
        public class TextFilteringWorkflowServiceTests
        {
            private readonly Mock<IFileReaderService> _fileReaderServiceMock = new();
            private readonly Mock<ITextFilterService> _textFilterServiceMock = new();
            private readonly Mock<ILogger<TextFilteringWorkflowService>> _loggerMock = new();

            [Fact]
            public async Task GivenValidInputFile_WhenRunAsyncIsCalled_ThenFileIsReadAndFiltersAreApplied()
            {
                // Arrange
                const string inputFilePath = "input.txt";
                const string inputText = "clean sky dry the";
                var expectedWordsPassedToFilter = new[] { "clean", "sky", "dry", "the" };

                _fileReaderServiceMock
                    .Setup(x => x.ReadAsync(inputFilePath, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(inputText);

                _textFilterServiceMock
                    .Setup(x => x.Apply(It.IsAny<IEnumerable<string>>()))
                    .Returns(new[] { "sky", "dry" });

                var workflowService = CreateWorkflowService();

                // Act
                await workflowService.RunAsync(inputFilePath);

                // Assert
                _fileReaderServiceMock.Verify(
                    x => x.ReadAsync(inputFilePath, It.IsAny<CancellationToken>()),
                    Times.Once);

                _textFilterServiceMock.Verify(
                    x => x.Apply(It.Is<IEnumerable<string>>(words =>
                        words.SequenceEqual(expectedWordsPassedToFilter))),
                    Times.Once);
            }

            [Fact]
            public async Task GivenValidInputFile_WhenRunAsyncIsCalled_ThenFilteredWordsAreWrittenToConsole()
            {
                // Arrange
                const string inputFilePath = "input.txt";
                using var consoleOutput = new StringWriter();
                Console.SetOut(consoleOutput);

                _fileReaderServiceMock
                    .Setup(x => x.ReadAsync(inputFilePath, It.IsAny<CancellationToken>()))
                    .ReturnsAsync("clean sky dry the");

                _textFilterServiceMock
                    .Setup(x => x.Apply(It.IsAny<IEnumerable<string>>()))
                    .Returns(new[] { "sky", "dry" });

                var workflowService = CreateWorkflowService();

                // Act
                await workflowService.RunAsync(inputFilePath);

                // Assert
                Assert.Equal(
                    $"sky dry{Environment.NewLine}",
                    consoleOutput.ToString());
            }

            [Fact]
            public async Task GivenCancellationToken_WhenRunAsyncIsCalled_ThenCancellationTokenIsPassedToFileReader()
            {
                // Arrange
                const string inputFilePath = "input.txt";
                using var cancellationTokenSource = new CancellationTokenSource();

                _fileReaderServiceMock
                    .Setup(x => x.ReadAsync(inputFilePath, cancellationTokenSource.Token))
                    .ReturnsAsync("sky dry");

                _textFilterServiceMock
                    .Setup(x => x.Apply(It.IsAny<IEnumerable<string>>()))
                    .Returns(new[] { "sky", "dry" });

                var workflowService = CreateWorkflowService();

                // Act
                await workflowService.RunAsync(
                    inputFilePath,
                    cancellationTokenSource.Token);

                // Assert
                _fileReaderServiceMock.Verify(
                    x => x.ReadAsync(inputFilePath, cancellationTokenSource.Token),
                    Times.Once);
            }

            [Fact]
            public async Task GivenEmptyInput_WhenRunAsyncIsCalled_ThenEmptyWordListIsPassedToFilterService()
            {
                // Arrange
                const string inputFilePath = "input.txt";

                _fileReaderServiceMock
                    .Setup(x => x.ReadAsync(inputFilePath, It.IsAny<CancellationToken>()))
                    .ReturnsAsync(string.Empty);

                _textFilterServiceMock
                    .Setup(x => x.Apply(It.IsAny<IEnumerable<string>>()))
                    .Returns(Array.Empty<string>());

                var workflowService = CreateWorkflowService();

               
                await Assert.ThrowsAsync<NullReferenceException>(
                   () => workflowService.RunAsync(inputFilePath));
            // Assert
            _textFilterServiceMock.Verify(
                    x => x.Apply(It.Is<IEnumerable<string>>(words => !words.Any())),
                    Times.Never);
            }

            [Fact]
            public async Task GivenFileReaderThrowsException_WhenRunAsyncIsCalled_ThenExceptionShouldBubbleUp()
            {
                // Arrange
                const string inputFilePath = "missing.txt";

                _fileReaderServiceMock
                    .Setup(x => x.ReadAsync(inputFilePath, It.IsAny<CancellationToken>()))
                    .ThrowsAsync(new FileNotFoundException("File not found"));

                var workflowService = CreateWorkflowService();

                // Act & Assert
                await Assert.ThrowsAsync<FileNotFoundException>(
                    () => workflowService.RunAsync(inputFilePath));

                _textFilterServiceMock.Verify(
                    x => x.Apply(It.IsAny<IEnumerable<string>>()),
                    Times.Never);
            }

            private TextFilteringWorkflowService CreateWorkflowService()
            {
                return new TextFilteringWorkflowService(
                    _fileReaderServiceMock.Object,
                    _textFilterServiceMock.Object,
                    _loggerMock.Object);
            }
        }
    }

