using UnityEngine;

public class FishingLineScript : MonoBehaviour
{
    [SerializeField] Transform RodTip;
    Transform _Bobber;
    LineRenderer _Line;
    public int numSegments = 20;

    void Start()
    {
        _Line = GetComponent<LineRenderer>();
        _Line.useWorldSpace = true;
        _Line.enabled = false;
        // _Line.positionCount = numSegments;
    }


    void LateUpdate()
    {
        if (_Bobber == null) return;

        _Line.SetPosition(0, RodTip.position);
        _Line.SetPosition(1, _Bobber.position);
        // for (int i = 0; i < numSegments; i++)
        // {
        //     float t = i / numSegments;
        //     Vector3 point = Vector3.Lerp(RodTip.position, _Bobber.position, t);
        //     _Line.SetPosition(i, point);
        // }
    }

    public void Attach(Transform Bobber)
    {
        _Bobber = Bobber;
        _Line.enabled = true;
    }

    public void Detach()
    {
        _Bobber = null;
        _Line.enabled = false;
    }
}
