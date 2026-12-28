using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TreatPrefab : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public enum Space { NONE, STORE, INVENTORY, EQUIPPED }
    [SerializeField] TMP_Text text;
    [SerializeField] Image treatImage;
    Image buttonImage;
    public Treat treat;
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

        treat = TreatRegistry.Instance.GetTreatById(id);
        if (treat == null)
        {
            Debug.LogError($"Treat with ID {id} not found!");
            Destroy(gameObject);
            return;
        }

        treatImage.sprite = treat.icon;
        text.text = treat.displayName;

        switch (space)
        {
            case Space.INVENTORY:
            case Space.EQUIPPED:
                if (!_player.treatInventory.TryGetValue(id, out int amount) || amount <= 0)
                {
                    Destroy(gameObject);
                    return;
                }
                text.text = $"{treat.displayName} ({amount})";
                if (space == Space.EQUIPPED) buttonImage.color = Color.orange;
                break;
            case Space.STORE:
                if (!_player.unlockedTreats.Contains(id)) { Destroy(gameObject); return; }
                text.text = $"{treat.displayName} - ${treat.price}";
                break;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (treat == null || _tooltip == null) return;
        _hovering = true;
        _tooltip.Show(treat.displayName, treat.description);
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
        if (treat == null) return;

        if (space == Space.INVENTORY)
        {
            if (_player.equippedTreat.IsActive)
            {
                Debug.LogWarning("Treat is still active!");
                // confirm the player wants to override the effect
            }
            _player.CmdUseTreat(treat.id);
        }
        // nothing to do for Equipped or Shop (ShopUI handles it)
    }
}