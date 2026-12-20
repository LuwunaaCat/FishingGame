using NUnit.Framework;
using UnityEngine;

[CreateAssetMenu(menuName = "Fishing/Fish")]
public class Fish : ScriptableObject
{
    public enum Rarity { GARBAGE, COMMON, RARE, EXCLUSIVE, MYTHICAL }
    public enum Habitat { GRASSLANDS_POND, GRASSLANDS_RIVER, DESERT_OASIS, FOREST_POND, FOREST_RIVER, MOUNTAIN_PEAK, CLIFFSIDE, OCEAN, LOVERS_LAKE }
    public string fishName;
    public string catchText;
    [TextArea(3, 8)] public string description;
    public Rarity rarity;
    public Habitat[] habitats;
    public Vector2 sizeRange; // x = min, y = max (inches)
    public Sprite icon;
    public GameObject modelPrefab;
    public string id;

    void OnValidate() => id = name.Substring(0, 3);

    static public string ToString(Habitat habitat)
    {
        return habitat switch
        {
            Habitat.GRASSLANDS_POND => "Grassland Pond",
            Habitat.GRASSLANDS_RIVER => "Grassland River",
            Habitat.DESERT_OASIS => "Desert Oasis",
            Habitat.FOREST_POND => "Forest Pond",
            Habitat.FOREST_RIVER => "Forest River",
            Habitat.MOUNTAIN_PEAK => "Mountain Peak",
            Habitat.CLIFFSIDE => "Cliffside",
            Habitat.OCEAN => "Ocean",
            Habitat.LOVERS_LAKE => "Lover's Lake",
            _ => "Fish.ToString Failed",
        };
    }

}

[System.Serializable]
public class CaughtFish
{
    public string id;
    public float size;
    public float sellMult = 1f;
    public int SellPrice()
    {
        if (id[0] == '9') return 0; // no sell value for trash
        
        // factor in minigame success when those are implemented
        Fish fish = Species();
        float sizeRatio = (size - fish.sizeRange.x) / (fish.sizeRange.y - fish.sizeRange.x);
        sizeRatio = Mathf.Lerp(0.5f, 1.5f, sizeRatio);
        return (int)((int)fish.rarity * sizeRatio * 30f * sellMult);
    }

    public CaughtFish() => id = "000";

    public CaughtFish(Fish species)
    {
        id = species.id;
        size = Random.Range(species.sizeRange.x, species.sizeRange.y);
    }

    public CaughtFish(string id, float size)
    {
        this.id = id;
        this.size = size;
    }

    public CaughtFish(Fish species, float sellMult)
    {
        id = species.id;
        size = Random.Range(species.sizeRange.x, species.sizeRange.y);
        this.sellMult = sellMult;
    }

    public Fish Species() => id == "000" ? null : FishRegistry.Instance.GetFishById(id);

    public bool IsEmpty => id == "000";
}
