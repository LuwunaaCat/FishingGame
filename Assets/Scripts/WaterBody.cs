using UnityEngine;
using System.Collections.Generic;
using Mirror;

public class WaterBody : NetworkBehaviour
{
    [SerializeField] GameObject RippleRing;
    [SerializeField] GameObject FishingSpot;
    [SerializeField] LayerMask terrain;
    public Fish.Habitat habitat;
    public bool swimmable;
    Collider _collider;
    private int numFishingSpots;
    private int nextRefresh = 60;
    private List<GameObject> spots = new();

    void Start()
    {
        _collider = GetComponent<Collider>();
        RefreshFishingSpots();
    }

    void Update()
    {
        if (Time.time >= nextRefresh)
        {
            RefreshFishingSpots();
            nextRefresh += 60;
        }
    }

    public void SpawnRipple(Vector3 position)
    {
        position.y = transform.position.y + 0.02f;
        Instantiate(RippleRing, position, Quaternion.identity);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            SpawnRipple(other.transform.position);
    }

    void RefreshFishingSpots()
    {
        foreach(GameObject spot in spots)
        {
            if (spot == null)
            {
                spots.Remove(spot);
                continue;
            }
            if (!spot.GetComponent<FishingSpot>().ShouldRemove()) continue;

            spots.Remove(spot);
            NetworkServer.Destroy(spot);
        }
        float x = _collider.bounds.extents.x;
        float z = _collider.bounds.extents.z;
        float area = x * z;
        numFishingSpots = (int)Random.Range(0, area / 10);
        if (spots.Count < numFishingSpots)
        {
            for (int i = spots.Count; i < numFishingSpots; i++)
            {
                Vector3 pos = transform.position + new Vector3(Random.Range(-x, x), 0.05f, Random.Range(-z, z));
                if (!CheckSpot(pos))
                    spots.Add(Instantiate(FishingSpot, pos, Quaternion.identity));                
            }
        }
    }

    bool CheckSpot(Vector3 pos)
    {
        return Physics.Raycast(pos + Vector3.up * 5, Vector3.down, 5f, terrain);
    }
}
