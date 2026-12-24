using System;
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

    [Header("New character")]
    [SerializeField] TMP_InputField nameInput;
    [SerializeField] TMP_Text statusText;

    const int MaxCharacters = 3;
    Mode _mode = Mode.NONE;
    Screen _screen;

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
            new List<RecordEntry>(), new List<string>(), new List<BaitEntry>(), new List<string>());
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

    void StartGame(SaveData character)
    {
        if (_mode == Mode.NONE) return;
        if (NetworkClient.active || NetworkServer.active) return;   // ignore double clicks

        SessionData.SelectedCharacter = character;

        if (_mode == Mode.HOST)
        {
            NetworkManager.singleton.StartHost();
        }
        else
        {
            NetworkManager.singleton.networkAddress =
                string.IsNullOrWhiteSpace(addressInput.text) ? "localhost" : addressInput.text.Trim();
            NetworkManager.singleton.StartClient();
            statusText.text = "Connecting...";
        }
    }
}
