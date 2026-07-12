namespace NightHongKong.Core.Time;

public interface IGameClock
{
    GameSpeed Speed { get; }

    TimeSpan ElapsedGameTime { get; }

    long ElapsedWholeMinutes { get; }

    void SetSpeed(GameSpeed speed);

    void Pause();
}
