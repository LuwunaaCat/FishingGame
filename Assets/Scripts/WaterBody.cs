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
    Bounds _bounds;
    readonly List<FishingSpot> _spots = new();
    int numSpots;

    void Start()
    {
        _collider = GetComponent<Collider>();
        _bounds = _collider.bounds;
        float area = _bounds.extents.x * _bounds.extents.z;
        numSpots = (int)Random.Range(area/100, area/20);
        BuildCandidates();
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

    List<Vector3> _candidates = new();
    public void BuildCandidates()
    {
        TerrainData td = Terrain.activeTerrain.terrainData;
        Vector3 size = td.size;
        for(int x = 0; x < size.x; x++)
        {
            for (int z = 0; z < size.z; z++)
            {
                float height = td.GetHeight(x, z);
                if (height >= _bounds.max.y) continue;

                float diff = height - _bounds.max.y;
                if (diff < -0.5f && diff > -5f)
                {
                    _candidates.Add(new Vector3(x, _bounds.max.y, z));
                }
            }
        }
    }

    public void RefreshFishingSpots()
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

        for(int i = 0; i < numSpots; i++)
        {
            int count = _candidates.Count;
            Vector3 pos = _candidates[Random.Range(0, count)];
            if (IsValidSpot(pos))
            {
                var spot = Instantiate(fishingSpotPrefab, pos, Quaternion.identity).GetComponent<FishingSpot>();
                NetworkServer.Spawn(spot.gameObject);
                _spots.Add(spot);
            }
        }
    }

    bool IsValidSpot(Vector3 pos)
    {
        // if (!Physics.Raycast(pos + Vector3.up * 50f, Vector3.down, 100f, waterLayer | terrain))
        //     return false;
        foreach (var s in _spots)
        {
            if ((s.transform.position - pos).sqrMagnitude < minSpacing * minSpacing)
                return false;            
        }
        return true;
    }
}