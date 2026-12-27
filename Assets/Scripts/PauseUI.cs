using Mirror;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Net;
using System.Net.Sockets;
using TMPro;

public class PauseUI : MonoBehaviour
{
    [SerializeField] InputActionReference openAction;
    [SerializeField] GameObject menu;
    [SerializeField] TMP_Text text;
    bool _isOpen = false;

    void Awake()
    {
        menu.SetActive(false);
    }

    void Update()
    {
        if (openAction.action.triggered && PlayerManager.Local.cursorLocked)
        {
            _isOpen = !_isOpen;
            Cursor.lockState = _isOpen ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = _isOpen;
            PlayerManager.Local.cursorLocked = !_isOpen;
            menu.SetActive(_isOpen);
            if (_isOpen)
            {
                if (NetworkServer.active)
                    text.text = "localhost:7777";
                else
                    text.text = "";
            }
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

    public void Save()
    {
        PlayerManager.Local.Save();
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
