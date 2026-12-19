using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CompendiumUI : MonoBehaviour
{
    static public bool isOpen;
    [SerializeField] GameObject book;
    [SerializeField] InputActionReference toggleAction;
    [SerializeField] InputActionReference closeAction;
    [SerializeField] CompendiumEntry entryPrefab;
    [SerializeField] Transform entryContainer;
    [SerializeField] Button nextButton, prevButton;
    [SerializeField] TMP_Text title;
    int _currPage;

    List<CompendiumEntry> _entries = new(); // resued for each page

    void Start()
    {
        book.SetActive(false);
    }

    void Update()
    {
        if (toggleAction.action.triggered) Toggle();
        if (isOpen && closeAction.action.triggered) Close();
    }

    void Toggle()
    {
        if (PlayerManager.Local == null) return;

        isOpen = !isOpen;
        PlayerManager.Local.cursorLocked = !isOpen;
        book.SetActive(isOpen);
        Cursor.lockState = isOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isOpen;
        if (isOpen) ShowPage();
    }

    void Close()
    {
        isOpen = false;
        PlayerManager.Local.cursorLocked = !isOpen;
        book.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void ShowPage()
    {
        Fish.Habitat habitat = (Fish.Habitat)_currPage;
        List<Fish> fishes = FishRegistry.Instance.GetFishByHabitat(habitat);
        var records = PlayerManager.Local.records;
        
        foreach(CompendiumEntry entry in _entries)
            Destroy(entry.gameObject);
        _entries.Clear();

        int numTrash = 0;
        for(int i = 0; i < fishes.Count; i++) 
        {
            if (fishes[i].habitats.Length != 0)    // don't show trash on every page
            {
                _entries.Add(Instantiate(entryPrefab, entryContainer));
                _entries[i - numTrash].Set(fishes[i], records.TryGetValue(fishes[i].id, out float best), best);
            } else numTrash++;
        }
        title.text = Fish.ToString(habitat);
    }

    // +1 for next page, -1 for previous page
    public void ChangePage(int x)
    {
        if (_currPage + x >= 0 && _currPage + x < Enum.GetValues(typeof(Fish.Habitat)).Length)
            _currPage += x;
        ShowPage();
    }
}