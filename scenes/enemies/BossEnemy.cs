using Godot;

public partial class BossEnemy : EnemyBase
{
    [Export] public float EnragedSpeedMultiplier = 2.2f;

    private bool _enraged;

    public override void TakeDamage(int amount)
    {
        base.TakeDamage(amount);
        if (!_enraged && _health > 0 && (float)_health / MaxHealth <= 0.4f)
        {
            _enraged = true;
            MoveSpeed *= EnragedSpeedMultiplier;
        }
    }
}
