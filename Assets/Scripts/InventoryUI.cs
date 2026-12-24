using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] GameObject baitPrefab, invPanel;
    [SerializeField] Transform baitEntryContainer;
    [SerializeField] Transform treadEntryContainer;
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
            if (equipped.Contains(pair.Key)) continue;

            GameObject g = Instantiate(baitPrefab, baitEntryContainer);
            g.GetComponent<BaitPrefab>().Initiailize(pair.Key, BaitPrefab.Space.INVENTORY);
        }

        foreach(var bait in equipped)
        {
            GameObject g = Instantiate(baitPrefab, baitEntryContainer);
            g.GetComponent<BaitPrefab>().Initiailize(bait, BaitPrefab.Space.EQUIPPED);
        }
    }

    public void UpdateTreatInv()
    {
        // to be implemented
    }
}
