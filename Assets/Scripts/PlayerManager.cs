using UnityEngine;
using UnityEngine.InputSystem;
using Mirror;
using System.Collections.Generic;
using System;

public class PlayerManager : NetworkBehaviour
{
    public static PlayerManager Local;

#region Unity/Mirror Methods

    public override void OnStartServer()
    {
        base.OnStartServer();
        fishInventory.Clear();
        for (int i = 0; i < inventorySize; i++)
        {
            fishInventory.Add(new CaughtFish());
        }
    }

    public override void OnStopServer()
    {
        if (_save != null)
            CharacterRegistry.Release(_save.guid);
    }

    public override void OnStartLocalPlayer()
    {
        Local = this;
        UI.SetActive(true);
        if (SessionData.SelectedCharacter != null)
        CmdLoadCharacter(JsonUtility.ToJson(SessionData.SelectedCharacter));
        RefreshHotbar();
        RefreshMoney();
    }

    public override void OnStartClient()
    {
        base.OnStartClient();

        fishInventory.OnAdd += _ => _uiDirty = true;
        fishInventory.OnInsert += _ => _uiDirty = true;
        fishInventory.OnSet += (_, _) => _uiDirty = true;
        fishInventory.OnRemove += (_, _) => _uiDirty = true;
        fishInventory.OnClear += () => _uiDirty = true;

        fishRecords.OnAdd += _ => _uiDirty = true;
        fishRecords.OnSet += (_, _) => _uiDirty = true;
        fishRecords.OnRemove += (_, _) => _uiDirty = true;
        fishRecords.OnClear += () => _uiDirty = true;

        baitInventory.OnAdd += _ => _uiDirty = true;
        baitInventory.OnSet += (_, _) => _uiDirty = true;
        baitInventory.OnRemove += (_, _) => _uiDirty = true;
        baitInventory.OnClear += () => _uiDirty = true;

        equippedBaits.OnAdd += _ => _uiDirty = true;
        equippedBaits.OnInsert += _ => _uiDirty = true;
        equippedBaits.OnSet += (_, _) => _uiDirty = true;
        equippedBaits.OnRemove += (_, _) => _uiDirty = true;
        equippedBaits.OnClear += () => _uiDirty = true;

        unlockedBait.OnAdd += _ => _uiDirty = true;
        unlockedBait.OnRemove += _ => _uiDirty = true;
        unlockedBait.OnClear += () => _uiDirty = true;
    }

    public override void OnStopClient()
    {
        if (Local == this) Local = null;
    }

    void Start()
    {
        if (!isLocalPlayer) UI.SetActive(false);
    }

    void Update()
    {
        if (!isLocalPlayer) return;

        if (Interact.action.triggered)
        {
            foreach(GameObject go in inRange)
            {
                if (go != null && go.CompareTag("Shop"))
                {
                    shopUI.Open();
                    return;
                }
            }
            // else: show-off anim
        }

        if (Time.time >= _nextSave && _dirty && ready)
        {
            Save();
            _nextSave = Time.time + 60f;
        }
        
        if (_uiDirty)
        {
            RefreshHotbar();
            RefreshMoney();
            inv.UpdateBaitInv();
            inv.UpdateTreatInv();
            _uiDirty = false;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!inRange.Contains(other.gameObject))
            inRange.Add(other.gameObject);
    }

    void OnTriggerExit(Collider other)
    {
        if (inRange.Contains(other.gameObject))
            inRange.Remove(other.gameObject);
    }

#endregion
#region Saves
    bool _loaded;
    [SyncVar] public bool ready;
    bool _dirty = false;    // if an auto save needs to happen
    float _nextSave = 60f;
    SaveData _save;

    [Command]
    void CmdLoadCharacter(string json)
    {
        if (_loaded) return;
        _loaded = true;
        SaveData data;
        try
        {
            data = JsonUtility.FromJson<SaveData>(json);
        }
        catch (Exception e)
        {
            Debug.LogError($"Couldn't load character! Disconnecting...\n{e.Message}");
            connectionToClient.Disconnect();
            return;
        }
        if (!CharacterRegistry.TryClaim(data.guid))
        {
            Debug.LogError($"Character is already loaded in this world! GUID: {data.guid}");
            connectionToClient.Disconnect();
            return;
        }
        _save = data;
        Apply(data);
        ready = true;
    }

