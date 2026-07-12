using Godot;
using NightHongKong.Core.Events;
using NightHongKong.Core.Time;
using NightHongKong.DaiPaiDong.App;

namespace NightHongKong.DaiPaiDong.Tests.Scenes;

public partial class CoreServicesSmokeTests : Node
{
    private IDisposable? _minuteSubscription;
    private IDisposable? _speedSubscription;
    private int _minuteDeliveries;
    private readonly List<GameSpeed> _observedSpeeds = new();

    public override async void _Ready()
    {
        AppServices? services = null;
        try
        {
            services = GetNode<AppServices>("/root/AppServices");
            RequireService(services.Events, nameof(services.Events));
            RequireService(services.Clock, nameof(services.Clock));
            RequireService(services.Random, nameof(services.Random));
            RequireService(services.StableIds, nameof(services.StableIds));

            _minuteSubscription = services.Events.Subscribe<GameMinuteElapsed>(OnMinuteElapsed);
            _speedSubscription = services.Events.Subscribe<GameSpeedChanged>(message => _observedSpeeds.Add(message.Current));

            services.Clock.Pause();
            await Wait(0.1);
            Require(_minuteDeliveries == 0, "Paused clock emitted a minute.");

            await VerifySpeedProducesMinute(services.Clock, GameSpeed.OneX, 1.1);
            await VerifySpeedProducesMinute(services.Clock, GameSpeed.TwoX, 0.55);
            await VerifySpeedProducesMinute(services.Clock, GameSpeed.FourX, 0.3);

            var deliveriesBeforeDispose = _minuteDeliveries;
            _minuteSubscription.Dispose();
            _minuteSubscription = null;
            services.Clock.SetSpeed(GameSpeed.FourX);
            await Wait(0.3);
            Require(_minuteDeliveries == deliveriesBeforeDispose, "Disposed subscription received another minute.");

            services.Clock.Pause();
            Require(
                _observedSpeeds.Contains(GameSpeed.OneX) &&
                _observedSpeeds.Contains(GameSpeed.TwoX) &&
                _observedSpeeds.Contains(GameSpeed.FourX) &&
                _observedSpeeds.Contains(GameSpeed.Paused),
                "Not all supported clock speeds were observed.");

            var firstId = services.StableIds.Next();
            var secondId = services.StableIds.Next();
            Require(!firstId.IsEmpty && firstId != secondId, "Stable ID service returned an invalid ID.");
            var randomValue = services.Random.NextInt(0, 10);
            Require(randomValue is >= 0 and < 10, "Random service returned an out-of-range value.");

            GD.Print("[CORE_SERVICES_SMOKE] PASS: pause/1x/2x/4x, disposal, random and stable IDs");
            GetTree().Quit(0);
        }
        catch (Exception exception)
        {
            services?.Clock.Pause();
            GD.PushError($"[CORE_SERVICES_SMOKE] FAIL: {exception}");
            GetTree().Quit(1);
        }
        finally
        {
            _minuteSubscription?.Dispose();
            _speedSubscription?.Dispose();
        }
    }

    private async Task VerifySpeedProducesMinute(IGameClock clock, GameSpeed speed, double seconds)
    {
        var deliveriesBeforeWait = _minuteDeliveries;
        clock.SetSpeed(speed);
        await Wait(seconds);
        Require(_minuteDeliveries > deliveriesBeforeWait, $"{speed} did not emit a logical minute.");
    }

    private async Task Wait(double seconds)
    {
        var timer = GetTree().CreateTimer(seconds, processAlways: true, processInPhysics: false, ignoreTimeScale: true);
        await ToSignal(timer, SceneTreeTimer.SignalName.Timeout);
    }

    private void OnMinuteElapsed(GameMinuteElapsed message)
    {
        _minuteDeliveries++;
        GD.Print($"[CORE_SERVICES_SMOKE] minute={message.Minute} game_time={message.GameTime}");
    }

    private static void RequireService<T>(T service, string name) where T : class =>
        Require(service is not null, $"Service {name} is null.");

    private static void Require(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }
}
