using System.Collections.Generic;
using Mirror;
using TMPro;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
    enum Screen { MODE, CHARACTER_SELECT, NEW_CHARACTER }
    enum Mode { NONE, JOIN, HOST }

    [Header("Screens")]
    [SerializeField] GameObject modeScreen;
    [SerializeField] GameObject characterScreen;
    [SerializeField] GameObject newCharScreen;

    [Header("Character select")]
    [SerializeField] SavePrefab slotPrefab;
    [SerializeField] Transform slotContainer;
    [SerializeField] TMP_InputField addressInput;
    [SerializeField] TMP_Text hostText;

    [Header("New character")]
    [SerializeField] TMP_InputField nameInput;
    [SerializeField] TMP_Text statusText;

    const int MaxCharacters = 3;
    Mode _mode = Mode.NONE;
    Screen _screen;
    string defaultHost = "localhost";
    ushort defaultPort = 7777;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Show(Screen.MODE);
    }

    void Show(Screen screen)
    {
        _screen = screen;
        modeScreen.SetActive(screen == Screen.MODE);
        characterScreen.SetActive(screen == Screen.CHARACTER_SELECT);
        newCharScreen.SetActive(screen == Screen.NEW_CHARACTER);
        hostText.gameObject.SetActive(_mode == Mode.HOST);
        statusText.text = "";

        if (screen == Screen.CHARACTER_SELECT)
        {
            addressInput.gameObject.SetActive(_mode == Mode.JOIN);
            PopulateSlots();
        }
        else if (screen == Screen.NEW_CHARACTER)
        {
            nameInput.text = "";
        }
    }

    public void JoinServer()
    {
        _mode = Mode.JOIN;
        Show(Screen.CHARACTER_SELECT);
    }
    
    public void HostServer()
    {
        _mode = Mode.HOST;
        Show(Screen.CHARACTER_SELECT);
    }

    public void Back()
    {
        switch (_screen)
        {
            case Screen.NEW_CHARACTER:
                Show(Screen.CHARACTER_SELECT);
                break;
            case Screen.CHARACTER_SELECT:
                _mode = Mode.NONE;
                Show(Screen.MODE);
                break;
        }
    }

    public void ConfirmChar()
    {
        string charName = string.IsNullOrWhiteSpace(nameInput.text) ? "Angler" : nameInput.text.Trim();
        var save = new SaveData(System.Guid.NewGuid().ToString(), charName, 0, new List<CaughtFish>(),
            new List<RecordEntry>(), new List<string>(), new List<ConsumableEntry>(), new List<string>(),
            new List<string>(), new List<ConsumableEntry>(), new EquippedTreat());
        SaveSystem.Save(save);
        StartGame(save);
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void PopulateSlots()
    {
        foreach (Transform child in slotContainer)
            Destroy(child.gameObject);

        List<SaveData> saves = SaveSystem.LoadAll();
        for (int i = 0; i < MaxCharacters; i++)
        {
            SavePrefab slot = Instantiate(slotPrefab, slotContainer);
            if (i < saves.Count)
            {
                SaveData data = saves[i];   // copy for the lambda
                slot.Setup($"{data.characterName}\nFish: {data.records.Count}", () => StartGame(data));
            }
            else
            {
                slot.Setup("New character!", () => Show(Screen.NEW_CHARACTER));
            }
        }
    }

    bool TrySetPort(ushort port)
    {
        var transport = NetworkManager.singleton.transport;
        if (transport is PortTransport pt)
        {
            pt.Port = port;
            return true;
        }
        Debug.LogWarning($"{transport.GetType().Name} has no port setting");
        return false;
    }

    // accepts host, host:port, or an empty string (anything with multiple colons is IPv6)
    bool TryParseAddress(string input, out string host, out ushort port)
    {
        host = defaultHost; // localhost
        port = defaultPort; // 7777

        input = input.Trim();
        if (input.Length == 0) return true;

        int colon = input.IndexOf(':');
        if (colon >= 0 && colon == input.LastIndexOf(':'))
        {
            string portPart = input.Substring(colon + 1);
            input = input.Substring(0, colon);
            if (portPart.Length > 0 && !ushort.TryParse(portPart, out port)) return false;
            if (port == 0) port = defaultPort;
        }
        if (!string.IsNullOrWhiteSpace(input)) host = input;
        return true;
    }

    void StartGame(SaveData character)
    {
        if (_mode == Mode.NONE) return;
        if (NetworkClient.active || NetworkServer.active) return;   // ignore double clicks

        SessionData.SelectedCharacter = character;

        if (_mode == Mode.HOST)
        {
            TrySetPort(defaultPort);
            NetworkManager.singleton.StartHost();
        }
        else
        {
            if (!TryParseAddress(addressInput.text, out string host, out ushort port))
            {
                statusText.text = "Invalid port!";
                return;
            }
            NetworkManager.singleton.networkAddress = host;
            TrySetPort(port);
            NetworkManager.singleton.StartClient();
            statusText.text = "Connecting...";
        }
        MusicManager.Instance.SetState(MusicManager.State.EXPLORING);
    }
}
