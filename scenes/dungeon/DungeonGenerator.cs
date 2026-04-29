using Godot;

public partial class DungeonGenerator : Node
{
    public static DungeonGenerator Instance { get; private set; }

    public int CurrentRoomIndex { get; private set; } = 0;
    public const int TotalRooms = 10;

    private const string RoomScene = "res://scenes/dungeon/Room.tscn";

    public override void _Ready()
    {
        Instance = this;
    }

    public void NextRoom()
    {
        CurrentRoomIndex++;
        if (CurrentRoomIndex >= TotalRooms)
        {
            GD.Print("Run complete! Restarting...");
            CurrentRoomIndex = 0;
        }
        GetTree().ChangeSceneToFile(RoomScene);
    }

    // Returns (enemyCount, speedMultiplier, healthMultiplier) scaled by room index
    public (int enemyCount, float speedMult, int healthMult) GetCurrentRoomConfig()
    {
        int enemyCount = 2 + CurrentRoomIndex / 2;
        float speedMult = 1f + CurrentRoomIndex * 0.1f;
        int healthMult = 1 + CurrentRoomIndex / 3;
        return (enemyCount, speedMult, healthMult);
    }
}
