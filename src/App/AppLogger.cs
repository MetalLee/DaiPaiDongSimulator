using Godot;
using NightHongKong.Core.Logging;

namespace NightHongKong.DaiPaiDong.App;

public static class AppLogger
{
    public static AppLogLevel MinimumLevel { get; private set; } = AppLogLevel.Info;

    public static void Configure(AppLogLevel minimumLevel)
    {
        if (!Enum.IsDefined(minimumLevel))
        {
            throw new ArgumentOutOfRangeException(nameof(minimumLevel));
        }

        MinimumLevel = minimumLevel;
    }

    public static bool IsEnabled(AppLogLevel level) => LogLevelPolicy.IsEnabled(level, MinimumLevel);

    public static void Debug(string category, string message)
    {
        if (IsEnabled(AppLogLevel.Debug))
        {
            GD.Print($"[DEBUG] [{category}] {message}");
        }
    }

    public static void Info(string category, string message)
    {
        if (IsEnabled(AppLogLevel.Info))
        {
            GD.Print($"[INFO] [{category}] {message}");
        }
    }

    public static void Warning(string category, string message)
    {
        if (IsEnabled(AppLogLevel.Warning))
        {
            GD.PushWarning($"[WARN] [{category}] {message}");
        }
    }

    public static void Error(string category, string message)
    {
        if (IsEnabled(AppLogLevel.Error))
        {
            GD.PushError($"[ERROR] [{category}] {message}");
        }
    }
}
