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
        var records = PlayerManager.Local.fishRecords;

        foreach(CompendiumEntry entry in _entries)
            Destroy(entry.gameObject);
        _entries.Clear();

        // if this is the trash page
        if (_currPage == Enum.GetValues(typeof(Fish.Habitat)).Length)
        {
            // because trash is in every habitat, we only need to check one
            var fishes = FishRegistry.Instance.GetFishByTuple(Fish.Habitat.GRASSLANDS_POND, Fish.Rarity.GARBAGE);

            for(int i = 0; i < fishes.Count; i++)
            {
                _entries.Add(Instantiate(entryPrefab, entryContainer));
                _entries[i].Set(fishes[i], records.TryGetValue(fishes[i].id, out float best), best);
            }
            title.text = "Garbage";
        }
        // if this is the mythical page
        else if (_currPage == Enum.GetValues(typeof(Fish.Habitat)).Length + 1)
        {
            var fishes = FishRegistry.Instance.GetFishByRarity(Fish.Rarity.MYTHICAL);

            for(int i = 0; i < fishes.Count; i++)
            {
                _entries.Add(Instantiate(entryPrefab, entryContainer));
                _entries[i].Set(fishes[i], records.TryGetValue(fishes[i].id, out float best), best);
            }
            title.text = "Mythical Fish";
        }
        // if its a normal habitat page
        else
        {
            Fish.Habitat habitat = (Fish.Habitat)_currPage;
            var fishes = FishRegistry.Instance.GetFishByHabitat(habitat);

            int numTrash = 0;
            for(int i = 0; i < fishes.Count; i++) 
            {
                // don't show trash on every page
                if (fishes[i].rarity != Fish.Rarity.GARBAGE)
                {
                    _entries.Add(Instantiate(entryPrefab, entryContainer));
                    _entries[i - numTrash].Set(fishes[i], records.TryGetValue(fishes[i].id, out float best), best);
                } else numTrash++;

            }
            title.text = Fish.ToString(habitat);
        }
    }

    // +1 for next page, -1 for previous page
    public void ChangePage(int x)
    {
        if (_currPage + x >= 0 && _currPage + x < Enum.GetValues(typeof(Fish.Habitat)).Length + 2)
            _currPage += x;
        ShowPage();
    }
}