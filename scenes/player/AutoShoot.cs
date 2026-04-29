using Godot;

public partial class AutoShoot : Node
{
    [Export] public float Range = 350f;
    [Export] public float FireRate = 1.5f;
    [Export] public int ProjectileCount = 1;
    [Export] public float SpreadAngleDeg = 20f;

    private float _cooldown;
    private ProjectilePool _pool;
    private Node2D _owner2D;

    public override void _Ready()
    {
        _owner2D = GetParent<Node2D>();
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

        if (ProjectileCount <= 1)
        {
            Fire(dir);
        }
        else
        {
            float totalSpread = SpreadAngleDeg * (ProjectileCount - 1);
            float startAngle = Mathf.DegToRad(-totalSpread / 2f);
            for (int i = 0; i < ProjectileCount; i++)
                Fire(dir.Rotated(startAngle + Mathf.DegToRad(i * SpreadAngleDeg)));
        }
    }

    private void Fire(Vector2 dir)
    {
        Projectile p = _pool?.Get();
        if (p == null) return;
        p.Damage = RunManager.Instance?.Damage ?? p.Damage;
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
