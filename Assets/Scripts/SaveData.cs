using System.Collections.Generic;

[System.Serializable]
public class SaveData
{
    public SaveData() { }
    public SaveData(string guid, string name, int money, List<CaughtFish> inventory, List<RecordEntry> records,
        List<string> unlockedBait, List<ConsumableEntry> baitInventory, List<string> equippedBaits,
        List<string> unlockedTreats, List<ConsumableEntry> treatInventory, EquippedTreat equippedTreat)
    {
        this.guid = guid;
        this.characterName = name;
        this.money = money;
        this.inventory = inventory;
        this.records = records;
        this.unlockedBait = unlockedBait;
        this.baitInventory = baitInventory;
        this.equippedBaits = equippedBaits;
        this.unlockedTreats = unlockedTreats;
        this.treatInventory = treatInventory;
        this.equippedTreat = equippedTreat;
    }
    public int version = 3; // change for updates/when something changes
    public string guid;     // unique for each player
        // for a new save, use guid = System.Guid.NewGuid().ToString()
    public string characterName;
    public int money;
    public List<CaughtFish> inventory = new();
    public List<RecordEntry> records = new();
    public List<string> unlockedBait = new();
    public List<ConsumableEntry> baitInventory = new();
    public List<string> equippedBaits = new();
    public List<string> unlockedTreats = new();
    public List<ConsumableEntry> treatInventory = new();
    public EquippedTreat equippedTreat;
    // equipment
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
public struct ConsumableEntry
{
    public string id;
    public int amount;
}

[System.Serializable]
public static class SessionData
{
    public static SaveData SelectedCharacter;
}