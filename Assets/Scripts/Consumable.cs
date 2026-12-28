using UnityEngine;

public enum PlayerStat { SPAWN_TIME, SWIM_TIME, GARBAGE_WEIGHT, RARE_WEIGHT, EXCLUSIVE_WEIGHT, MYTHICAL_WEIGHT, SELL_VALUE, CATCH_MONEY,
    LINE_LENGTH }
public enum Modifier { MULTIPLY, ADD, CREATE }

[System.Serializable]
public struct StatModifier
{
    public PlayerStat stat;
    public Modifier modifier;
    public float amount;
}


public abstract class Consumable : ScriptableObject
{
    public string id = "000";
    public string displayName;
    [TextArea(2, 5)] public string description;
    public Sprite icon;
    public int price;
    public Color primaryAccent;
    public Color equippedAccent;
    public bool IsEmpty => id == "000";
    public virtual string TooltipBody => description;
}