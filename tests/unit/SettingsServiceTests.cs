using NightHongKong.Core.Logging;
using NightHongKong.Core.Settings;
using Xunit;

namespace NightHongKong.Core.Tests;

public sealed class SettingsServiceTests
{
    [Fact]
    public void SaveThenLoad_RoundTripsValidatedSettings()
    {
        using var directory = new TemporaryDirectory();
        var service = new SettingsService(directory.File("settings.json"));
        var expected = AppSettings.Default with
        {
            MasterVolume = 0.35f,
            Fullscreen = true,
            MinimumLogLevel = AppLogLevel.Warning,
            DebugPanelEnabled = false
        };

        service.Save(expected);
        var result = new SettingsService(directory.File("settings.json")).Load();

        Assert.False(result.UsedDefaults);
        Assert.Null(result.Warning);
        Assert.Equal(expected, result.Settings);
    }

    [Fact]
    public void Load_WhenFileIsMissing_ReturnsDefaultsWithoutWarning()
    {
        using var directory = new TemporaryDirectory();
        var service = new SettingsService(directory.File("missing.json"));

        var result = service.Load();

        Assert.True(result.UsedDefaults);
        Assert.Null(result.Warning);
        Assert.Equal(AppSettings.Default, result.Settings);
    }

    [Theory]
    [InlineData("{not-json")]
    [InlineData("null")]
    [InlineData("{\"schemaVersion\":999,\"masterVolume\":1.0}")]
    [InlineData("{\"schemaVersion\":1,\"masterVolume\":2.0}")]
    public void Load_WhenFileIsCorruptUnsupportedOrOutOfRange_ReturnsSafeDefaults(string json)
    {
        using var directory = new TemporaryDirectory();
        var path = directory.File("settings.json");
        File.WriteAllText(path, json);
        var service = new SettingsService(path);

        var result = service.Load();

        Assert.True(result.UsedDefaults);
        Assert.NotNull(result.Warning);
        Assert.Equal(AppSettings.Default, result.Settings);
        Assert.Equal(json, File.ReadAllText(path));
    }

    [Fact]
    public void Save_WhenCancelled_PreservesPreviousFileAndRemovesTemporaryFile()
    {
        using var directory = new TemporaryDirectory();
        var path = directory.File("settings.json");
        var service = new SettingsService(path);
        var previous = AppSettings.Default with { MasterVolume = 0.75f };
        service.Save(previous);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        Assert.Throws<OperationCanceledException>(() =>
            service.Save(AppSettings.Default with { MasterVolume = 0.1f }, cancellation.Token));

        Assert.Equal(previous, service.Load().Settings);
        Assert.Empty(Directory.GetFiles(directory.Path, "*.tmp", SearchOption.TopDirectoryOnly));
    }

    [Fact]
    public void Save_WithInvalidSettings_IsRejectedBeforeTouchingDisk()
    {
        using var directory = new TemporaryDirectory();
        var path = directory.File("settings.json");
        var service = new SettingsService(path);

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            service.Save(AppSettings.Default with { MasterVolume = -0.01f }));
        Assert.False(File.Exists(path));
    }

    [Theory]
    [InlineData(AppLogLevel.Debug, AppLogLevel.Info, false)]
    [InlineData(AppLogLevel.Info, AppLogLevel.Info, true)]
    [InlineData(AppLogLevel.Error, AppLogLevel.Warning, true)]
    [InlineData(AppLogLevel.Error, AppLogLevel.Off, false)]
    public void LogLevelPolicy_FiltersByMinimumLevel(
        AppLogLevel messageLevel,
        AppLogLevel minimumLevel,
        bool expected) =>
        Assert.Equal(expected, LogLevelPolicy.IsEnabled(messageLevel, minimumLevel));

    private sealed class TemporaryDirectory : IDisposable
    {
        public TemporaryDirectory()
        {
            Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"daipaidong-{Guid.NewGuid():N}");
            Directory.CreateDirectory(Path);
        }

        public string Path { get; }

        public string File(string name) => System.IO.Path.Combine(Path, name);

        public void Dispose() => Directory.Delete(Path, recursive: true);
    }
}
