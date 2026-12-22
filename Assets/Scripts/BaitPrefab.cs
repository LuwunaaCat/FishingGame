using Mirror.Authenticators;
using Mirror.BouncyCastle.Asn1.Misc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BaitPrefab : MonoBehaviour
{
    public enum Space { NONE, STORE, INVENTORY }
    [SerializeField] TMP_Text text;
    [SerializeField] Image baitImage;
    Image buttonImage;
    public Bait bait;
    PlayerManager _player;
    bool _canUse = true;
    Space space;
    public void Initiailize(string id, Space space)
    {
        this.space = space;

        _player = GetComponentInParent<PlayerManager>();
        buttonImage = GetComponentInChildren<Image>();
        bait = BaitRegistry.Instance.GetBaitById(id);
        if (bait == null)
        {
            Debug.LogError($"Bait with ID {id} not found!");
            return;
        }
        baitImage.sprite = bait.icon;
        text.text = bait.displayName;

        if (space == Space.INVENTORY)
        {
            
            if (_player.baitInventory[id] <= 0)
            {
                buttonImage.color = Color.gray;
                _canUse = false;   
            }
        } 
        else if (space == Space.STORE)
        {
            if (!_player.unlockedBait.Contains(id))
            {
                Destroy(gameObject);
            }    
        }
    }

    public void Interact()
    {
        if (bait == null || bait.IsEmpty) return;
        if (space == Space.INVENTORY)
        {
            if (_canUse && _player.equippedBaits.Count < _player.maxBaitEquipped)
            {
                _player.CmdEquipBait(bait.id);
                _canUse = false;
                buttonImage.color = Color.gray;
                Debug.Log($"Equipped {bait.displayName} {bait.id}");            
            }
            else
            {
                Debug.Log("Failed to equip bait!");
            }
        }
        else if (space == Space.STORE)
        {
            // idk what to put here
        }
    }
}
