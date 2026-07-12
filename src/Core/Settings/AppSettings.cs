using NightHongKong.Core.Logging;

namespace NightHongKong.Core.Settings;

public sealed record AppSettings
{
    public const int CurrentSchemaVersion = 1;

    public static AppSettings Default => new();

    public int SchemaVersion { get; init; } = CurrentSchemaVersion;

    public float MasterVolume { get; init; } = 1.0f;

    public bool Fullscreen { get; init; }

    public AppLogLevel MinimumLogLevel { get; init; } = AppLogLevel.Info;

    public bool DebugPanelEnabled { get; init; } = true;
}

public sealed record SettingsLoadResult(AppSettings Settings, bool UsedDefaults, string? Warning);

public sealed record SettingsChanged(AppSettings Previous, AppSettings Current);
