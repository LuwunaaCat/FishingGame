using UnityEngine;

public class ShadowFish : MonoBehaviour
{
    Vector3 _startPos;
    Vector3 _endPos;
    float _startTime;
    float _arriveAt;

    public void Initialize(Vector3 startPos, Vector3 endPos, float arriveAt)
    {
        // keep the movement flat on the water surface
        startPos.y = endPos.y;

        _startPos = startPos;
        _endPos = endPos;
        _startTime = Time.time;
        _arriveAt = arriveAt;

        transform.position = startPos;

        // face the bobber
        Vector3 dir = endPos - startPos;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.0001f)
            transform.rotation = Quaternion.LookRotation(dir);
    }

    void Update()
    {
        float t = Mathf.InverseLerp(_startTime, _arriveAt, Time.time); // clamped 0 to 1
        transform.position = Vector3.Lerp(_startPos, _endPos, t);
    }
}