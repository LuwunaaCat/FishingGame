using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ConsumablePrefab : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public enum Space { NONE, STORE, INVENTORY, EQUIPPED, CHECKOUT }
    public enum Type { NONE, BAIT, TREAT }
    [SerializeField] TMP_Text displayName, quantity;
    [SerializeField] Image itemImage;
    Image background;
    [HideInInspector] public Consumable item;
    PlayerManager _player;
    TooltipUI _tooltip;
    Space space;
    Type type;
    bool _hovering;

    public void Initiailize(string id, Space space, int quantity = 1)
    {
        this.space = space;

        if (id[0] == 'T')
            type = Type.TREAT;
        else if (id[0] == 'B')
            type = Type.BAIT;
        else
            { Debug.LogError($"Unknown consumable type! {id}"); return; }

        _player = PlayerManager.Local;
        _tooltip = GetComponentInParent<TooltipUI>(true);
        background = GetComponent<Image>();

        item = ConsumableRegistry.Instance.GetConsumableByID(id);
        if (item == null)
        {
            Debug.LogError($"Consumable with ID {id} not found!");
            Destroy(gameObject);
            return;
        }

        itemImage.sprite = item.icon;
        displayName.text = item.displayName;
        background.color = space == Space.EQUIPPED ? item.equippedAccent : item.primaryAccent;

        switch (space)
        {
            case Space.INVENTORY:
            case Space.EQUIPPED:
                if (type == Type.BAIT)
                {
                    if (!_player.baitInventory.TryGetValue(id, out int amount) || amount <= 0)
                    {
                        Destroy(gameObject);
                        return;
                    }
                    displayName.text = $"{item.displayName} ({amount})";
                }
                else if (type == Type.TREAT)
                {
                    if (!_player.treatInventory.TryGetValue(id, out int amount) || amount <= 0)
                    {
                        Destroy(gameObject);
                        return;
                    }
                    displayName.text = $"{item.displayName} ({amount})";
                }
                break;
            case Space.STORE:
                if (type == Type.BAIT)
                {
                    if (!_player.unlockedBait.Contains(id))
                    {
                        Destroy(gameObject);
                        return;
                    }
                }
                else if (type == Type.TREAT)
                {
                    if (!_player.unlockedTreats.Contains(id))
                    {
                        Destroy(gameObject);
                        return;
                    }
                }
                displayName.text = $"{item.displayName}";
                break;
            // not checking if its unlocked here since it would have already been checked for the store init
            case Space.CHECKOUT:
                displayName.text = $"{item.displayName}";
                this.quantity.text = $"x{quantity}"; 
                break;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (item == null || _tooltip == null) return;
        _hovering = true;
        _tooltip.Show(item.id);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _hovering = false;
        if (_tooltip != null) _tooltip.Hide();
    }

    void OnDisable()
    {
        if (_hovering && _tooltip != null) _tooltip.Hide();
        _hovering = false;
    }

    public void Interact()
    {
        if (item == null) return;
        if (type == Type.BAIT)
        {
            switch (space)
            {
                case Space.INVENTORY:
                    if (_player.equippedBaits.Count < _player.maxBaitEquipped)
                        _player.CmdEquipBait(item.id);
                    break;
                case Space.EQUIPPED:
                    _player.CmdUnequipBait(item.id);
                    break;
                case Space.STORE:
                    _player.GetComponentInChildren<ShopUI>().AddToCart(item.id);
                    break;
                case Space.CHECKOUT:
                    // nothing to do
                    break;
            }
        }
        if (type == Type.TREAT)
        {
            switch (space)
            {
                case Space.INVENTORY:
                    if (_player.equippedTreat.IsActive)
                    {
                        Debug.LogWarning("Replacing active treat!");
                        _player.CmdUseTreat(item.id);
                    }
                    break;
                case Space.STORE:
                    _player.GetComponentInChildren<ShopUI>().AddToCart(item.id);
                    break;
                case Space.EQUIPPED:
                case Space.CHECKOUT:
                    // nothing to do
                    break;
            }
        }
    }
}