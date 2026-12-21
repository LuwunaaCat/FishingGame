using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ShopUI : MonoBehaviour
{
    [SerializeField] GameObject shop;
    [SerializeField] TMP_Text text;
    [SerializeField] Image img;
    [SerializeField] Button confirm;
    [SerializeField] InputActionReference close;
    [Header("Inventory Buttons")]
    [SerializeField] Button[] slotButtons = new Button[9];

    // private fields
    int _index = -1;
    bool _isOpen = false;

    void Start()
    {
        for (int i = 0; i < slotButtons.Length; i++)
        {
            int index = i;
            slotButtons[i].onClick.AddListener(() => OnSlotClicked(index));
        }
        confirm.onClick.AddListener(OnConfirm);
        shop.SetActive(false);
    }

    void Update()
    {
        if (_isOpen == false) return;
        else
            if (close.action.triggered) Close();
    }

    void OnSlotClicked(int index)
    {
        if (!shop.activeSelf) return;
        if (index < 0)
        {
            text.text = "Empty Slot!";
            img.sprite = null;
            return;
        }
        if (index >= PlayerManager.Local.fishInventory.Count) return;

        CaughtFish caught = PlayerManager.Local.fishInventory[index];
        if (caught.IsEmpty || caught.Species() == null)
        {
            text.text = "Empty Slot!";
            img.sprite = null;
            _index = -1;
            return;
        }
        _index = index;
        UpdateText(caught.Species().fishName, caught.SellPrice(), caught.size, 0);
        img.sprite = caught.Species().icon;
    }

    void OnConfirm()
    {
        if (_index < 0) return;
        PlayerManager.Local.RequestSell(_index);
        OnSlotClicked(-1);
    }

    void UpdateText(string name, int value, float size, int rating)
    {
        text.text = $"Selling {name}\nValue: ${value}\nSize: {size:F2} in\nRating: {rating}";
    }

    public void Toggle()
    {
        _isOpen = !_isOpen;
        PlayerManager.Local.cursorLocked = !_isOpen;
        shop.SetActive(_isOpen);
        Cursor.lockState = _isOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = _isOpen;
    }

    public void Close()
    {
        _index = -1;
        _isOpen = false;
        PlayerManager.Local.cursorLocked = !_isOpen;
        shop.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}