using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] GameObject baitPrefab, invPanel, treatPrefab;
    [SerializeField] Transform baitEntryContainer;
    [SerializeField] Transform treatEntryContainer;
    bool isOpen = false;
    void Start()
    {
        invPanel.SetActive(false);
    }

    public void Toggle()
    {
        if (PlayerManager.Local == null) return;

        isOpen = !isOpen;
        PlayerManager.Local.cursorLocked = !isOpen;
        invPanel.SetActive(isOpen);
        Cursor.lockState = isOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isOpen;
        if (isOpen)
        {
            UpdateBaitInv();
            UpdateTreatInv();
        }
    }

    public void Close()
    {
        isOpen = false;
        PlayerManager.Local.cursorLocked = !isOpen;
        invPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void UpdateBaitInv()
    {
        foreach (Transform t in baitEntryContainer)
            Destroy(t.gameObject);

        var baitInv = PlayerManager.Local.baitInventory;
        var equipped = PlayerManager.Local.equippedBaits;

        foreach(var pair in baitInv)
        {
            BaitPrefab.Space space = equipped.Contains(pair.Key) ? BaitPrefab.Space.EQUIPPED : BaitPrefab.Space.INVENTORY;
            GameObject g = Instantiate(baitPrefab, baitEntryContainer);
            g.GetComponent<BaitPrefab>().Initiailize(pair.Key, space);
        }
    }

    public void UpdateTreatInv()
    {
        foreach (Transform t in treatEntryContainer)
            Destroy(t.gameObject);
        
        var treatInv = PlayerManager.Local.treatInventory;
        var equipped = PlayerManager.Local.equippedTreat;

        if (!string.IsNullOrEmpty(equipped.id.Trim()))
        {
            GameObject g = Instantiate(treatPrefab, treatEntryContainer);
            g.GetComponent<TreatPrefab>().Initiailize(equipped.id, TreatPrefab.Space.EQUIPPED);            
        }
        
        foreach (var pair in treatInv)
        {
            if (pair.Key == equipped.id) continue;
            GameObject g1 = Instantiate(treatPrefab, treatEntryContainer);
            g1.GetComponent<TreatPrefab>().Initiailize(pair.Key, TreatPrefab.Space.INVENTORY);
        }
    }
}
