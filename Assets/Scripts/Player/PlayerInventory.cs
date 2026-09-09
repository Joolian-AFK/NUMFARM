using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    // get a Numball
    public void Gain(Numball numball)
    {
        Debug.Log($"GAINED: {numball.Number}");
    }
}
