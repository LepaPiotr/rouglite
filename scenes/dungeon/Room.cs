using Godot;
using System.Collections.Generic;

public partial class Room : Node2D
{
    [Export] public PackedScene[] EnemyScenes;
    [Export] public PackedScene BossScene;

    private Node2D _enemyContainer;
    private Node2D _spawnPoints;
    private Area2D _exit;
    private FadeLayer _fadeLayer;
    private int _aliveCount;

    public override void _Ready()
    {
        _enemyContainer = GetNode<Node2D>("Enemies");
        _spawnPoints = GetNode<Node2D>("SpawnPoints");
        _exit = GetNode<Area2D>("RoomExit");
        _fadeLayer = GetNode<FadeLayer>("FadeLayer");

        _exit.Visible = false;
        _exit.Monitoring = false;

        EventBus.Instance.EnemyDied += OnEnemyDied;

        SpawnEnemies();
        _fadeLayer.FadeIn();
    }

    public override void _ExitTree()
    {
        if (EventBus.Instance != null)
            EventBus.Instance.EnemyDied -= OnEnemyDied;
    }

    private void SpawnEnemies()
    {
        if (DungeonGenerator.Instance.IsBossRoom)
        {
            SpawnBoss();
            return;
        }

        if (EnemyScenes == null || EnemyScenes.Length == 0)
        {
            GD.PrintErr("Room: EnemyScenes not assigned!");
            OpenExit();
            return;
        }

        var (enemyCount, speedMult, healthMult) = DungeonGenerator.Instance.GetCurrentRoomConfig();
        var positions = PickSpawnPositions(enemyCount);
        _aliveCount = positions.Count;

        int roomIdx = DungeonGenerator.Instance.CurrentRoomIndex;
        foreach (var pos in positions)
        {
            var enemy = CreateEnemyForRoom(roomIdx);
            enemy.MoveSpeed *= speedMult;
            enemy.MaxHealth *= healthMult;
            enemy.Position = pos;
            _enemyContainer.AddChild(enemy);
        }

        if (_aliveCount == 0)
            OpenExit();
    }

    private EnemyBase CreateEnemyForRoom(int roomIdx)
    {
        PackedScene scene;
        int types = EnemyScenes.Length;

        if (types == 1 || roomIdx < 3)
            scene = EnemyScenes[0];
        else if (roomIdx < 6 || types < 3)
            scene = EnemyScenes[(int)(GD.Randi() % 2)];
        else
            scene = EnemyScenes[(int)(GD.Randi() % (uint)types)];

        return scene.Instantiate<EnemyBase>();
    }

    private void SpawnBoss()
    {
        if (BossScene == null)
        {
            GD.PrintErr("Room: BossScene not assigned!");
            OpenExit();
            return;
        }

        var boss = BossScene.Instantiate<EnemyBase>();
        boss.Position = new Vector2(480, 180);
        _enemyContainer.AddChild(boss);
        _aliveCount = 1;
    }

    private List<Vector2> PickSpawnPositions(int count)
    {
        var markers = new List<Node2D>();
        foreach (var child in _spawnPoints.GetChildren())
            if (child is Node2D m) markers.Add(m);

        for (int i = markers.Count - 1; i > 0; i--)
        {
            int j = (int)(GD.Randi() % (uint)(i + 1));
            (markers[i], markers[j]) = (markers[j], markers[i]);
        }

        var result = new List<Vector2>();
        int take = Mathf.Min(count, markers.Count);
        for (int i = 0; i < take; i++)
            result.Add(markers[i].GlobalPosition);
        return result;
    }

    private void OnEnemyDied(Node _)
    {
        _aliveCount--;
        if (_aliveCount <= 0)
            OpenExit();
    }

    private void OpenExit()
    {
        _exit.Visible = true;
        _exit.Monitoring = true;
        EventBus.Instance.EmitSignal(EventBus.SignalName.RoomCleared);
    }
}
