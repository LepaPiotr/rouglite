using Godot;

public partial class Projectile : Area2D
{
    [Export] public float Speed = 450f;
    [Export] public int Damage = 10;
    [Export] public float Lifetime = 3f;

    public ProjectilePool Pool { get; set; }

    private Vector2 _direction;
    private float _elapsed;
    private bool _active;

    public void Activate(Vector2 worldPos, Vector2 direction)
    {
        GlobalPosition = worldPos;
        _direction = direction;
        _elapsed = 0f;
        _active = true;
        Visible = true;
        SetProcess(true);
        Rotation = direction.Angle();
    }

    public void Deactivate()
    {
        _active = false;
        Visible = false;
        SetProcess(false);
    }

    public override void _Process(double delta)
    {
        _elapsed += (float)delta;
        if (_elapsed >= Lifetime)
        {
            Pool?.Return(this);
            return;
        }
        GlobalPosition += _direction * Speed * (float)delta;
    }

    private void OnBodyEntered(Node body)
    {
        if (!_active) return;
        if (body is EnemyBase enemy)
        {
            enemy.TakeDamage(Damage);
            Pool?.Return(this);
        }
    }
}
