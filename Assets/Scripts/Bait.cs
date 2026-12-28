using UnityEngine;

[CreateAssetMenu(fileName = "B00_Bait", menuName = "Fishing/Bait")]
public class Bait : Consumable
{
    public override string TooltipBody => description + "\n\n" + StatSummary();
    public StatModifier[] modifiers;
    public BoonEffect[] effects;    // only for special cases
    public string StatSummary()
    {
        string str = "";
        foreach (StatModifier mod in modifiers)
        {
            str += $"{mod.stat} {mod.modifier} {mod.amount}\n";
        }
        return str;
    }
    void OnValidate() 
    {
        id = name.Substring(0, 3);
        primaryAccent = Color.aquamarine;
        equippedAccent = Color.steelBlue;
    }
}

public abstract class BoonEffect : ScriptableObject
{
    public virtual void OnCast(FishingRodScript rod) { }
    public virtual void OnCatch(FishingRodScript rod, CaughtFish fish) { }
}
