using System.Text.Json;

namespace Calastone.TextFilter.Configuration;

public interface IAppSettingsReader
{
    AppSettings Read(string[] args);
}

public class AppSettingsReader : IAppSettingsReader
{
    private const string AppSettingsFileName = "appsettings.json";

    public AppSettings Read(string[] args)
    {
        var settings = ReadFromAppSettingsFile();

        // Command line path is optional and only overrides appsettings when supplied.
        if (args.Length > 0 && !string.IsNullOrWhiteSpace(args[0]))
        {
            return new AppSettings { InputFilePath = args[0] };
        }

        return settings;
    }

    private static AppSettings ReadFromAppSettingsFile()
    {
        var appSettingsPath = ResolveAppSettingsPath();

        if (appSettingsPath is null)
        {
            return new AppSettings();
        }

        var json = File.ReadAllText(appSettingsPath);
        return JsonSerializer.Deserialize<AppSettings>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? new AppSettings();
    }

    private static string? ResolveAppSettingsPath()
    {
        var currentDirectoryPath = Path.Combine(Directory.GetCurrentDirectory(), AppSettingsFileName);
        if (File.Exists(currentDirectoryPath))
        {
            return currentDirectoryPath;
        }

        var outputDirectoryPath = Path.Combine(AppContext.BaseDirectory, AppSettingsFileName);
        return File.Exists(outputDirectoryPath) ? outputDirectoryPath : null;
    }
}
