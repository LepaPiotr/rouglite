using Godot;

public partial class RoomExit : Area2D
{
    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is not Player) return;
        Monitoring = false;

        var upgradeScreen = GetTree().GetFirstNodeInGroup("upgrade_screen") as UpgradeScreen;
        var fade = GetTree().GetFirstNodeInGroup("fade_layer") as FadeLayer;

        if (upgradeScreen != null)
            upgradeScreen.Show(() => fade?.FadeOut(() => DungeonGenerator.Instance.NextRoom()));
        else
            fade?.FadeOut(() => DungeonGenerator.Instance.NextRoom());
    }
}
