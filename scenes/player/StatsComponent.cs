using Godot;

public partial class StatsComponent : Node
{
    public override void _Ready()
    {
        ApplyStats();
    }

    public void ApplyStats()
    {
        var rm = RunManager.Instance;
        if (rm == null) return;

        var player = GetParent<Player>();
        player.Speed = rm.Speed;

        var autoShoot = player.GetNode<AutoShoot>("AutoShoot");
        autoShoot.FireRate = rm.FireRate;
        autoShoot.Range = rm.Range;
        autoShoot.ProjectileCount = rm.ProjectileCount;
    }
}
