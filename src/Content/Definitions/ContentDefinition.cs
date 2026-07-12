using Godot;

namespace NightHongKong.DaiPaiDong.Content.Definitions;

public abstract partial class ContentDefinition : Resource
{
    [Export]
    public string Id { get; set; } = string.Empty;

    [Export]
    public string DisplayName { get; set; } = string.Empty;
}
