using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BaitPrefab : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public enum Space { NONE, STORE, INVENTORY, EQUIPPED }
    [SerializeField] TMP_Text text;
    [SerializeField] Image baitImage;
    Image buttonImage;
    public Bait bait;
    PlayerManager _player;
    TooltipUI _tooltip;
    Space space;
    bool _hovering;

    public void Initiailize(string id, Space space)
    {
        this.space = space;
        _player = PlayerManager.Local;
        _tooltip = GetComponentInParent<TooltipUI>(true);
        buttonImage = GetComponent<Image>();

        bait = BaitRegistry.Instance.GetBaitById(id);
        if (bait == null)
        {
            Debug.LogError($"Bait with ID {id} not found!");
            Destroy(gameObject);
            return;
        }

        baitImage.sprite = bait.icon;
        text.text = bait.displayName;

        switch (space)
        {
            case Space.INVENTORY:
            case Space.EQUIPPED:
                if (!_player.baitInventory.TryGetValue(id, out int amount) || amount <= 0)
                {
                    Destroy(gameObject);
                    return;
                }
                text.text = $"{bait.displayName} ({amount})";
                if (space == Space.EQUIPPED) buttonImage.color = Color.orange;
                break;
            case Space.STORE:
                if (!_player.unlockedBait.Contains(id)) { Destroy(gameObject); return; }
                text.text = $"{bait.displayName} - ${bait.price}";
                break;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (bait == null || _tooltip == null) return;
        _hovering = true;
        _tooltip.Show(bait.displayName, bait.description);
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
        if (bait == null) return;
        switch (space)
        {
            case Space.INVENTORY:
                if (_player.equippedBaits.Count < _player.maxBaitEquipped)
                    _player.CmdEquipBait(bait.id);
                break;
            case Space.EQUIPPED:
                _player.CmdUnequipBait(bait.id);
                break;
            case Space.STORE:
                // ShopUI handles selection and its Confirm button
                break;
        }
    }
}