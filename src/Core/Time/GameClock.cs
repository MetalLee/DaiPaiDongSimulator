using NightHongKong.Core.Events;

namespace NightHongKong.Core.Time;

public sealed class GameClock : IGameClock
{
    private readonly IEventStream _events;
    private long _elapsedGameTicks;
    private long _publishedMinutes;

    public GameClock(IEventStream events)
    {
        _events = events ?? throw new ArgumentNullException(nameof(events));
    }

    public GameSpeed Speed { get; private set; } = GameSpeed.Paused;

    public TimeSpan ElapsedGameTime => TimeSpan.FromTicks(_elapsedGameTicks);

    public long ElapsedWholeMinutes => _elapsedGameTicks / TimeSpan.TicksPerMinute;

    public void SetSpeed(GameSpeed speed)
    {
        ValidateSpeed(speed);
        if (Speed == speed)
        {
            return;
        }

        var previous = Speed;
        Speed = speed;
        _events.Publish(new GameSpeedChanged(previous, speed));
    }

    public void Pause() => SetSpeed(GameSpeed.Paused);

    public void Advance(TimeSpan realElapsed)
    {
        if (realElapsed < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(realElapsed), "Elapsed time cannot be negative.");
        }

        if (realElapsed == TimeSpan.Zero || Speed == GameSpeed.Paused)
        {
            return;
        }

        var scaledTicks = checked(realElapsed.Ticks * (long)Speed * 60L);
        _elapsedGameTicks = checked(_elapsedGameTicks + scaledTicks);

        List<Exception>? failures = null;
        var elapsedWholeMinutes = ElapsedWholeMinutes;
        while (_publishedMinutes < elapsedWholeMinutes)
        {
            var minute = ++_publishedMinutes;
            try
            {
                _events.Publish(new GameMinuteElapsed(minute, TimeSpan.FromMinutes(minute)));
            }
            catch (AggregateException exception)
            {
                failures ??= new List<Exception>();
                failures.AddRange(exception.InnerExceptions);
            }
        }

        if (failures is not null)
        {
            throw new AggregateException("One or more game clock subscribers failed.", failures);
        }
    }

    private static void ValidateSpeed(GameSpeed speed)
    {
        if (speed is not GameSpeed.Paused and not GameSpeed.OneX and not GameSpeed.TwoX and not GameSpeed.FourX)
        {
            throw new ArgumentOutOfRangeException(nameof(speed), speed, "Only pause, 1x, 2x and 4x are supported.");
        }
    }
}
