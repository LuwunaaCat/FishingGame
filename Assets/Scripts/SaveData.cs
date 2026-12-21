using System.Collections.Generic;

[System.Serializable]
public class SaveData
{
    public SaveData() { }
    public SaveData(string guid, string name, int money, List<CaughtFish> inventory, List<RecordEntry> records,
        List<string> unlockedBait, List<BaitEntry> baitInventory, List<string> equippedBaits)
    {
        this.guid = guid;
        this.characterName = name;
        this.money = money;
        this.inventory = inventory;
        this.records = records;
        this.unlockedBait = unlockedBait;
        this.baitInventory = baitInventory;
        this.equippedBaits = equippedBaits;
    }
    public int version = 2; // change for updates/when something changes
    public string guid;     // unique for each player
        // for a new save, use guid = System.Guid.NewGuid().ToString()
    public string characterName;
    public int money;
    public List<CaughtFish> inventory = new();
    public List<RecordEntry> records = new();
    public List<string> unlockedBait = new();
    public List<BaitEntry> baitInventory = new();
    public List<string> equippedBaits = new();
    // equipment
    // stats
    // achievements
}

[System.Serializable]
public class RecordEntry
{
    public RecordEntry(string id, float size)
    {
        fishID = id;
        this.size = size;
    }
    public string fishID;
    public float size;
}

[System.Serializable]
public struct BaitEntry
{
    public BaitEntry(string id, int amount)
    {
        this.id = id;
        this.amount = amount;
    }
    public string id;
    public int amount;
}

[System.Serializable]
public static class SessionData
{
    public static SaveData SelectedCharacter;
}