using UnityEngine;

public class NumberSequence : ScriptableObject
{
    public virtual int GetNumber(int index)
    {
        Debug.LogError("Getter called from base sequence class. You should call it from children classes instead.");
        return -1;
    }
}
