using UnityEngine;
using UnityEngine.UI;

public class BaitPrefab : MonoBehaviour
{
    Image image;
    Bait bait;
    PlayerManager _player;
    bool _canBuy = true;
    public void Initiailize(string id)
    {
        _player = GetComponentInParent<PlayerManager>();
        image = GetComponentInChildren<Image>();
        bait = BaitRegistry.Instance.GetBaitById(id);
        image.sprite = bait.icon;
        if (_player.baitInventory[id] <= 0)
        {
            image.color = Color.gray;
            _canBuy = false;   
        }
    }

    public void EquipBait()
    {
        if (bait == null || bait.IsEmpty) return;
        if (_canBuy)
            _player.CmdEquipBait(bait.id);
    }
}
