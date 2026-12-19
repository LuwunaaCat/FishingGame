using UnityEngine;
using UnityEngine.InputSystem;
using Mirror;

public class PlayerMovement : NetworkBehaviour
{
    Rigidbody RB;
    float _playerHeight;
    public float playerSpeed;
    public float jumpForce;
    private bool _jumpQueued = false;
    [SerializeField] LayerMask GroundLayer;
    [SerializeField] InputActionReference PlayerMove;
    [SerializeField] InputActionReference PlayerJump;

    void Start()
    {
        _playerHeight = GetComponent<Collider>().bounds.extents.y + 0.01f;
        RB = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (!isLocalPlayer || CompendiumUI.isOpen) return;
        if (PlayerJump.action.triggered) _jumpQueued = true;
    }

    void FixedUpdate()
    {
        if (!isLocalPlayer || CompendiumUI.isOpen) return;
        Vector3 input = PlayerMove.action.ReadValue<Vector2>();

        // Forward is x input, Right is z input (Jump is y)
        Vector3 camForward = Camera.main.transform.forward;
        Vector3 camRight = Camera.main.transform.right;
        camForward.y = 0f;
        camRight.y = 0f;

        // combines input with camera position
        Vector3 moveDir = camForward * input.y + camRight * input.x;
        
        RB.linearVelocity = new Vector3(moveDir.x * playerSpeed, RB.linearVelocity.y, moveDir.z * playerSpeed);

        if (_jumpQueued && Grounded())
        {
            RB.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            _jumpQueued = false;
        }
    }

    bool Grounded() { return Physics.Raycast(transform.position, Vector3.down, _playerHeight, GroundLayer); }
}
