using UnityEngine;
using UnityEngine.InputSystem;
using Mirror;
using System.Collections.Generic;
using System;

public class PlayerManager : NetworkBehaviour
{
    public static PlayerManager Local;
    [SerializeField] GameObject UI;
    [SerializeField] PlayerUI playerUI;
    private List<GameObject> inRange = new();
    public readonly SyncList<CaughtFish> inventory = new();
    public readonly SyncList<BaitSlot> baits = new();
    public readonly SyncDictionary<string, float> records = new();
    public int inventorySize = 9;
    public int baitSize = 3;
    public bool cursorLocked = true;
    [SyncVar] public int money;
    [SerializeField] ShopUI shopUI;
    [SerializeField] InputActionReference Interact;
    bool _loaded;
    [SyncVar] public bool ready;
    bool _dirty = false;    // if an auto save needs to happen
    float _nextSave = 60f;
    SaveData _save;

    public override void OnStartServer()
    {
        base.OnStartServer();
        inventory.Clear();
        for (int i = 0; i < inventorySize; i++)
        {
            inventory.Add(new CaughtFish());
        }
        baits.Clear();
        for (int i = 0; i < baitSize; i++)
        {
            baits.Add(new BaitSlot());
        }
    }

    public override void OnStopServer()
    {
        if (_save != null)
            CharacterRegistry.Release(_save.guid);
    }

    // void Awake()
    public override void OnStartLocalPlayer()
    {
        Local = this;
        UI.SetActive(true);
        if (SessionData.SelectedCharacter != null)
        CmdLoadCharacter(JsonUtility.ToJson(SessionData.SelectedCharacter));
        RefreshHotbar();
        RefreshMoney();
    }

    // void OnDestroy()
    public override void OnStopClient()
    {
        if (Local == this) Local = null;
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
                    shopUI.Toggle();
                    return;
                }
            }
            // else: show-off anim
        }

        if (Time.time >= _nextSave && _dirty && ready)
        {
            Save();
            _nextSave += 60f;
        }
    }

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
        _save = data;
        if (!CharacterRegistry.TryClaim(data.guid))
        {
            Debug.LogError($"Character is already loaded in this world! GUID: {data.guid}");
            connectionToClient.Disconnect();
            return;
        }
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
            inventory[i] = new CaughtFish(species.id, size);
        }

        foreach (RecordEntry r in data.records)
        {
            if (FishRegistry.Instance.GetFishById(r.fishID) != null)
                records[r.fishID] = r.size;
        }
    }

    [Server]
    public bool RecordCatch(CaughtFish fish)
    {
        if (fish.IsEmpty) return false;
        if (records.TryAdd(fish.id, fish.size))
        {
            _dirty = true;
            return true;
        }
        else
        {
            // if the fish caught is greater that the largest recorded size
            if (records[fish.id] < fish.size) {
                records[fish.id] = fish.size;
                return true;
            }
            return false;
        }
    }

    [Server]
    public bool AddToInventory(CaughtFish obj, int index)
    {
        if (index >= inventorySize || index < 0) return false;
        if (inventory[index].IsEmpty)
        {
            inventory[index] = obj;
            RefreshHotbar();
            return true;
        } else return false;
    }

    // Overload if you don't care about the index
    [Server]
    public bool AddToInventory(CaughtFish obj)
    {
        int index = NextOpenInventorySpace();
        if (index >= inventorySize || index == -1) return false;

        inventory[index] = obj;
        RefreshHotbar();
        return true;
    }

    [Server]
    public void RemoveFromInventory(int index)
    {
        if (index < 0 || index >= inventorySize) return;
        inventory[index] = new CaughtFish();
        RefreshHotbar();
    }

    public int NextOpenInventorySpace()
    {
        for (int i = 0; i < inventorySize; i++)
        {
            if (inventory[i].IsEmpty) return i;
        }
        return -1;
    }

    [Command]
    void CmdSell(int index, string expectedID)
    {
        if (!NearShop()) return;
        if (index < 0 || index >= inventorySize) return;

        CaughtFish caught = inventory[index];
        if (caught.id != expectedID) return;
        money += caught.SellPrice();
        inventory[index] = new CaughtFish();
        RefreshHotbar();
        RefreshMoney();
    }

    [Command]
    void CmdSellAll()
    {
        if (!NearShop()) return;
        for(int i = 0; i < inventorySize; i++)
        {
            CaughtFish caught = inventory[i];
            if (caught.IsEmpty) break;
            money += caught.SellPrice();
            inventory[i] = new CaughtFish();
        }
        RefreshHotbar();
        RefreshMoney();
    }

    public void RequestSell(int index) => CmdSell(index, inventory[index].id);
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

    void RefreshHotbar()
    {
        for (int i = 0; i < playerUI.inventory.Length; i++)
        {
            if (this.inventory[i].Species() == null)
                playerUI.inventory[i].sprite = null;
            else playerUI.inventory[i].sprite = this.inventory[i].Species().icon;
        }
        _dirty = true;
    }

    void RefreshMoney()
    {
        playerUI.money.text = $"Money: {this.money}";
        _dirty = true;
    }

    void Save()
    {
        Debug.Log("Saving...");
        List<CaughtFish> newInventory = new();
        foreach(var f in inventory)
        {
            newInventory.Add(f);
        }
        List<RecordEntry> newRecords = new();
        foreach(var pair in records)
        {
            newRecords.Add(new RecordEntry(pair.Key, pair.Value));
        }
        SaveData _new = new(SessionData.SelectedCharacter.guid, SessionData.SelectedCharacter.characterName,
            money, newInventory, newRecords);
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
}