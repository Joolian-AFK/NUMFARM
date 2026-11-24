using System.Collections.Generic;
using UnityEngine;

public class EnemyInventory : MonoBehaviour
{
    public List<int> Numballs { get; private set; } = new();
    
    public void Gain(Numball numball)
    {
        Numballs.Add(numball.Number);
    }

    public int PopLastIn()
    {
        int numball = Numballs[0];
        Numballs.RemoveAt(0);
        return numball;
    }

    public int[] PopAll()
    {
        int[] numballs = Numballs.ToArray();
        Numballs.Clear();
        return numballs;
    }

    public bool IsEmpty()
    {
        return Numballs.Count == 0;
    }
}
