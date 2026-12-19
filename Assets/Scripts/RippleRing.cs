using UnityEngine;

public class RippleRing : MonoBehaviour
{
    [SerializeField] float duration = 1.5f;
    public bool loop; // true for fishing spots
    static readonly int ProgressID = Shader.PropertyToID("_Progress");
    Renderer _renderer;
    MaterialPropertyBlock _block;
    float _startTime;

    void Awake()
    {
        _renderer = GetComponent<Renderer>();
        _block = new MaterialPropertyBlock();
    }

    void OnEnable()
    {
        _startTime = Time.time;
    }

    void Update()
    {
        float t = (Time.time - _startTime) / duration;
        if (t >= 1f)
        {
            if (!loop) // if its not a fishing spot (just a splash)
            {
                Destroy(gameObject);
                return;
            }

            _startTime = Time.time;
        }
        _renderer.GetPropertyBlock(_block);
        _block.SetFloat(ProgressID, t);
        _renderer.SetPropertyBlock(_block);
    }
}
