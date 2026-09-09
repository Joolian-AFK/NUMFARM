using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public class NumballData
    {
        public int number;
        public Color color;
    }

    // Numballs the player has
    List<NumballData> inventory;

    // allows for other scripts to change when inventory changes
    public Action UpdateInventory;

    // get a Numball
    public void Gain(Numball numball)
    {
        NumballData numballData = new();
        numballData.number = numball.Number;
        numballData.color = numball.GetColor();

        inventory.Add(numballData);
        UpdateInventory?.Invoke();
    }

    // remove and get last Numball grabbed
    public NumballData PopLast()
    {
        int lastIndex = inventory.Count - 1;

        NumballData lastNumball = inventory[lastIndex];
        inventory.RemoveAt(lastIndex);

        return lastNumball;
    }
}
