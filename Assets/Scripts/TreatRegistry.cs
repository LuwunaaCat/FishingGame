using System.Collections.Generic;
using UnityEngine;

public class TreatRegistry : MonoBehaviour
{
    public static TreatRegistry Instance;
    [SerializeField] List<Treat> allTreats = new();
    public readonly Dictionary<string, Treat> _byId = new();
    void Awake()
    {
        Instance = this;

        foreach(Treat t in allTreats)
        {
            if (!_byId.TryAdd(t.id, t))
                Debug.Log($"A treat with id {t.id} already exists: {_byId[t.id].displayName}");
        }
    }

    public Treat GetTreatById(string id) => _byId.TryGetValue(id, out Treat value) ? value : null;
}