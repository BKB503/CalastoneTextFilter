using Calastone.TextFilter.Application.Interfaces;
using Calastone.TextFilter.Application.Services;
using Calastone.TextFilter.Application.Services.Filters;
using Calastone.TextFilter.Configuration;
using Calastone.TextFilter.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

public static class Program
{
    public static async Task Main(string[] args)
    {
        var services = ConfigureServices();

        try
        {
            await using var serviceProvider = services.BuildServiceProvider();

            var settingsReader = serviceProvider.GetRequiredService<IAppSettingsReader>();
            var settings = settingsReader.Read(args);
            var workflow = serviceProvider.GetRequiredService<ITextFilteringWorkflowService>();

            await workflow.RunAsync(settings.InputFilePath);
          
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
          
        }
    }
    public static class TextFilterOptions
    {
        public const int MinimumWordLength = 3;
        public const char LetterToExclude = 't';
    }
    private static ServiceCollection ConfigureServices()
    {
        var services = new ServiceCollection();

        services.AddLogging(builder =>
        {
            builder.ClearProviders();
            builder.AddConsole();
            builder.SetMinimumLevel(LogLevel.Information);
        });

        services.AddSingleton<IAppSettingsReader, AppSettingsReader>();
        services.AddSingleton<IFileReaderService, FileReaderService>();
    
        // Strategy pattern: each filter is an independent strategy registered with DI.
        services.AddSingleton<ITextFilter, MiddleVowelFilter>();
        services.AddSingleton<ITextFilter>(provider => new MinimumLengthFilter(
            TextFilterOptions.MinimumWordLength,
            provider.GetRequiredService<ILogger<MinimumLengthFilter>>()));
        services.AddSingleton<ITextFilter>(provider => new ContainsLetterFilter(
            TextFilterOptions.LetterToExclude,
            provider.GetRequiredService<ILogger<ContainsLetterFilter>>()));

        services.AddSingleton<ITextFilterService, TextFilterService>();
        services.AddSingleton<ITextFilteringWorkflowService, TextFilteringWorkflowService>();

        return services;
    }

}