using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerUI : MonoBehaviour
{
    [SerializeField] InputActionReference toggleAction;
    [SerializeField] InputActionReference closeAction;
    [SerializeField] GameObject disambigUI, compendiumUI, inventoryUI;
    public Image[] hotbar = new Image[9];
    public TMP_Text money;
    bool _isOpen = false;

    void Update()
    {
        if (PlayerManager.Local == null) return;

        if (!_isOpen)
        {
            if (toggleAction.action.triggered)
                OpenUI();
        }
        else
        {
            if (toggleAction.action.triggered || closeAction.action.triggered)
                CloseUI();
        }
    }

    void OpenUI()
    {
        _isOpen = true;
        Cursor.lockState = CursorLockMode.None;
        PlayerManager.Local.cursorLocked = false;
        disambigUI.SetActive(true);
    }

    void CloseUI()
    {
        _isOpen = false;
        Cursor.lockState = CursorLockMode.Locked;
        PlayerManager.Local.cursorLocked = true;
        disambigUI.SetActive(false);
        CloseCompendium();
        CloseInventory(); 
    }

    public void OpenCompendium()
    {
        disambigUI.SetActive(false);
        compendiumUI.GetComponent<CompendiumUI>().Toggle();
    }

    public void CloseCompendium()
    {
        compendiumUI.GetComponent<CompendiumUI>().Close();
    }

    public void OpenInventory()
    {
        disambigUI.SetActive(false);
        inventoryUI.GetComponent<InventoryUI>().Toggle();
    }

    public void CloseInventory()
    {
        inventoryUI.GetComponent<InventoryUI>().Close();
    }
}
