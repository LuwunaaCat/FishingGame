using System.Collections.Generic;

[System.Serializable]
public class SaveData
{
    public SaveData() { }
    public SaveData(string guid, string name, int money, List<CaughtFish> inventory, List<RecordEntry> records)
    {
        this.guid = guid;
        this.characterName = name;
        this.money = money;
        this.inventory = inventory;
        this.records = records;
    }
    public int version = 1; // change for updates/when something changes
    public string guid;     // unique for each player
        // for a new save, use guid = System.Guid.NewGuid().ToString()
    public string characterName;
    public int money;
    public List<CaughtFish> inventory = new();
    public List<RecordEntry> records = new();
    // equipment
    // stats
    // unlockedBoons
    // equipedBoons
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
public static class SessionData
{
    public static SaveData SelectedCharacter;
}