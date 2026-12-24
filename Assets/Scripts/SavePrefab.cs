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