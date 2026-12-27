using System.Collections.Generic;
using Mirror;
using UnityEngine;
using UnityEngine.Serialization;

public class WaterBody : MonoBehaviour
{
    [FormerlySerializedAs("FishingSpot")] [SerializeField] GameObject fishingSpotPrefab;
    [SerializeField] LayerMask waterLayer, terrain;
    [SerializeField] float minSpacing = 1.5f;
    public Fish.Habitat habitat;
    public bool swimmable;

    Collider _collider;
    readonly List<FishingSpot> _spots = new();
    float _nextRefresh;

    void Start()
    {
        _collider = GetComponent<Collider>();
    }

    void Update()
    {
        if (NetworkServer.active && Time.time >= _nextRefresh)
            RefreshFishingSpots();
    }

    public void SpawnRipple(Vector3 position, PlayerManager source) // server only
    {
        position.y = transform.position.y + 0.02f;
        source.RpcRipple(position);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!NetworkServer.active || !other.CompareTag("Player")) return;
        var player = other.GetComponentInParent<PlayerManager>();
        if (player != null) SpawnRipple(other.transform.position, player);
    }

    void RefreshFishingSpots()
    {
        Debug.Log("Refreshing spots...");
        // backwards, so removing is safe
        for (int i = _spots.Count - 1; i >= 0; i--)
        {
            FishingSpot s = _spots[i];
            if (s == null)
            {
                _spots.RemoveAt(i);
                continue;
            }
            if (s.ShouldRemove())
            {
                _spots.RemoveAt(i);
                NetworkServer.Destroy(s.gameObject);                
            }
        }

        Bounds b = _collider.bounds;
        int target = Random.Range(1, (int)(b.extents.x * b.extents.z / 10f));

        for (int tries = 0; _spots.Count < target && tries < target * 10; tries++)
        {
            Vector3 pos = new Vector3(Random.Range(b.min.x, b.max.x), b.max.y + 0.05f, Random.Range(b.min.z, b.max.z));
            if (IsValidSpot(pos))
            {
                var spot = Instantiate(fishingSpotPrefab, pos, Quaternion.identity).GetComponent<FishingSpot>();
                NetworkServer.Spawn(spot.gameObject);
                _spots.Add(spot);  
            }
        }

        _nextRefresh = Time.time + 60f;
    }

    bool IsValidSpot(Vector3 pos)
    {
        // the first thing hit from high above must be THIS lake: not a hill, not another lake
        if (!Physics.Raycast(pos + Vector3.up * 50f, Vector3.down, 100f, waterLayer | terrain))
            return false;

        foreach (var s in _spots)
            if ((s.transform.position - pos).sqrMagnitude < minSpacing * minSpacing)
            {
                Debug.Log($"Overlapping spot at {pos}");
                return false;
            }
        return true;
    }
}