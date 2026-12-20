using System.Collections.Generic;
using UnityEngine;

public class BaitRegistry : MonoBehaviour
{
    [SerializeField] List<Bait> allBait;
    readonly Dictionary<string, Bait> _byId = new();
    public static BaitRegistry Instance;
    void Awake()
    {
        Instance = this;

        foreach (Bait b in allBait)
        {
            if (!_byId.TryAdd(b.id, b))
                Debug.LogError($"A bait with this id already exists! {b.id}, {b.displayName} - {_byId[b.id].displayName}");
        }
    }

    public Bait GetBaitById(string id) => _byId.TryGetValue(id, out Bait value) ? value : null;
}