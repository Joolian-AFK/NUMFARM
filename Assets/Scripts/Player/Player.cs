using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public Rigidbody playerBody;            // to move the player
    public Transform playerCamera;          // camera is separate and must be moved manually
    public Transform playerViewpoint;       // camera follows this viewpoint

    [Header("ATTRIBUTES")]
    public float speed = 10f;               // max speed of player
    public float acceleration = 25f;        // how quickly we reach max speed
    public float cameraDamp = 10f;          // adjust smoothness of camera rotation
    public float lookSensitivity = 50f;     // how much camera rotates

    // helper variables
    Vector3 moveInput = Vector3.zero;
    Vector2 lookInput = Vector2.zero;
    float yaw = 0f;
    float pitch = 0f;

    void Start()
    {
        // hide cursor when controlling player
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // store mouse movement
        yaw += lookInput.x * lookSensitivity * Time.deltaTime;
        pitch -= lookInput.y * lookSensitivity * Time.deltaTime;
        pitch = Mathf.Clamp(pitch, -90f, 90f);

        // rotate view vertically
        playerViewpoint.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    void LateUpdate()
    {
        // follow eyes of player
        playerCamera.position = playerViewpoint.position;
        playerCamera.rotation = Quaternion.Lerp(playerCamera.rotation, playerViewpoint.rotation, Time.deltaTime * cameraDamp);
    }

    void FixedUpdate()
    {
        // rotate horizontally based on mouse
        playerBody.MoveRotation(Quaternion.Euler(0f, yaw, 0f));

        // direction changes based on where the player is facing
        Vector3 moveDirection = transform.TransformDirection(moveInput);

        // calculate velocity to reach (without interfering with gravity)
        Vector3 targetVelocity = new(
            moveDirection.x * speed,
            playerBody.linearVelocity.y,
            moveDirection.z * speed
        );

        // reach velocity overtime
        playerBody.linearVelocity = Vector3.MoveTowards(playerBody.linearVelocity, targetVelocity, Time.fixedDeltaTime * acceleration);
    }

    // --- INPUT ---

    public void OnMove(InputValue value)
    {
        // store WASD / left stick input
        moveInput.x = value.Get<Vector2>().x;
        moveInput.z = value.Get<Vector2>().y;
        moveInput.Normalize();
    }

    public void OnLook(InputValue value)
    {
        // store mouse / right stick input
        lookInput = value.Get<Vector2>();
    }
}
