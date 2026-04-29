using Godot;

public partial class GameManager : Node
{
    public static GameManager Instance { get; private set; }

    public int CurrentRoomIndex { get; private set; } = 0;
    public bool IsRunning { get; private set; } = false;

    public override void _Ready()
    {
        Instance = this;
    }

    public void StartRun()
    {
        IsRunning = true;
        CurrentRoomIndex = 0;
    }

    public void EndRun()
    {
        IsRunning = false;
    }
}
