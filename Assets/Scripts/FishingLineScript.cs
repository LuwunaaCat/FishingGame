using UnityEngine;

public class FishingLineScript : MonoBehaviour
{
    [SerializeField] Transform RodTip;
    Transform _Bobber;
    LineRenderer _Line;

    void Start()
    {
        _Line = GetComponent<LineRenderer>();
        _Line.useWorldSpace = true;
        _Line.enabled = false;
    }


    void LateUpdate()
    {
        if (_Bobber == null) return;

        _Line.SetPosition(0, RodTip.position);
        _Line.SetPosition(1, _Bobber.position);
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
