using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CompendiumEntry : MonoBehaviour
{
    [SerializeField] Image icon;
    [SerializeField] TMP_Text nameText, recordText;

    public void Set(Fish fish, bool caught, float size)
    {
        icon.sprite = fish.icon;
        icon.color = caught ? Color.white : Color.black;    // sillouhete if its not caught
        nameText.text = caught ? fish.fishName : "???";
        recordText.text = caught ? $"{size:F2} in" : "0.00 in";
    }
}