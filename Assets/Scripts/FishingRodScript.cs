using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Mirror;
using System;

public class FishingRodScript : NetworkBehaviour
{
    public enum State { IDLE, WAITING, APPROACHING, NIBBLING, MINIGAME, RESOLVING };
    public State state = State.IDLE;
    [SerializeField] InputActionReference CastLine;
    public float MaxLength;
    public int level;
    // public Vector2 spawnTimeRange = new Vector2(10, 20);
    public Vector2 spawnTimeRange = new Vector2(1, 2);
    public Vector2 swimTimeRange = new Vector2(3, 8);
    private float spawnTime;
    private float swimTime;
    [SerializeField] float garbageChance = 10f;
    [SerializeField] float commonChance = 60f;
    [SerializeField] float rareChance = 25f;
    [SerializeField] float exclusiveChance = 5f;
    [SerializeField] float mythicalChance = 1f;
    float garbageMult = 1f, commonMult = 1f, rareMult = 1f, exclusiveMult = 1f, mythicalMult = 0f;
    public LayerMask Water;
    [SerializeField] LayerMask fishingSpotLayer;
    [SerializeField] LayerMask terrainLayer;
    public GameObject BobberPrefab;
    [SyncVar(hook = nameof(OnBobberChanged))] private GameObject _bobber;
    [SerializeField] FishingLineScript FishingLine;
    float sellValue = 1;
    float catchValue = 0f;
    float _arriveAt;    // timestamp: set when the fish spawns
    float _departAt;    // timestamp: when the fish automatically leaves
    [SerializeField] GameObject shadowPrefab;
    CaughtFish _catch;
    GameObject _shadow;
    Fish.Habitat currHabitat;
    WaterBody _water;
    FishingSpot _spot;
    PlayerManager _player;
    readonly List<string> _usedBaitIDs = new();

    void Start()
    {
        _player = GetComponentInParent<PlayerManager>();
    }

