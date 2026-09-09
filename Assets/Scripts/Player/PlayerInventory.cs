using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public NumballManager manager;

    // Numballs the player has
    List<int> inventory = new();

    // allows for other scripts to change when inventory changes
    public Action UpdateInventory;

    // get a Numball
    public void Gain(Numball numball)
    {
        inventory.Add(numball.Number);
        UpdateInventory?.Invoke();
    }

    // remove and get last Numball grabbed
    public int PopLastNumber()
    {
        if (IsEmpty())
            return -1;

        int lastIndex = inventory.Count - 1;

        int lastNumber = inventory[lastIndex];
        inventory.RemoveAt(lastIndex);

        return lastNumber;
    }

    public bool IsEmpty() { return inventory.Count == 0; }
}
