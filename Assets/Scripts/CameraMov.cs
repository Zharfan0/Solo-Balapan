using UnityEngine;
using UnityEngine.InputSystem;

public class CameraMov : MonoBehaviour
{
    [Header("Target")]
    private Transform player;

    [Header("Mouse Settings")]
    public float sensitivity = 25f;
    public float minY = -30f;
    public float maxY = 70f;

    [Header("TPS Offset")]
    private Vector3 offset = new Vector3(0f, 2.5f, -6f);

    [Header("Smooth")]
    private float followSpeed = 25f;

    private float xRotation = 0f;
    private float yRotation = 0f;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
            player = playerObj.transform;
        else
            Debug.LogError("Player dengan tag 'Player' tidak ditemukan!");

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (player == null) return;

        // INPUT MOUSE
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        float mouseX = mouseDelta.x * sensitivity * Time.deltaTime;
        float mouseY = mouseDelta.y * sensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, minY, maxY);

        yRotation += mouseX;

        // ROTASI KAMERA
        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0f);

        // ROTASI PLAYER (KIRI - KANAN)
        player.rotation = Quaternion.Euler(0f, yRotation, 0f);
    }

    void LateUpdate()
    {
        if (player == null) return;

        // POSISI KAMERA TPS
        Vector3 desiredPosition = player.position + transform.rotation * offset;

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            followSpeed * Time.deltaTime
        );
    }
}
