namespace NightHongKong.Core.Logging;

public enum AppLogLevel
{
    Debug = 0,
    Info = 1,
    Warning = 2,
    Error = 3,
    Off = 4
}

public static class LogLevelPolicy
{
    public static bool IsEnabled(AppLogLevel messageLevel, AppLogLevel minimumLevel) =>
        minimumLevel != AppLogLevel.Off && messageLevel >= minimumLevel;
}
