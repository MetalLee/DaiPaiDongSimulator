using NightHongKong.Core;
using Xunit;

namespace NightHongKong.Core.Tests;

public sealed class ProjectMetadataTests
{
    [Theory]
    [InlineData(1920, 1080)]
    [InlineData(1280, 720)]
    public void SupportedSixteenByNineResolution_IsAccepted(int width, int height)
    {
        Assert.True(ProjectMetadata.IsSupportedAspect(width, height));
    }

    [Theory]
    [InlineData(1024, 576)]
    [InlineData(1280, 800)]
    [InlineData(0, 0)]
    public void UnsupportedResolution_IsRejected(int width, int height)
    {
        Assert.False(ProjectMetadata.IsSupportedAspect(width, height));
    }
}
