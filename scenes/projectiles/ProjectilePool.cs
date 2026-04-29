using Godot;
using System.Collections.Generic;

public partial class ProjectilePool : Node2D
{
    [Export] public PackedScene ProjectileScene;
    [Export] public int PoolSize = 20;

    private readonly Queue<Projectile> _available = new();

    public override void _Ready()
    {
        AddToGroup("projectile_pool");

        for (int i = 0; i < PoolSize; i++)
        {
            var p = ProjectileScene.Instantiate<Projectile>();
            p.Pool = this;
            p.Deactivate();
            AddChild(p);
            _available.Enqueue(p);
        }
    }

    public Projectile Get()
    {
        return _available.Count > 0 ? _available.Dequeue() : null;
    }

    public void Return(Projectile p)
    {
        p.Deactivate();
        _available.Enqueue(p);
    }
}
