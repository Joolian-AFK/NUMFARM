using UnityEngine;

[CreateAssetMenu(fileName = "Linear Sequence", menuName = "Scriptable Objects/Number Sequence/Linear")]
public class LinearSequence : NumberSequence
{
    public int startNumber;     // where the sequence starts
    public int increment;       // how much it increments per index

    public override int GetNumber(int index)
    {
        return startNumber + index * increment;
    }
}
