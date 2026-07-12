using System.Text;
using System.Text.Json;
using NightHongKong.Core.Logging;

namespace NightHongKong.Core.Settings;

public sealed class SettingsService
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    public SettingsService(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        FilePath = Path.GetFullPath(filePath);
    }

    public string FilePath { get; }

    public SettingsLoadResult Load()
    {
        if (!File.Exists(FilePath))
        {
            return new SettingsLoadResult(AppSettings.Default, UsedDefaults: true, Warning: null);
        }

        try
        {
            var json = File.ReadAllText(FilePath, Encoding.UTF8);
            var settings = JsonSerializer.Deserialize<AppSettings>(json, SerializerOptions)
                ?? throw new InvalidDataException("Settings file contains no settings object.");
            var validationError = GetValidationError(settings);
            if (validationError is not null)
            {
                return new SettingsLoadResult(AppSettings.Default, UsedDefaults: true, validationError);
            }

            return new SettingsLoadResult(settings, UsedDefaults: false, Warning: null);
        }
        catch (Exception exception) when (
            exception is JsonException or InvalidDataException or IOException or UnauthorizedAccessException)
        {
            return new SettingsLoadResult(
                AppSettings.Default,
                UsedDefaults: true,
                $"Could not load settings: {exception.Message}");
        }
    }

    public void Save(AppSettings settings, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(settings);
        ValidateForSave(settings);
        cancellationToken.ThrowIfCancellationRequested();

        var directory = Path.GetDirectoryName(FilePath)
            ?? throw new InvalidOperationException("Settings path has no parent directory.");
        Directory.CreateDirectory(directory);
        var temporaryPath = Path.Combine(directory, $"{Path.GetFileName(FilePath)}.{Guid.NewGuid():N}.tmp");

        try
        {
            var json = JsonSerializer.Serialize(settings, SerializerOptions);
            File.WriteAllText(temporaryPath, json, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            cancellationToken.ThrowIfCancellationRequested();
            File.Move(temporaryPath, FilePath, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }
        }
    }

    private static void ValidateForSave(AppSettings settings)
    {
        if (settings.SchemaVersion != AppSettings.CurrentSchemaVersion)
        {
            throw new ArgumentException(
                $"Settings schema must be {AppSettings.CurrentSchemaVersion}.",
                nameof(settings));
        }

        if (settings.MasterVolume is < 0.0f or > 1.0f || float.IsNaN(settings.MasterVolume))
        {
            throw new ArgumentOutOfRangeException(nameof(settings), "Master volume must be between 0 and 1.");
        }

        if (!Enum.IsDefined(settings.MinimumLogLevel))
        {
            throw new ArgumentOutOfRangeException(nameof(settings), "Minimum log level is invalid.");
        }
    }

    private static string? GetValidationError(AppSettings settings)
    {
        if (settings.SchemaVersion != AppSettings.CurrentSchemaVersion)
        {
            return $"Unsupported settings schema {settings.SchemaVersion}.";
        }

        if (settings.MasterVolume is < 0.0f or > 1.0f || float.IsNaN(settings.MasterVolume))
        {
            return "Master volume must be between 0 and 1.";
        }

        return Enum.IsDefined(settings.MinimumLogLevel) ? null : "Minimum log level is invalid.";
    }
}
