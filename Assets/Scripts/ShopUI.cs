using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ShopUI : MonoBehaviour
{
    public enum Shop { DISAMBIG, BUY, SELL }
    Shop space = Shop.DISAMBIG;
    [SerializeField] InputActionReference close;
    [Header("Disambiguation")]
    [SerializeField] GameObject disambig;
    [SerializeField] Button buyButton;
    [SerializeField] Button sellButton;
    [Header("Sell Shop")]
    [SerializeField] GameObject sellShop;
    [SerializeField] TMP_Text sellText;
    [SerializeField] Image img;
    [SerializeField] Button sellConfirm;
    int _index = -1;

    [Header("Buy Shop")]
    [SerializeField] GameObject buyShop;
    [SerializeField] TMP_Text buyText;
    [SerializeField] Button buyConfirm;
    [SerializeField] Transform entryContainer;
    [SerializeField] GameObject baitPrefab;
    string id = "000";

    [Header("Inventory Buttons")]
    [SerializeField] Button[] slotButtons = new Button[9];


    void Start()
    {
        for (int i = 0; i < slotButtons.Length; i++)
        {
            int index = i;
            slotButtons[i].onClick.AddListener(() => OnSlotClicked(index));
        }
        buyButton.onClick.AddListener(() => Open(Shop.BUY));
        sellButton.onClick.AddListener(() => Open(Shop.SELL));
        
        disambig.SetActive(false);
        buyShop.SetActive(false);
        sellShop.SetActive(false);
    }

    void Update()
    {
        if (close.action.triggered)
            Close();
    }

    void OnSlotClicked(int index)
    {
        if (!sellShop.activeSelf) return;
        if (index < 0)
        {
            sellText.text = "Empty Slot!";
            img.sprite = null;
            return;
        }
        if (index >= PlayerManager.Local.fishInventory.Count) return;

        CaughtFish caught = PlayerManager.Local.fishInventory[index];
        if (caught.IsEmpty || caught.Species() == null)
        {
            sellText.text = "Empty Slot!";
            img.sprite = null;
            _index = -1;
            return;
        }
        _index = index;
        UpdateSellText(caught.Species().fishName, caught.SellPrice(), caught.size, 0);
        img.sprite = caught.Species().icon;
    }

    public void ConfirmSell()
    {
        if (_index < 0) return;
        PlayerManager.Local.RequestSell(_index);
        OnSlotClicked(-1);
    }

    void UpdateSellText(string name, int value, float size, int rating)
    {
        sellText.text = $"Selling {name}\nValue: ${value}\nSize: {size:F2} in\nRating: {rating}";
    }

    public void Open(Shop space = Shop.DISAMBIG)
    {
        this.space = space;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        PlayerManager.Local.cursorLocked = false;
        disambig.SetActive(this.space == Shop.DISAMBIG);
        buyShop.SetActive(this.space == Shop.BUY);
        sellShop.SetActive(this.space == Shop.SELL);

        if (space == Shop.BUY)
        {
            foreach (Transform t in entryContainer)
                Destroy(t.gameObject);
            
            foreach(var v in PlayerManager.Local.unlockedBait)
            {
                GameObject g = Instantiate(baitPrefab, entryContainer);
                g.GetComponent<BaitPrefab>().Initiailize(v, BaitPrefab.Space.STORE);
                g.GetComponent<Button>().onClick.AddListener(() => UpdateBuyText(g));
            }
        }
    }

    void UpdateBuyText(GameObject g)
    {
        Bait bait = g.GetComponent<BaitPrefab>().bait;
        id = bait.id;
        buyText.text = $"Buying {bait.displayName}\nCost: {bait.price}\nDescription:\n{bait.description}";
    }

    public void Close()
    {
        _index = -1;
        id = "000";
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        PlayerManager.Local.cursorLocked = true;
        disambig.SetActive(false);
        sellShop.SetActive(false);
        buyShop.SetActive(false);
    }

    public void ConfirmPurchase()
    {
        if (id == "000")
        {
            Debug.Log("Select a bait to buy first!");
            return;
        }
        // 1 for now, i'll add quantity later
        PlayerManager.Local.CmdBuyBait(id, 1);
        Debug.Log($"Bought 1 {id}");
    }
}