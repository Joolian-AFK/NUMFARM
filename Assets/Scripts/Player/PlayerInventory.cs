using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    // to open and close inventory
    [Header("DEPENDENCIES")]
    public PlayerInput input;

    // numballs inside the vacuum
    public List<int> Numballs { get; private set; } = new();

    // allow for UI to update when inventory changes
    public event Action Updated;
    public event Action<bool> Toggled;
    public event Action<float> Scrolled;

    // allow to inspect if inventory is open
    public bool IsOpen { get; private set; } = false;

    // get a Numball
    public void Gain(Numball numball)
    {
        Numballs.Insert(0, numball.Number);
        Updated?.Invoke();
    }

    // remove and get last Numball grabbed
    public int PopFirst()
    {
        // don't do anything if empty
        if (IsEmpty())
            return -1;

        // remove numball from list
        int firstNumber = Numballs[0];
        Numballs.RemoveAt(0);
        Updated?.Invoke();

        // finally return numball
        return firstNumber;
    }

    public void SetFirst(int index)
    {
        // get numball to move 
        int numballToMove = Numballs[index];

        // now move numball to first spot
        Numballs.RemoveAt(index);
        Numballs.Insert(0, numballToMove);
        Updated?.Invoke();
    }

    public void Sort()
    {
        Numballs.Sort();

        Updated?.Invoke();
    }

    public void SortReversed()
    {
        Numballs.Sort();
        Numballs.Reverse();

        Updated?.Invoke();
    }

    public bool IsEmpty() { return Numballs.Count == 0; }

    // control inventory
    public void Toggle()
    {
        IsOpen = !IsOpen;
        Toggled?.Invoke(IsOpen);   // UI updates automatically through this
    }

    public void Scroll(float scroll)
    {
        // scroll through inventory when it's open
        if (IsOpen)
        {
            Scrolled?.Invoke(scroll);  // UI updates based on the scroll
        }
    }

    // input to control inventory
    void OnEnable() { input.InventoryFired += Toggle; input.Scrolled += Scroll; }
    void OnDisable() { input.InventoryFired -= Toggle; input.Scrolled -= Scroll; }
}
