using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    // numballs inside the vacuum
    public List<int> Numballs { get; private set; } = new();

    // allow for UI to update when inventory changes
    public event Action InventoryUpdated;

    // get a Numball
    public void Gain(Numball numball)
    {
        Numballs.Insert(0, numball.Number);
        InventoryUpdated?.Invoke();
    }

    //// remove and get last Numball grabbed
    //public int PopLast()
    //{
    //    // don't do anything if empty
    //    if (IsEmpty())
    //        return -1;

    //    // remove numball from list
    //    int lastIndex = Numballs.Count - 1;
    //    int lastNumber = Numballs[lastIndex];
    //    Numballs.RemoveAt(lastIndex);
    //    InventoryUpdated?.Invoke();

    //    // finally return numball
    //    return lastNumber;
    //}

    // remove and get last Numball grabbed
    public int PopFirst()
    {
        // don't do anything if empty
        if (IsEmpty())
            return -1;

        // remove numball from list
        int firstNumber = Numballs[0];
        Numballs.RemoveAt(0);
        InventoryUpdated?.Invoke();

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
        InventoryUpdated?.Invoke();
    }

    public void Sort()
    {
        Numballs.Sort();

        InventoryUpdated?.Invoke();
    }

    public void SortReversed()
    {
        Numballs.Sort();
        Numballs.Reverse();

        InventoryUpdated?.Invoke();
    }

    public bool IsEmpty() { return Numballs.Count == 0; }
}
