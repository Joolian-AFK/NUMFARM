using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    // basic movement
    public Vector3 MoveInput { get; private set; }
    public Vector2 LookInput { get; private set; }
    public float ScrollInput { get; private set; }

    // additional movement
    public bool JumpInput { get; private set; }
    public bool RunInput { get; private set; }

    // actions
    public event Action FlashlightFired;
    public event Action InteractFired;
    public event Action InventoryFired;
    public event Action<float> Scrolled;

    public event Action PrimaryPressed;
    public event Action PrimaryReleased;

    public event Action SecondaryPressed;
    public event Action SecondaryReleased;

    // killing specific input
    public bool killLook = false;
    public bool killPrimaryFire = false;
    public bool killSecondaryFire = false;

    public void OnMove(InputAction.CallbackContext context)
    {
        // WASD / left stick input
        Vector3 input = context.ReadValue<Vector2>();
        MoveInput = new Vector3(input.x, 0f, input.y);
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        if (killLook) return;

        // mouse / right stick input
        LookInput = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        // request jump
        if (context.started) JumpInput = true;
        else if (context.canceled) JumpInput = false;
    }

    public void OnRun(InputAction.CallbackContext context)
    {
        // request run
        if (context.started) RunInput = true;
        else if (context.canceled) RunInput = false;
    }

    public void OnFlashlight(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            FlashlightFired?.Invoke();
        }
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            InteractFired?.Invoke();
        }
    }

    public void OnInventory(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            InventoryFired?.Invoke();
        }
    }

    public void OnScroll(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            float scrollAmount = context.ReadValue<Vector2>().y;
            if (scrollAmount == 0f) return;

            Scrolled?.Invoke(scrollAmount);
        }
    }

    public void OnPrimaryFire(InputAction.CallbackContext context)
    {
        if (killPrimaryFire) return;

        // press to use vacuum, release to stop
        if (context.started)
            PrimaryPressed?.Invoke();

        else if (context.canceled)
            PrimaryReleased?.Invoke();
    }

    public void OnSecondaryFire(InputAction.CallbackContext context)
    {
        if (killSecondaryFire) return;

        // press to use vacuum, release to stop
        if (context.started)
            SecondaryPressed?.Invoke();

        else if (context.canceled)
            SecondaryReleased?.Invoke();
    }
}
