using Godot;

public partial class HUD : CanvasLayer
{
    private ProgressBar _hpBar;
    private Label _roomLabel;

    public override void _Ready()
    {
        _hpBar   = GetNode<ProgressBar>("HPContainer/HPBar");
        _roomLabel = GetNode<Label>("RoomLabel");

        EventBus.Instance.PlayerHPChanged += OnPlayerHPChanged;
        EventBus.Instance.RoomCleared += OnRoomCleared;

        UpdateHP(RunManager.Instance.CurrentHP, RunManager.Instance.MaxHP);
        UpdateRoom();
    }

    public override void _ExitTree()
    {
        if (EventBus.Instance == null) return;
        EventBus.Instance.PlayerHPChanged -= OnPlayerHPChanged;
        EventBus.Instance.RoomCleared -= OnRoomCleared;
    }

    private void OnPlayerHPChanged(int current, int max) => UpdateHP(current, max);
    private void OnRoomCleared() => UpdateRoom();

    private void UpdateHP(int current, int max)
    {
        _hpBar.MaxValue = max;
        _hpBar.Value = current;
    }

    private void UpdateRoom()
    {
        _roomLabel.Text = $"Room {DungeonGenerator.Instance.CurrentRoomIndex + 1}/{DungeonGenerator.TotalRooms}";
    }
}
