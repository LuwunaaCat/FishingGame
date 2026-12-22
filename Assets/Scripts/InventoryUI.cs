using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] GameObject baitPrefab, invPanel;
    [SerializeField] Transform entryContainer;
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
        if (isOpen) ShowInv();
    }

    public void Close()
    {
        isOpen = false;
        PlayerManager.Local.cursorLocked = !isOpen;
        invPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void ShowInv()
    {
        foreach (Transform t in entryContainer) {
            Destroy(t.gameObject);
        }
        var baitInv = PlayerManager.Local.baitInventory;

        foreach(var pair in baitInv)
        {
            GameObject g = Instantiate(baitPrefab, entryContainer);
            g.GetComponent<BaitPrefab>().Initiailize(pair.Key, BaitPrefab.Space.INVENTORY);
        }
    }
}
