using UnityEngine;
using System;
using System.Collections.Generic;

public class FishRegistry : MonoBehaviour
{
    [SerializeField] List<Fish> allFish;
    readonly Dictionary<(Fish.Habitat, Fish.Rarity), List<Fish>> _lookup = new();
    readonly Dictionary<string, Fish> _byId = new();
    static readonly List<Fish> Empty = new();
    public static FishRegistry Instance;

    void Awake()
    {
        Instance = this;

        foreach (var fish in allFish)
        {
            if (fish.habitats.Length == 0)
            {
                if (fish.rarity != Fish.Rarity.GARBAGE)
                {
                    Debug.LogWarning($"{fish.fishName} has no habitat, defaulting to all", fish);
                }
                foreach (Fish.Habitat habitat in Enum.GetValues(typeof(Fish.Habitat)))
                {
                    // no trash in lovers lake
                    if (habitat == Fish.Habitat.LOVERS_LAKE) continue;
                    Register(habitat, fish);
                }
                continue;
            }
            foreach (var habitat in fish.habitats)
            {
                Register(habitat, fish);
            }

            if (!_byId.TryAdd(fish.id, fish))
                Debug.LogError($"A fish with this ID already exists! {fish.fishName} - {fish.id} and {_byId[fish.id].fishName}");
        }
    }

    private void Register(Fish.Habitat habitat, Fish fish)
    {
        var key = (habitat, fish.rarity);
        if (!_lookup.TryGetValue(key, out var list))
            _lookup[key] = list = new List<Fish>();
        list.Add(fish);  
    }

    public IReadOnlyList<Fish> GetFishByTuple(Fish.Habitat habitat, Fish.Rarity rarity)
    {
        return _lookup.TryGetValue((habitat, rarity), out var list) ? list : Empty;
    }

    public Fish GetFishById(string id)
    {
        return _byId.TryGetValue(id, out Fish value) ? value : null;
    }

    public List<Fish> GetFishByHabitat(Fish.Habitat habitat)
    {
        List<Fish> result = new();
        foreach(Fish.Rarity rarity in Enum.GetValues(typeof(Fish.Rarity)))
        {
            if (!_lookup.TryGetValue((habitat, rarity), out List<Fish> fishes))
                continue;

            foreach (Fish fish in fishes)
                result.Add(fish);
        }
        return result;
    }
}