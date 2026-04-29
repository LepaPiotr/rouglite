using Godot;

public partial class Player : CharacterBody2D
{
    [Export] public float Speed = 220f;

    private float _iframeTimer;
    private const float IframeDuration = 0.6f;

    public override void _Ready()
    {
        AddToGroup("player");
        GetNode<Area2D>("Hurtbox").BodyEntered += OnHurtboxBodyEntered;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_iframeTimer > 0f)
            _iframeTimer -= (float)delta;

        Vector2 direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");
        Velocity = direction * Speed;
        MoveAndSlide();
    }

    private void OnHurtboxBodyEntered(Node2D body)
    {
        if (_iframeTimer > 0f || body is not EnemyBase enemy) return;
        _iframeTimer = IframeDuration;
        RunManager.Instance?.TakeDamage(enemy.ContactDamage);
    }
}