    [Server]
    void Apply(SaveData data)
    {
        money = data.money;

        for (int i = 0; i < inventorySize && i < data.inventory.Count; i++)
        {
            Fish species = data.inventory[i].Species();
            if (species == null) continue;
            float size = Mathf.Clamp(data.inventory[i].size, species.sizeRange.x, species.sizeRange.y);
            fishInventory[i] = new CaughtFish(species.id, size);
        }

        foreach (RecordEntry r in data.records)
        {
            if (FishRegistry.Instance.GetFishById(r.fishID) != null)
                fishRecords[r.fishID] = r.size;
        }

        foreach (string s in data.unlockedBait)
        {
            if (BaitRegistry.Instance.GetBaitById(s) != null)
                unlockedBait.Add(s);
        }

        foreach (var v in data.baitInventory)
        {
            if (BaitRegistry.Instance.GetBaitById(v.id) != null)
                baitInventory[v.id] = Mathf.Min(baitStackSize, v.amount);
        }

        for (int i = 0; i < data.equippedBaits.Count && i < maxBaitEquipped; i++)
        {
            string s = data.equippedBaits[i];
            if (BaitRegistry.Instance.GetBaitById(s) != null && unlockedBait.Contains(s))
                equippedBaits.Add(s);
        }
    }

    public void Save()
    {
        Debug.Log("Saving...");
        List<CaughtFish> newInventory = new();
        foreach(var f in fishInventory)
            newInventory.Add(f);

        List<RecordEntry> newRecords = new();
        foreach(var pair in fishRecords)
            newRecords.Add(new RecordEntry(pair.Key, pair.Value));

        List<string> newBait = new();
        foreach (var s in unlockedBait)
            newBait.Add(s);

        List<BaitEntry> newBaitInv = new();
        foreach (var b in baitInventory)
            newBaitInv.Add(new BaitEntry(b.Key, b.Value));
        
        List<string> newEqBait = new();
        foreach (var b in equippedBaits)
            newEqBait.Add(b);

        SaveData _new = new(SessionData.SelectedCharacter.guid, SessionData.SelectedCharacter.characterName,
            money, newInventory, newRecords, newBait, newBaitInv, newEqBait);
        try
        {
            SaveSystem.Save(_new);
            _dirty = false;
            Debug.Log("Saved!");
        }
        catch (Exception e)
        {
            Debug.LogError($"Save failed! {e.Message}");
        }
    }

#endregion
#region Inventory
    public readonly SyncList<CaughtFish> fishInventory = new();
    public readonly SyncDictionary<string, float> fishRecords = new();
    public int inventorySize = 9;

    [Server]
    public bool RecordCatch(CaughtFish fish)
    {
        if (fish.IsEmpty) return false;
        if (fishRecords.TryAdd(fish.id, fish.size))
        {
            return true;
        }
        else
        {
            // if the fish caught is greater that the largest recorded size
            if (fishRecords[fish.id] < fish.size) {
                fishRecords[fish.id] = fish.size;
                return true;
            }
            return false;
        }
    }

    [Server]
    public bool AddToInventory(CaughtFish obj, int index)
    {
        if (index >= inventorySize || index < 0) return false;
        if (fishInventory[index].IsEmpty)
        {
            fishInventory[index] = obj;
            return true;
        } else return false;
    }

    // Overload if you don't care about the index
    [Server]
    public bool AddToInventory(CaughtFish obj)
    {
        int index = NextOpenInventorySpace();
        if (index >= inventorySize || index == -1) return false;

        fishInventory[index] = obj;
        return true;
    }

    [Server]
    public void RemoveFromInventory(int index)
    {
        if (index < 0 || index >= inventorySize) return;
        fishInventory[index] = new CaughtFish();
    }

    public int NextOpenInventorySpace()
    {
        for (int i = 0; i < inventorySize; i++)
        {
            if (fishInventory[i].IsEmpty) return i;
        }
        return -1;
    }

#endregion
#region Shops (Selling Fish)
    [SyncVar] public int money;
    private List<GameObject> inRange = new();

