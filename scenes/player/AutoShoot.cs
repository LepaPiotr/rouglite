using Godot;

public partial class AutoShoot : Node
{
    [Export] public float Range = 350f;
    [Export] public float FireRate = 1.5f;

    private float _cooldown;
    private ProjectilePool _pool;
    private Node2D _owner2D;

    public override void _Ready()
    {
        _owner2D = GetParent<Node2D>();
        // Pool is found after the scene is fully ready
    }

    public override void _Process(double delta)
    {
        if (_pool == null)
            _pool = GetTree().GetFirstNodeInGroup("projectile_pool") as ProjectilePool;

        _cooldown -= (float)delta;
        if (_cooldown > 0f) return;

        Node2D target = FindNearest();
        if (target == null) return;

        _cooldown = 1f / FireRate;
        Vector2 dir = _owner2D.GlobalPosition.DirectionTo(target.GlobalPosition);
        Projectile p = _pool?.Get();
        if (p != null)
            p.Activate(_owner2D.GlobalPosition, dir);
    }

    private Node2D FindNearest()
    {
        var enemies = GetTree().GetNodesInGroup("enemies");
        Node2D nearest = null;
        float nearestSq = Range * Range;

        foreach (Node node in enemies)
        {
            if (node is Node2D e)
            {
                float distSq = _owner2D.GlobalPosition.DistanceSquaredTo(e.GlobalPosition);
                if (distSq < nearestSq)
                {
                    nearestSq = distSq;
                    nearest = e;
                }
            }
        }
        return nearest;
    }
}
