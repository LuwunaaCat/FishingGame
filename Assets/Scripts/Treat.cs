using Mirror;
using UnityEngine;

[CreateAssetMenu(fileName = "T00_Treat", menuName = "Fishing/Treat")]
public class Treat : Consumable
{
    public override string TooltipBody => description + duration;
    public float duration;
    public StatModifier[] modifiers;
    public TreatEffect[] effects;
    void OnValidate() 
    {
        id = name.Substring(0, 3);
        primaryAccent = Color.chartreuse;
        equippedAccent = Color.forestGreen;
    }
}

// for the PlayerManager
[System.Serializable]
public struct EquippedTreat
{
    // 3 digit number, TreatRegistry.Instance.GetTreatById(id) gets the actual treat
    public string id;
    // timestamp for when the buff ends
    public double timeStamp;
    public bool IsActive => !string.IsNullOrEmpty(id) && timeStamp > NetworkTime.time;
}


public class TreatContext
{
    public PlayerManager player;
    public Vector3 pos;
}

public abstract class TreatEffect : ScriptableObject
{
    public virtual bool CanUse(TreatContext context, out string reason)
    {
        reason = null;
        return false;
    }

    // runs on the server
    public virtual void Apply(TreatContext context) { }
}