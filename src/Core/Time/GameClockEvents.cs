namespace NightHongKong.Core.Time;

public readonly record struct GameMinuteElapsed(long Minute, TimeSpan GameTime);

public readonly record struct GameSpeedChanged(GameSpeed Previous, GameSpeed Current);
