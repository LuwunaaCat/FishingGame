using UnityEngine;

[CreateAssetMenu(menuName = "Fishing/Fish")]
public class Fish : ScriptableObject
{
    public enum Rarity { GARBAGE, COMMON, RARE, EXCLUSIVE, MYTHICAL }
    public enum Habitat { GRASSLANDS_POND, GRASSLANDS_RIVER, DESERT_OASIS, FOREST_POND, FOREST_RIVER, MOUNTAIN_PEAK, CLIFFSIDE, OCEAN, LOVERS_LAKE }
    public string fishName;
    public string catchText;
    public Rarity rarity;
    public Habitat[] habitats;
    public Vector2 sizeRange; // x = min, y = max (inches)
    public Sprite icon;
    public GameObject modelPrefab;
    public string id;

    void OnValidate()
    {
        id = name.Substring(0, 3);
    }

    static public string ToString(Habitat habitat)
    {
        switch (habitat)
        {
            case Habitat.GRASSLANDS_POND:
                return "Grassland Pond";
            case Habitat.GRASSLANDS_RIVER:
                return "Grassland River";
            case Habitat.DESERT_OASIS:
                return "Desert Oasis";
            case Habitat.FOREST_POND:
                return "Forest Pond";
            case Habitat.FOREST_RIVER:
                return "Forest River";
            case Habitat.MOUNTAIN_PEAK:
                return "Mountain Peak";
            case Habitat.CLIFFSIDE:
                return "Cliffside";
            case Habitat.OCEAN:
                return "Ocean";
            case Habitat.LOVERS_LAKE:
                return "Lover's Lake";
        }
        return "Fish.ToString Failed";
    }

}

[System.Serializable]
public class CaughtFish
{
    public string id;
    public float size;
    public int SellPrice()
    {
        if (id[0] == '9') return 0; // no sell value for trash
        
        // factor in minigame success when those are implemented
        Fish fish = Species();
        float sizeRatio = (size - fish.sizeRange.x) / (fish.sizeRange.y - fish.sizeRange.x);
        return (int)((int)fish.rarity * sizeRatio * 30f);
    }

    public CaughtFish() { id = "000"; }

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

    public Fish Species()
    {
        return id == "000" ? null : FishRegistry.Instance.GetFishById(id);
    }

    public bool IsEmpty => id == "000";

}
