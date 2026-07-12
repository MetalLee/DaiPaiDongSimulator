namespace NightHongKong.Core;

public static class ProjectMetadata
{
    public const string ProductName = "夜香江：大排档";
    public const int DesignWidth = 1920;
    public const int DesignHeight = 1080;
    public const int MinimumWidth = 1280;
    public const int MinimumHeight = 720;
    public const int SaveFormatVersion = 1;

    public static bool IsSupportedAspect(int width, int height) =>
        width >= MinimumWidth && height >= MinimumHeight && width * 9 == height * 16;
}
