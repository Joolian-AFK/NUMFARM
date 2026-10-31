using System.Collections.Generic;
using UnityEngine;

public class CalculoidInventory : MonoBehaviour
{
    public List<int> numballs = new();
    
    public void Gain(Numball numball)
    {
        Debug.Log("Gained Numball");
        numballs.Add(numball.Number);
    }

    public int PopLastIn()
    {
        int numball = numballs[0];
        numballs.RemoveAt(0);
        return numball;
    }

    public bool IsEmpty()
    {
        return numballs.Count == 0;
    }
}
