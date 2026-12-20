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
    public string id;
    public string displayName;
    [TextArea(2, 5)] public string description;
    public Sprite icon;
    public int price;
    public StatModifier[] modifiers;
    public BoonEffect[] effects;    // only for special cases

    void OnValidate() => id = name.Substring(0, 3);
}

public abstract class BoonEffect : ScriptableObject
{
    public virtual void OnCast(FishingRodScript rod) { }
    public virtual void OnCatch(FishingRodScript rod, CaughtFish fish) { }
}

public class BaitSlot
{
    public BaitSlot() { }
    public BaitSlot(string id, int count)
    {
        this.id = id;
        this.count = count;
    }
    public string id;
    public int count;
    public Bait Bait() => BaitRegistry.Instance.GetBaitById(id);
}