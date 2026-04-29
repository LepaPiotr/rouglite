using Godot;

public partial class EnemyBase : CharacterBody2D
{
    [Export] public int MaxHealth = 50;
    [Export] public float MoveSpeed = 80f;
    [Export] public int ContactDamage = 10;

    protected int _health;
    private Node2D _player;

    public override void _Ready()
    {
        _health = MaxHealth;
        AddToGroup("enemies");
        _player = GetTree().GetFirstNodeInGroup("player") as Node2D;
    }

    public virtual void TakeDamage(int amount)
    {
        _health -= amount;
        if (_health <= 0)
            Die();
    }

    protected virtual void Die()
    {
        EventBus.Instance?.EmitSignal(EventBus.SignalName.EnemyDied, this);
        QueueFree();
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_player == null)
        {
            _player = GetTree().GetFirstNodeInGroup("player") as Node2D;
            return;
        }

        Vector2 dir = GlobalPosition.DirectionTo(_player.GlobalPosition);
        Velocity = dir * MoveSpeed;
        MoveAndSlide();
    }
}
