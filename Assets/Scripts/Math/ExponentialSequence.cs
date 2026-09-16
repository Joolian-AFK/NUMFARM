using UnityEngine;

[CreateAssetMenu(fileName = "Exponential Sequence", menuName = "Scriptable Objects/Number Sequence/Exponential")]
public class ExponentialSequence : NumberSequence
{
    public int startNumber;     // where the sequence starts
    public int multiplier;      // multiply last value by this amount to get next number in sequence

    public override int GetNumber(int index)
    {
        return startNumber * (int) Mathf.Pow(multiplier, index);
    }
}
