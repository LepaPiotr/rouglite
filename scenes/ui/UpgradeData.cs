public class UpgradeData
{
    public string Name        { get; }
    public string Description { get; }
    public StatType Stat      { get; }
    public float Value        { get; }
    public bool IsMultiplier  { get; }

    public UpgradeData(string name, string description, StatType stat, float value, bool isMultiplier = false)
    {
        Name = name;
        Description = description;
        Stat = stat;
        Value = value;
        IsMultiplier = isMultiplier;
    }
}