    [Command]
    void CmdSell(int index, string expectedID)
    {
        if (!NearShop()) return;
        if (index < 0 || index >= inventorySize) return;

        CaughtFish caught = fishInventory[index];
        if (caught.id != expectedID) return;
        money += caught.SellPrice();
        fishInventory[index] = new CaughtFish();
    }

    [Command]
    void CmdSellAll()
    {
        if (!NearShop()) return;
        for(int i = 0; i < inventorySize; i++)
        {
            CaughtFish caught = fishInventory[i];
            if (caught.IsEmpty) continue;
            money += caught.SellPrice();
            fishInventory[i] = new CaughtFish();
        }
    }

    public void RequestSell(int index) => CmdSell(index, fishInventory[index].id);
    public void RequestSellAll() => CmdSellAll();

    bool NearShop()
    {
        foreach(GameObject go in inRange)
        {
            if (go != null && go.CompareTag("Shop"))
                return true;
        }
        return false;
    }

#endregion
#region Bait
    public readonly SyncHashSet<string> unlockedBait = new();   // what bait the shops can sell
    public readonly SyncDictionary<string, int> baitInventory = new();  // how much of each bait does the player have
    public readonly SyncList<string> equippedBaits = new();    // what bait(s) the player currently has equipped
    public int baitStackSize = 99;
    public int maxBaitEquipped = 3;

    [Server]
    public void GrantBait(string id, int amount)
    {
        if (amount < 1 || BaitRegistry.Instance.GetBaitById(id) == null) return;
        unlockedBait.Add(id);
        baitInventory.TryGetValue(id, out int have);
        baitInventory[id] = Mathf.Min(have + amount, baitStackSize);
    }

    [Command]
    public void CmdBuyBait(string id, int amount)
    {
        if (!NearShop()) return;
        Bait bait = BaitRegistry.Instance.GetBaitById(id);
        if (bait == null || !unlockedBait.Contains(id)) return;

        baitInventory.TryGetValue(id, out int have);
        amount = Mathf.Min(amount, baitStackSize - have);
        if (amount < 1) return;
        int cost = amount * bait.price;
        if (money < cost) return;
        money -= cost;
        baitInventory[id] = have + amount;
    }

    [Command]
    public void CmdEquipBait(string id)
    {
        if (!baitInventory.TryGetValue(id, out int have) || have <= 0) return;   // bait doesn't exist in inventory
        if (equippedBaits.Contains(id)) return; // can't equip the same bait twice
        if (!unlockedBait.Contains(id) || equippedBaits.Count >= maxBaitEquipped) return;
        equippedBaits.Add(id);
    }

    [Command]
    public void CmdUnequipBait(string id)
    {
        if (!equippedBaits.Contains(id)) return;   // no such bait is equipped
        equippedBaits.Remove(id);
    }

    [Server]
    public void ConsumeBait(IEnumerable<string> list)
    {
        foreach (string id in list)
        {
            if (!baitInventory.TryGetValue(id, out int have)) continue;
            if (have <= 1)
            {
                equippedBaits.Remove(id);
                baitInventory.Remove(id);
            }
            else
                baitInventory[id] = have - 1;
        }
    }

#endregion
#region UI
    [SerializeField] GameObject UI;
    [SerializeField] PlayerUI playerUI;
    [SerializeField] ShopUI shopUI;
    [SerializeField] InventoryUI inv;
    [SerializeField] InputActionReference Interact;
    public bool cursorLocked = true;
    bool _uiDirty;

    public void RefreshHotbar()
    {
        for (int i = 0; i < Mathf.Min(playerUI.hotbar.Length, fishInventory.Count); i++)
        {
            if (this.fishInventory[i].Species() == null)
                playerUI.hotbar[i].sprite = null;
            else playerUI.hotbar[i].sprite = this.fishInventory[i].Species().icon;
        }
    }

    public void RefreshMoney()
    {
        playerUI.money.text = $"Money: {this.money}";
    }
#endregion
#region Misc
    [SerializeField] GameObject ripplePrefab;

    [ClientRpc]
    public void RpcRipple(Vector3 position) => Instantiate(ripplePrefab, position, Quaternion.identity);
#endregion
}
