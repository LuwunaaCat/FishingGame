using UnityEngine;
using Mirror;

public class ShadowFish : NetworkBehaviour
{
    [SyncVar] Vector3 _startPos;
    [SyncVar] Vector3 _endPos;
    [SyncVar] float _startTime;
    [SyncVar] float _arriveTime;

    [Server]
    public void Initialize(Vector3 startPos, Vector3 endPos, float swimDuration)
    {
        // keep the movement flat on the water surface
        startPos.y = endPos.y;

        _startPos = startPos;
        _endPos = endPos;
        _startTime = (float)NetworkTime.time;
        _arriveTime = _startTime + swimDuration;

        transform.position = startPos;

        // face the bobber
        Vector3 dir = endPos - startPos;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.0001f)
            transform.rotation = Quaternion.LookRotation(dir);
    }

    void Update()
    {
        if (_arriveTime <= _startTime) return;
        float t = Mathf.InverseLerp(_startTime, _arriveTime, (float)NetworkTime.time);
        transform.position = Vector3.Lerp(_startPos, _endPos, t);
    }
}