using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ShopUI : MonoBehaviour
{
    PlayerManager _player;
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
    [SerializeField] Transform baitContainer, treatContainer, checkout;
    [SerializeField] GameObject consumablePrefab;

    [Header("Inventory Buttons")]
    [SerializeField] Button[] slotButtons = new Button[9];


    void Start()
    {
        _player = GetComponentInParent<PlayerManager>();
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

#region Shop Management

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
            ResetBuy();

            foreach(var v in PlayerManager.Local.unlockedBait)
            {
                GameObject g = Instantiate(consumablePrefab, baitContainer);
                g.GetComponent<ConsumablePrefab>().Initiailize(v, ConsumablePrefab.Space.STORE, ConsumablePrefab.Type.BAIT);
            }
            foreach(var v in PlayerManager.Local.unlockedTreats)
            {
                GameObject g = Instantiate(consumablePrefab, treatContainer);
                g.GetComponent<ConsumablePrefab>().Initiailize(v, ConsumablePrefab.Space.STORE, ConsumablePrefab.Type.TREAT);
            }
        }
    }

    public void Close()
    {
        _index = -1;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        PlayerManager.Local.cursorLocked = true;
        disambig.SetActive(false);
        sellShop.SetActive(false);
        buyShop.SetActive(false);
    }

    void ResetBuy()
    {
        foreach (Transform t in baitContainer)
            Destroy(t.gameObject);
        
        foreach (Transform t in treatContainer)
            Destroy(t.gameObject);

        foreach (Transform t in checkout)
            Destroy(t.gameObject);
    }

#endregion
#region Selling Fish

    void OnSlotClicked(int index)
    {
        if (!sellShop.activeSelf) return;
        if (index < 0)
        {
            sellText.text = "Empty Slot!";
            img.sprite = null;
            return;
        }
        if (index >= _player.fishInventory.Count) return;

        CaughtFish caught = _player.fishInventory[index];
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
        _player.RequestSell(_index);
        OnSlotClicked(-1);
    }

    void UpdateSellText(string name, int value, float size, int rating)
    {
        sellText.text = $"Selling {name}\nValue: ${value}\nSize: {size:F2} in\nRating: {rating}";
    }

#endregion
#region Buying Consumables

    public void AddToCart(string id)
    {
        ConsumablePrefab.Type type;
        if (id[0] == 'T')
        {
            type = ConsumablePrefab.Type.TREAT;
        }
        else if (id[0] == 'B')
        {
            type = ConsumablePrefab.Type.BAIT;
        }
        else
        {
            Debug.LogError($"Unknown consumable type! {id}");
            return;
        }
        GameObject g = Instantiate(consumablePrefab, checkout);
        g.GetComponent<ConsumablePrefab>().Initiailize(id, ConsumablePrefab.Space.CHECKOUT, type);
    }

    public void ConfirmPurchase()
    {
        foreach (Transform t in checkout)
        {
            string id = t.GetComponent<ConsumablePrefab>().item.id;
            if (id[0] == 'T')
            {
                _player.CmdBuyTreat(id, 1);
            }
            else if (id[0] == 'B')
            {
                _player.CmdBuyBait(id, 1);
            }
            else
            {
                Debug.LogError($"Unknown bait type! {id}");
                continue;
            }
            Debug.Log($"Bought 1 {id}");
        }

        foreach (Transform t in checkout)
            Destroy(t.gameObject);
    }
#endregion
}