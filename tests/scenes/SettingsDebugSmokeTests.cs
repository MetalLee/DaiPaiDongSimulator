using Godot;
using NightHongKong.Core.Logging;
using NightHongKong.DaiPaiDong.App;
using NightHongKong.DaiPaiDong.Debugging;

namespace NightHongKong.DaiPaiDong.Tests.Scenes;

public partial class SettingsDebugSmokeTests : Node
{
    public override async void _Ready()
    {
        try
        {
            VerifyInputMap();

            var services = GetNode<AppServices>("/root/AppServices");
            Require(services.Content.Entries.Count == 2, "Expected the two foundation content entries.");
            Require(services.ContentIssues.Count == 0, "Production content has validation issues.");

            var previousLogLevel = AppLogger.MinimumLevel;
            AppLogger.Configure(AppLogLevel.Warning);
            Require(!AppLogger.IsEnabled(AppLogLevel.Debug), "Debug logging bypassed Warning threshold.");
            Require(!AppLogger.IsEnabled(AppLogLevel.Info), "Info logging bypassed Warning threshold.");
            Require(AppLogger.IsEnabled(AppLogLevel.Error), "Error logging was incorrectly filtered.");
            AppLogger.Configure(previousLogLevel);

            var panel = GetNode<DebugPanel>("/root/DebugPanel");
            panel.SetEnabledForSession(true);
            var sceneBeforeInput = GetTree().CurrentScene;

            Input.ParseInputEvent(new InputEventAction { Action = InputActions.ToggleDebug, Pressed = true });
            await NextFrame();
            Require(panel.IsPanelVisible, "toggle_debug did not open the panel.");

            Input.ParseInputEvent(new InputEventAction { Action = InputActions.Cancel, Pressed = true });
            await NextFrame();
            Require(!panel.IsPanelVisible, "Esc did not close the debug panel.");
            Require(ReferenceEquals(sceneBeforeInput, GetTree().CurrentScene), "Esc navigated away while debug panel was open.");

            GD.Print($"[SETTINGS_DEBUG_SMOKE] F3={(long)Key.F3} actions={InputActions.Required.Length}");
            GD.Print("[SETTINGS_DEBUG_SMOKE] PASS: input map, content, log filter, F3 and Esc stack");
            GetTree().Quit(0);
        }
        catch (Exception exception)
        {
            GD.PushError($"[SETTINGS_DEBUG_SMOKE] FAIL: {exception}");
            GetTree().Quit(1);
        }
    }

    private static void VerifyInputMap()
    {
        foreach (var action in InputActions.Required)
        {
            Require(InputMap.HasAction(action), $"Missing input action '{action}'.");
            Require(InputMap.ActionGetEvents(action).Count > 0, $"Input action '{action}' has no events.");
        }

        var hasF3 = InputMap.ActionGetEvents(InputActions.ToggleDebug)
            .OfType<InputEventKey>()
            .Any(@event => @event.PhysicalKeycode == Key.F3);
        var mappedKeys = string.Join(",", InputMap.ActionGetEvents(InputActions.ToggleDebug)
            .OfType<InputEventKey>()
            .Select(@event => (long)@event.PhysicalKeycode));
        Require(hasF3, $"toggle_debug is not mapped to F3={(long)Key.F3}; mapped={mappedKeys}.");
    }

    private async Task NextFrame() =>
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);

    private static void Require(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }
}
