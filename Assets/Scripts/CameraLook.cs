using UnityEngine;
using UnityEngine.InputSystem;
using Mirror;

public class CameraLook : NetworkBehaviour
{
    [SerializeField] Camera cam;
    [SerializeField] AudioListener listener;
    public float sensitivity;
    public Transform playerBody;
    float xRotation = 0f;

    public override void OnStartLocalPlayer()
    {
        cam.enabled = true;
        listener.enabled = true;
        enabled = true;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if (!isLocalPlayer || !PlayerManager.Local.cursorLocked) return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        float mouseX = mouseDelta.x * sensitivity * Time.deltaTime;
        float mouseY = mouseDelta.y * sensitivity * Time.deltaTime;
        xRotation = Mathf.Clamp(xRotation - mouseY, -90f, 90f);
        transform.localRotation = Quaternion.Euler(xRotation, 0, 0);
        playerBody.Rotate(Vector3.up * mouseX);
    }
}
