using Mirror;
using UnityEngine;
using UnityEngine.InputSystem;

public class PauseUI : MonoBehaviour
{
    [SerializeField] InputActionReference openAction;
    [SerializeField] GameObject menu;
    bool _isOpen = false;

    void Awake()
    {
        menu.SetActive(false);
    }

    void Update()
    {
        // if the player presses escape and they are not in a menu (cursor is locked)
        if (openAction.action.triggered && PlayerManager.Local.cursorLocked)
        {
            _isOpen = !_isOpen;
            Cursor.lockState = _isOpen ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = _isOpen;
            PlayerManager.Local.cursorLocked = !_isOpen;
            menu.SetActive(_isOpen);
        }
    }

    public void Resume()
    {
        _isOpen = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        menu.SetActive(false);
        PlayerManager.Local.cursorLocked = true;
    }

    public void Invite()
    {
        Debug.Log("Not implemented yet!");
        // steam relay
    }

    public void Settings()
    {
        Debug.Log("Not implented yet!");
        // open settings menu
        // to be implemented
    }

    public void Quit()
    {
        PlayerManager.Local.Save();

        if (NetworkManager.singleton.mode == NetworkManagerMode.Host)
            NetworkManager.singleton.StopHost();
        else
            NetworkManager.singleton.StopClient();    
    }
}
