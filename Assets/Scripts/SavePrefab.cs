// using UnityEngine;
// using TMPro;

// public class SavePrefab : MonoBehaviour
// {
//     public enum Mode { NEW, LOAD };
//     public Mode mode;
//     [SerializeField] TMP_Text text;
//     SaveData _save;
//     MainMenu menuScript;

//     void Start() => menuScript = FindAnyObjectByType<MainMenu>();

//     public void Initialize()
//     {
//         text.text = "New character!";
//     }
//     public void Initialize(SaveData save)
//     {
//         _save = save;
//         text.text = $"{save.characterName}\nFish:{save.records.Count}";
//     }

//     public void OnClick()
//     {
//         if (mode == Mode.LOAD)
//             menuScript.StartGame(_save);
//         else
//             menuScript.NewChar();
//     } 
// }

using System;
using TMPro;
using UnityEngine;

public class SavePrefab : MonoBehaviour
{
    [SerializeField] TMP_Text text;
    Action _onClick;

    public void Setup(string label, Action onClick)
    {
        text.text = label;
        _onClick = onClick;
    }

    public void OnClick() => _onClick?.Invoke();   // wired to the Button's OnClick in the prefab
}