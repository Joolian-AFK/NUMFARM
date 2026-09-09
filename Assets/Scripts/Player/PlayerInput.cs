using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    // basic movement
    public Vector3 MoveInput { get; private set; }
    public Vector2 LookInput { get; private set; }

    // additional movement
    public bool JumpInput { get; private set; }
    public bool RunInput { get; private set; }

    // actions
    public event Action FlashlightFired;
    public event Action VacuumFired;
    public event Action VacuumReleased;
    public event Action InteractFired;

    public void OnMove(InputAction.CallbackContext context)
    {
        // WASD / left stick input
        Vector3 input = context.ReadValue<Vector2>();
        MoveInput = new Vector3(input.x, 0f, input.y);
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        // mouse / right stick input
        LookInput = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        // request jump
        if (context.started) JumpInput = true;
        else if (context.canceled) JumpInput = false;
    }

    public void OnFlashlight(InputAction.CallbackContext context)
    {
        FlashlightFired?.Invoke();
    }

    public void OnVacuum(InputAction.CallbackContext context)
    {
        // press to use vacuum, release to stop
        if (context.started)
            VacuumFired?.Invoke();

        else if (context.canceled) 
            VacuumReleased?.Invoke();
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        InteractFired?.Invoke();
    }
}
