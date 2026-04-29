using Godot;
using System;
using System.Collections.Generic;

public partial class UpgradeScreen : CanvasLayer
{
    private static readonly UpgradeData[] AllUpgrades =
    {
        new("Swift Feet",   "+20% Move Speed",    StatType.Speed,          1.2f, true),
        new("Battle Run",   "+40 Move Speed",      StatType.Speed,          40f),
        new("Rapid Fire",   "+0.5 Shots/sec",      StatType.FireRate,       0.5f),
        new("Gatling",      "+1.5 Shots/sec",      StatType.FireRate,       1.5f),
        new("Eagle Eye",    "+100 Range",          StatType.Range,          100f),
        new("Sniper",       "+200 Range",          StatType.Range,          200f),
        new("Power Shot",   "+5 Damage",           StatType.Damage,         5f),
        new("Critical",     "+15 Damage",          StatType.Damage,         15f),
        new("Iron Will",    "+30 Max HP",          StatType.MaxHP,          30f),
        new("Toughness",    "+20% Max HP",         StatType.MaxHP,          1.2f, true),
        new("Twin Shot",    "+1 Projectile",       StatType.ProjectileCount, 1f),
        new("Multi-Shot",   "+2 Projectiles",      StatType.ProjectileCount, 2f),
    };

    private Button[] _cards = new Button[3];
    private UpgradeData[] _choices = new UpgradeData[3];
    private Action _onSelected;

    public override void _Ready()
    {
        AddToGroup("upgrade_screen");
        Visible = false;
        _cards[0] = GetNode<Button>("Panel/VBox/Cards/Card0");
        _cards[1] = GetNode<Button>("Panel/VBox/Cards/Card1");
        _cards[2] = GetNode<Button>("Panel/VBox/Cards/Card2");
        _cards[0].Pressed += () => SelectUpgrade(0);
        _cards[1].Pressed += () => SelectUpgrade(1);
        _cards[2].Pressed += () => SelectUpgrade(2);
    }

    public void Show(Action onSelected)
    {
        _onSelected = onSelected;
        GenerateChoices();
        for (int i = 0; i < 3; i++)
            _cards[i].Text = $"{_choices[i].Name}\n{_choices[i].Description}";
        Visible = true;
        GetTree().Paused = true;
    }

    private void GenerateChoices()
    {
        var pool = new List<UpgradeData>(AllUpgrades);
        for (int i = 0; i < 3; i++)
        {
            int idx = (int)(GD.Randi() % (uint)pool.Count);
            _choices[i] = pool[idx];
            pool.RemoveAt(idx);
        }
    }

    private void SelectUpgrade(int index)
    {
        RunManager.Instance.ApplyUpgrade(_choices[index]);
        GetTree().Paused = false;
        Visible = false;
        _onSelected?.Invoke();
    }
}
