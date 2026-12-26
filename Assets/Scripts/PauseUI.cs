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
                    UpdateAddress();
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

    // stupid fucking lambda coroutine bullshit i hate c#
    void UpdateAddress()
    {
        StartCoroutine(FetchPublicIP(ip => {
            text.text = ip != null ?
                $"IP: {ip}:7777\nLAN:{GetLocalIPv4()}" :
                $"Couldn't find your public IP\nLAN:{GetLocalIPv4()}";
        }));
    }

    static string GetLocalIPv4()
    {
        try
        {
            using var socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, 0);
            socket.Connect("8.8.8.8", 65530);
            return ((IPEndPoint)socket.LocalEndPoint).Address.ToString();
        }
        catch { return null; }
    }

    IEnumerator FetchPublicIP(System.Action<string> done)
    {
        using var req = UnityEngine.Networking.UnityWebRequest.Get("https://api.ipify.org");
        req.timeout = 5;
        yield return req.SendWebRequest();
        done(req.result == UnityEngine.Networking.UnityWebRequest.Result.Success
            ? req.downloadHandler.text.Trim() : null);
    }
}
