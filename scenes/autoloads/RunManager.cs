using Godot;

public enum StatType { Speed, FireRate, Range, Damage, MaxHP, ProjectileCount }

public partial class RunManager : Node
{
    public static RunManager Instance { get; private set; }

    public int MaxHP            { get; private set; } = 100;
    public int CurrentHP        { get; private set; } = 100;
    public float Speed          { get; private set; } = 220f;
    public float FireRate       { get; private set; } = 1.5f;
    public float Range          { get; private set; } = 350f;
    public int Damage           { get; private set; } = 10;
    public int ProjectileCount  { get; private set; } = 1;

    public override void _Ready()
    {
        Instance = this;
    }

    public void Reset()
    {
        MaxHP = 100; CurrentHP = 100;
        Speed = 220f; FireRate = 1.5f;
        Range = 350f; Damage = 10;
        ProjectileCount = 1;
    }

    public void TakeDamage(int amount)
    {
        CurrentHP = Mathf.Max(0, CurrentHP - amount);
        EventBus.Instance?.EmitSignal(EventBus.SignalName.PlayerHPChanged, CurrentHP, MaxHP);
        if (CurrentHP <= 0)
            EventBus.Instance?.EmitSignal(EventBus.SignalName.PlayerDied);
    }

    public void ApplyUpgrade(UpgradeData data)
    {
        switch (data.Stat)
        {
            case StatType.Speed:
                Speed = data.IsMultiplier ? Speed * data.Value : Speed + data.Value;
                break;
            case StatType.FireRate:
                FireRate = data.IsMultiplier ? FireRate * data.Value : FireRate + data.Value;
                break;
            case StatType.Range:
                Range = data.IsMultiplier ? Range * data.Value : Range + data.Value;
                break;
            case StatType.Damage:
                Damage = data.IsMultiplier ? (int)(Damage * data.Value) : Damage + (int)data.Value;
                break;
            case StatType.MaxHP:
                int oldMax = MaxHP;
                MaxHP = data.IsMultiplier ? (int)(MaxHP * data.Value) : MaxHP + (int)data.Value;
                int gained = MaxHP - oldMax;
                CurrentHP = Mathf.Min(CurrentHP + Mathf.Max(gained / 2, 1), MaxHP);
                EventBus.Instance?.EmitSignal(EventBus.SignalName.PlayerHPChanged, CurrentHP, MaxHP);
                break;
            case StatType.ProjectileCount:
                ProjectileCount = Mathf.Min(ProjectileCount + (int)data.Value, 5);
                break;
        }
    }
}
