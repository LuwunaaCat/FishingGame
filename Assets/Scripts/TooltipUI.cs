using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class TooltipUI : MonoBehaviour
{
    [SerializeField] RectTransform panel;
    [SerializeField] TMP_Text titleText, description, price;
    Vector2 offset = new Vector2(16f, -16f);

    void Awake() => panel.gameObject.SetActive(false);

    void LateUpdate()
    {
        if (panel.gameObject.activeSelf) Follow();
    }

    public void Show(string id)
    {
        if (id[0] == 'T')
        {
            Treat item = ConsumableRegistry.Instance.GetTreatByID(id);
            titleText.text = item.displayName;
            price.text = $"${item.price:F2}";
            description.text = item.TooltipBody;
        }
        else if (id[0] == 'B')
        {
            Bait item = ConsumableRegistry.Instance.GetBaitByID(id);
            titleText.text = item.displayName;
            price.text = $"${item.price:F2}";
            description.text = item.TooltipBody;
            
        }
        else
        {
            Debug.Log($"Unkonwn consumable! {id}");
            return;
        }
        panel.gameObject.SetActive(true);
        LayoutRebuilder.ForceRebuildLayoutImmediate(panel); // resizes to textbox size
    }

    public void Hide()
    {
        panel.gameObject.SetActive(false);
    }

    void Follow()
    {
        if (Mouse.current == null) return;

        Vector2 mouse = Mouse.current.position.ReadValue();
        Vector2 size = Vector2.Scale(panel.rect.size, panel.lossyScale);
        Vector2 pos = mouse + offset;

        if (pos.x + size.x > Screen.width) pos.x = mouse.x - offset.x - size.x;   // flip to the left of the cursor
        if (pos.y - size.y < 0f) pos.y = mouse.y - offset.y + size.y;             // flip above the cursor

        panel.position = pos;
    }
}