    void Update()
    {
        if (isLocalPlayer && _player.cursorLocked)
        {
            HandleInput();
        }
        if (isServer)
        {
            ServerTick();            
        }
    }
    void HandleInput()
    {
        if (!CastLine.action.triggered) return;
    
        if (_bobber == null)
        {
            Transform cam = Camera.main.transform;
            if (Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, MaxLength, Water | terrainLayer) && 
                hit.collider.GetComponent<WaterBody>() != null)
            {
                CmdCast(hit.point);
            }
        } 
        else
        {
            CmdPull();
        }
    }

    [Command]
    void CmdCast(Vector3 point)
    {
        if (state != State.IDLE) return;
        // check to see if the bobber is too far from the player, player may be cheating if so
        if ((point - transform.position).sqrMagnitude > MaxLength * MaxLength * 1.5f) return;
        // Re-check the position to make sure a bobber isn't placed just anywhere
        if (Physics.Raycast(point + Vector3.up, Vector3.down, out RaycastHit hit, 3f, Water)
         && hit.collider.GetComponent<WaterBody>() is WaterBody water)
            Cast(hit, water);
    }

    [Command]
    void CmdPull()
    {
        if (state == State.IDLE) return;

        HandlePull();
        Retract();
    }

    void ServerTick()
    {
        switch (state)
        {
            case State.WAITING:
                if (Time.time >= spawnTime)
                {
                    _arriveAt = Time.time + swimTime;
                    Vector3 bobberPos = _bobber.transform.position;
                    
                    _catch = PickRandFish();
                    if (_catch == null || _catch.IsEmpty)
                    {
                        Debug.LogError("No fish in this habitat!");
                        Retract();
                        break;
                    }

                    GameObject shadow = Instantiate(shadowPrefab);
                    NetworkServer.Spawn(shadow);
                    _shadow = shadow;
                    if (GetSpawnPoint(bobberPos, out Vector3 startPos))
                    {
                        _shadow.GetComponent<ShadowFish>().Initialize(startPos, bobberPos, _arriveAt);
                        state = State.APPROACHING;
                    }
                    else
                    {
                        Debug.LogError("Bad fishing location, please try a different spot!");
                        Retract();
                    }
                }
                break;
            case State.APPROACHING:
                if (Time.time >= _arriveAt) 
                {
                    ConsumeBait();
                    _water.SpawnRipple(_bobber.transform.position);
                    _departAt = Time.time + 3f;
                    state = State.NIBBLING;
                }
                break;
            case State.NIBBLING:
                if (Time.time >= _departAt)
                {
                    Debug.Log("Fish got away!");
                    Retract();
                }
                break;
        }     
    }

    void Cast(RaycastHit hit, WaterBody water)
    {
        garbageMult = commonMult = rareMult = exclusiveMult = 1f;
        mythicalMult = 0f;
        sellValue = 1f;
        catchValue = 0f;

        _water = water;
        currHabitat = _water.habitat;

        // Spawn a bobber in the server
        GameObject bobber = Instantiate(BobberPrefab, hit.point, Quaternion.identity);
        NetworkServer.Spawn(bobber);
        _bobber = bobber;

        _water.SpawnRipple(hit.point);

        spawnTime = UnityEngine.Random.Range(spawnTimeRange.x, spawnTimeRange.y);
        swimTime = UnityEngine.Random.Range(swimTimeRange.x, swimTimeRange.y);

        Collider[] hits = Physics.OverlapSphere(hit.point, 0.1f, fishingSpotLayer);
        // it returns an array, but we really only care about one
        if (hits.Length > 0 && hits[0].TryGetComponent(out FishingSpot spot) && spot.IsActive)
        {
            _spot = spot;
            spot.occupants++;
            spawnTime *= spot.spawnTimeMult;
            swimTime *= spot.swimTimeMult;
            this.commonMult *= spot.commonMult;
            this.rareMult *= spot.rareMult;
            this.exclusiveMult *= spot.exclusiveMult;
            this.garbageMult *= spot.garbageMult;
            this.mythicalMult += spot.mythicalMult;
        }
        ApplyBait();
        spawnTime += Time.time;
        state = State.WAITING;
    }

    void Retract()
    {
        _catch = null;
        if (_spot != null) 
        {
            _spot.occupants--;
            _spot = null;
        }
        state = State.IDLE;
        if (_bobber != null) NetworkServer.Destroy(_bobber);
        _bobber = null;
        if (_shadow != null) NetworkServer.Destroy(_shadow);
        _shadow = null;

        _usedBaitIDs.Clear();
    }

    void HandlePull()
    {
        switch (state)
        {
            case State.WAITING:
                Debug.Log("No fish was even approaching yet! Reel in your line when you see a splash next time.");
                break;
            case State.APPROACHING:
            case State.NIBBLING:
                if (_catch == null || _catch.IsEmpty)
                {
                    Debug.LogError($"Fish is null, likely a double click or a server error");
                    return;
                }
                float offset = Mathf.Abs(Time.time - _arriveAt);
                switch (_catch.Species().rarity)
                {
                    case Fish.Rarity.GARBAGE:
                    case Fish.Rarity.COMMON:
                        if (offset < 1f)
                            CatchFish();
                        else
                            Debug.Log("Fish escaped!");
                        break;
                    case Fish.Rarity.RARE:
                        if (offset < 0.8f)
                            CatchFish();
                        else
                            Debug.Log("Fish escaped!");
                        break;
                    case Fish.Rarity.EXCLUSIVE:
                    case Fish.Rarity.MYTHICAL:
                        if (offset < 0.5f)
                            CatchFish();
                        else
                            Debug.Log("Fish escaped!");
                        break;
                    default:
                        Debug.LogWarning($"Unknown fish rarity! {_catch.id}");
                        break;
                }
                break;
            default:
                Debug.LogWarning($"How did you even get this error message | state = {state}");
                break;
        }
    }

    private void CatchFish()
    {
        if (_player.RecordCatch(_catch))
            Debug.Log($"Record catch! {_catch.size:F2} in");

        if (_player.AddToInventory(_catch))                                  
            Debug.Log($"You caught {_catch.Species().fishName}! Sell price: {_catch.SellPrice()}");                       
        else
            Debug.Log($"You caught {_catch.Species().fishName} but your bag is full :(");

        _player.money += (int)catchValue;

        if (_spot != null) _spot.DecrementFish();
    }

    bool GetSpawnPoint(Vector3 bobberPos, out Vector3 spawn)
    {
        // if it fails 20 times in a row, probably a bad spot to fish
        for (int i = 0; i < 20; i++)
        {
            // pick a random spot between 5-12 meters out
            Vector2 circle = UnityEngine.Random.insideUnitCircle.normalized * UnityEngine.Random.Range(5f, 12f);
            spawn = bobberPos + new Vector3(circle.x, 0f, circle.y);
            if (!Physics.Linecast(bobberPos, spawn, terrainLayer, QueryTriggerInteraction.Collide))
                return true;
        }
        spawn = Vector3.zero;
        return false;
    }

    public CaughtFish PickRandFish()
    {
        FishRegistry registry = FishRegistry.Instance;
        Fish.Rarity rarity = RollRarity();
        IReadOnlyList<Fish> pool = registry.GetFishByTuple(currHabitat, rarity);

        while (pool.Count == 0 && rarity > Fish.Rarity.GARBAGE)
        {
            rarity--;
            pool = registry.GetFishByTuple(currHabitat, rarity);
        }
        if (pool.Count == 0) return null;
        return new CaughtFish(pool[UnityEngine.Random.Range(0, pool.Count)], sellValue);
    }

    private Fish.Rarity RollRarity()
    {
        float g = garbageChance * garbageMult;
        float c = commonChance * commonMult;
        float r = rareChance * rareMult;
        float e = exclusiveChance * exclusiveMult;
        float m = mythicalChance * mythicalMult;

        float roll = UnityEngine.Random.value * (g + c + r + e + m);

        if ((roll -= g) < 0f) return Fish.Rarity.GARBAGE;
        if ((roll -= c) < 0f) return Fish.Rarity.COMMON;
        if ((roll -= r) < 0f) return Fish.Rarity.RARE;
        if ((roll -= e) < 0f) return Fish.Rarity.EXCLUSIVE;
        return Fish.Rarity.MYTHICAL;
    }

    void ApplyBait()
    {
        _usedBaitIDs.Clear();
        for (int i = 0; i < _player.equippedBaits.Count; i++)
        {
            string id = _player.equippedBaits[i];
            if (_player.baitInventory[id] <= 0) continue;
            Bait bait = BaitRegistry.Instance.GetBaitById(id);
            if (bait == null) continue;

            _usedBaitIDs.Add(id);
            foreach (StatModifier m in bait.modifiers)
            {
                switch (m.stat)
                {
                    case BoonStat.SPAWN_TIME:
                        spawnTime = Mod(spawnTime, m);
                        break;
                    case BoonStat.SWIM_TIME:
                        swimTime = Mod(swimTime, m);
                        break;
                    case BoonStat.GARBAGE_WEIGHT:
                        garbageMult = Mod(garbageMult, m);
                        break;
                    case BoonStat.RARE_WEIGHT:
                        rareMult = Mod(rareMult, m);
                        break;
                    case BoonStat.EXCLUSIVE_WEIGHT:
                        exclusiveMult = Mod(exclusiveMult, m);
                        break;
                    case BoonStat.MYTHICAL_WEIGHT:
                        mythicalMult = Mod(mythicalMult, m);
                        break;
                    case BoonStat.SELL_VALUE:
                        sellValue = Mod(sellValue, m);
                        break;
                    case BoonStat.CATCH_MONEY:
                        catchValue = Mod(catchValue, m);
                        break;
                    default:
                        Debug.Log($"Unimplemented boon {m.stat}");
                        break;
                }
            }
            foreach (BoonEffect e in bait.effects) e.OnCast(this);
        }
    }

    void ConsumeBait()
    {
        if (_usedBaitIDs.Count <= 0) return;
        _player.ConsumeBait(_usedBaitIDs);
        _usedBaitIDs.Clear();
    }

    static float Mod(float value, StatModifier m)
    {
        return m.modifier == Modifier.MULTIPLY ? value * m.amount : value + m.amount;
    }

    void OnBobberChanged(GameObject oldBobber, GameObject newBobber)
    {
        if (newBobber != null) FishingLine.Attach(newBobber.transform);
        else FishingLine.Detach();
    }

    public override void OnStopServer()
    {
        base.OnStopServer();
        if (_bobber != null) Retract();
    }
}
