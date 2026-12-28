using System.Collections.Generic;
using UnityEngine;

public class ConsumableRegistry : MonoBehaviour
{
    static public ConsumableRegistry Instance;
    [SerializeField] List<Bait> allBait = new();
    [SerializeField] List<Treat> allTreat = new();
    readonly Dictionary<string, Bait> _BaitByID = new();
    readonly Dictionary<string, Treat> _TreatByID = new();

    void Awake()
    {
        Instance = this;

        foreach (Bait b in allBait)
        {
            if (!_BaitByID.TryAdd(b.id, b))
                Debug.LogWarning($"A consumable with ID {b.id} already exists: {_BaitByID[b.id].displayName}");
        }

        foreach (Treat t in allTreat)
        {
            if (!_TreatByID.TryAdd(t.id, t))
                Debug.LogWarning($"A consumable with ID {t.id} already exists: {_TreatByID[t.id].displayName}");
        }
    }

    public Consumable GetConsumableByID(string id)
    {
        if (id[0] == 'T')
        {
            return _TreatByID.TryGetValue(id, out Treat treat) ? treat : null;
        }
        else if (id[0] == 'B')
        {
            return _BaitByID.TryGetValue(id, out Bait bait) ? bait : null;
        }
        else return null;
    }

    public Bait GetBaitByID(string id)
    {
        return _BaitByID.TryGetValue(id, out Bait bait) ? bait : null;
    }

    public Treat GetTreatByID(string id)
    {
        return _TreatByID.TryGetValue(id, out Treat treat) ? treat : null;        
    }
}