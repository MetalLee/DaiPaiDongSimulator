using Godot;
using NightHongKong.DaiPaiDong.App;

namespace NightHongKong.DaiPaiDong.Tests.Scenes;

public partial class NavigationSmokeTests : Node
{
    public override void _Ready()
    {
        var coordinator = new NavigationSmokeCoordinator();
        GetTree().Root.CallDeferred(Node.MethodName.AddChild, coordinator);
    }
}

public partial class NavigationSmokeCoordinator : Node
{
    public override async void _Ready()
    {
        try
        {
            await NextFrame();
            RequireOk(SceneNavigator.ChangeTo(GetTree(), SceneNavigator.MainMenuPath), "load main menu");
            await NextFrame();

            var mainMenu = RequireScene("MainMenu");
            RequireFocusedControl(mainMenu, "StartButton");
            mainMenu.GetNode<Button>("%StartButton").EmitSignal(BaseButton.SignalName.Pressed);
            await NextFrame();

            var restaurant = RequireScene("Restaurant");
            restaurant.GetNode<Button>("%ReturnButton").EmitSignal(BaseButton.SignalName.Pressed);
            await NextFrame();

            var returnedMainMenu = RequireScene("MainMenu");
            RequireFocusedControl(returnedMainMenu, "StartButton");
            GD.Print("[NAVIGATION_SMOKE] PASS: MainMenu -> Restaurant -> MainMenu");
            GetTree().Quit(0);
        }
        catch (Exception exception)
        {
            GD.PushError($"[NAVIGATION_SMOKE] FAIL: {exception}");
            GetTree().Quit(1);
        }
    }

    private async Task NextFrame() =>
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);

    private Node RequireScene(string expectedName)
    {
        var current = GetTree().CurrentScene ?? throw new InvalidOperationException("CurrentScene is null");
        if (current.Name != expectedName)
        {
            throw new InvalidOperationException($"Expected scene {expectedName}, got {current.Name}");
        }

        return current;
    }

    private static void RequireOk(Error result, string operation)
    {
        if (result != Error.Ok)
        {
            throw new InvalidOperationException($"Could not {operation}: {result}");
        }
    }

    private static void RequireFocusedControl(Node scene, string expectedName)
    {
        var focused = scene.GetViewport().GuiGetFocusOwner();
        if (focused?.Name != expectedName)
        {
            throw new InvalidOperationException($"Expected focus on {expectedName}, got {focused?.Name ?? "<none>"}");
        }
    }
}
