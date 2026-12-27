using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerUI : MonoBehaviour
{
    PlayerManager _owner;
    public enum Space { NONE, DISAMBIG, COMPENDIUM, INVENTORY }; 
    Space _space = Space.NONE;

    [Header("Actions")]
    [SerializeField] InputActionReference toggleAction;
    [SerializeField] InputActionReference closeAction;

    [Header("Disambiguation UI")]
    [SerializeField] GameObject disambigUI;
    [SerializeField] GameObject compendiumUI, inventoryUI;
    [SerializeField] Button compendiumButton, inventoryButton;

    [Header("Permenant UI")]
    public Image[] hotbar = new Image[9];
    public TMP_Text money;
    bool _isOpen = false;
    void Awake() => _owner = GetComponentInParent<PlayerManager>(true);

    void Start()
    {
        Close();
        compendiumButton.onClick.AddListener(() => Open(Space.COMPENDIUM));
        inventoryButton.onClick.AddListener(() => Open(Space.INVENTORY));
    }

    void Update()
    {
        if (_owner == null || !_owner.isLocalPlayer) return;

        if (!_isOpen)
        {
            if (toggleAction.action.triggered && _owner.cursorLocked)
                Open();
        }
        else
        {
            if (toggleAction.action.triggered || closeAction.action.triggered)
                Close();
        }
    }

    void Open(Space space = Space.DISAMBIG)
    {
        _space = space;
        _isOpen = true;

        switch (space)
        {
            case Space.NONE:
            case Space.DISAMBIG:
                disambigUI.SetActive(true);
                compendiumUI.GetComponent<CompendiumUI>().Close();
                inventoryUI.GetComponent<InventoryUI>().Close();
                break;
            case Space.COMPENDIUM:
                disambigUI.SetActive(false);
                compendiumUI.GetComponent<CompendiumUI>().Toggle();
                inventoryUI.GetComponent<InventoryUI>().Close();
                break;
            case Space.INVENTORY:
                disambigUI.SetActive(false);
                compendiumUI.GetComponent<CompendiumUI>().Close();
                inventoryUI.GetComponent<InventoryUI>().Toggle();
                break;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        _owner.cursorLocked = false;
    }

    void Close()
    {
        switch (_space)
        {
            case Space.COMPENDIUM:
            case Space.INVENTORY:
                _space = Space.DISAMBIG;
                Open(_space);
                break;
            case Space.NONE:
            case Space.DISAMBIG:
                _space = Space.NONE;
                disambigUI.SetActive(false);
                compendiumUI.GetComponent<CompendiumUI>().Close();
                inventoryUI.GetComponent<InventoryUI>().Close();

                _isOpen = false;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                _owner.cursorLocked = true;
                break;
        }
    }
}
