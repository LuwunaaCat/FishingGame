using UnityEngine;
using Mirror;

public class FishingSpot : NetworkBehaviour
{
    public float spawnTimeMult = 0.5f;
    public float swimTimeMult = 0.5f;
    public float garbageMult = 0.5f;
    public float commonMult = 0.8f;
    public float rareMult = 2f;
    public float exclusiveMult = 2f;
    public float mythicalMult = 0f;

    float graceSeconds = 10f;
    [SyncVar(hook = nameof(OnDepletedChanged))] bool _depleted;
    [HideInInspector] public int occupants;
    [HideInInspector] public float _removeAt;
    int _fishLeft;

    public bool IsActive => !_depleted;

    public override void OnStartServer()
    {
        int players = Mathf.Max(1, NetworkManager.singleton.numPlayers);
        _fishLeft = Random.Range(players, players * 4);
    }

    [Server]
    public void DecrementFish()
    {
        _fishLeft--;
        if (_depleted && _fishLeft <= 0) Deplete();
    }

    void Deplete()
    {
        _depleted = true;
        _removeAt = Time.time + graceSeconds;
    }

    void OnDepletedChanged(bool _, bool depleted)
    {
        
    }

    [Server]
    public bool ShouldRemove() => _depleted && (occupants <= 0 || Time.time >= _removeAt);
}