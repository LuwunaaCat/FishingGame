using UnityEngine;
using UnityEngine.InputSystem;
using Mirror;
using FMODUnity;

public class CameraLook : NetworkBehaviour
{
    [SerializeField] Camera cam;
    public float sensitivity;
    [SerializeField] StudioListener listener;
    public Transform playerBody;
    float xRotation = 0f;

    public override void OnStartLocalPlayer()
    {
        cam.enabled = true;
        enabled = true;
        listener.enabled = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (!isLocalPlayer || !PlayerManager.Local.cursorLocked || Mouse.current == null) return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        float mouseX = mouseDelta.x * sensitivity;
        float mouseY = mouseDelta.y * sensitivity;
        xRotation = Mathf.Clamp(xRotation - mouseY, -90f, 90f);
        transform.localRotation = Quaternion.Euler(xRotation, 0, 0);
        playerBody.Rotate(Vector3.up * mouseX);
    }
}
