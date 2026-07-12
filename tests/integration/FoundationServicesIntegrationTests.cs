using NightHongKong.Core.Events;
using NightHongKong.Core.Randomness;
using NightHongKong.Core.Settings;
using NightHongKong.Core.Time;
using Xunit;

namespace NightHongKong.Integration.Tests;

public sealed class FoundationServicesIntegrationTests : IDisposable
{
    private readonly string _temporaryDirectory = Path.Combine(
        Path.GetTempPath(),
        $"night-hong-kong-integration-{Guid.NewGuid():N}");

    [Fact]
    public void ClockEventsAndSettingsPersistenceComposeAcrossServiceBoundaries()
    {
        var events = new EventStream();
        var clock = new GameClock(events);
        var random = new SeededRandomSource(20260712);
        var deliveredMinutes = new List<long>();
        using var subscription = events.Subscribe<GameMinuteElapsed>(message => deliveredMinutes.Add(message.Minute));

        clock.SetSpeed(GameSpeed.TwoX);
        clock.Advance(TimeSpan.FromSeconds(1));

        Assert.Equal([1L, 2L], deliveredMinutes);
        var volumePercent = random.NextInt(25, 101);
        var expected = AppSettings.Default with { MasterVolume = volumePercent / 100f, Fullscreen = true };
        var settingsPath = Path.Combine(_temporaryDirectory, "settings.json");
        new SettingsService(settingsPath).Save(expected);

        var loaded = new SettingsService(settingsPath).Load();

        Assert.False(loaded.UsedDefaults);
        Assert.Equal(expected, loaded.Settings);
    }

    [Fact]
    public void DisposedSubscriptionInterruptsFutureEventDelivery()
    {
        var events = new EventStream();
        var clock = new GameClock(events);
        var deliveredMinutes = new List<long>();
        var subscription = events.Subscribe<GameMinuteElapsed>(message => deliveredMinutes.Add(message.Minute));
        clock.SetSpeed(GameSpeed.OneX);
        clock.Advance(TimeSpan.FromSeconds(1));

        subscription.Dispose();
        clock.Advance(TimeSpan.FromSeconds(1));

        Assert.Equal([1L], deliveredMinutes);
    }

    public void Dispose()
    {
        if (Directory.Exists(_temporaryDirectory))
        {
            Directory.Delete(_temporaryDirectory, recursive: true);
        }
    }
}
