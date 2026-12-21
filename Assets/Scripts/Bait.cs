using UnityEngine;

public enum BoonStat { SPAWN_TIME, SWIM_TIME, GARBAGE_WEIGHT, RARE_WEIGHT, EXCLUSIVE_WEIGHT, MYTHICAL_WEIGHT, SELL_VALUE, CATCH_MONEY }
public enum Modifier { MULTIPLY, ADD }

[System.Serializable]
public struct StatModifier
{
    public BoonStat stat;
    public Modifier modifier;
    public float amount;
}

[CreateAssetMenu(fileName = "Bait", menuName = "Fishing/Bait")]
public class Bait : ScriptableObject
{
    public Bait()
    {
        id = "000";
    }
    public string id;
    public string displayName;
    [TextArea(2, 5)] public string description;
    public Sprite icon;
    public int price;
    public StatModifier[] modifiers;
    public BoonEffect[] effects;    // only for special cases

    public bool IsEmpty => id == "000";

    void OnValidate() => id = name.Substring(0, 3);
}

public abstract class BoonEffect : ScriptableObject
{
    public virtual void OnCast(FishingRodScript rod) { }
    public virtual void OnCatch(FishingRodScript rod, CaughtFish fish) { }
}