using Godot;

public partial class EventBus : Node
{
    public static EventBus Instance { get; private set; }

    [Signal] public delegate void EnemyDiedEventHandler(Node enemy);
    [Signal] public delegate void PlayerDiedEventHandler();
    [Signal] public delegate void PlayerHPChangedEventHandler(int currentHP, int maxHP);
    [Signal] public delegate void RoomClearedEventHandler();

    public override void _Ready()
    {
        Instance = this;
    }
}
