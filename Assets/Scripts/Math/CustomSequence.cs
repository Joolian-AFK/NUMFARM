using UnityEngine;

[CreateAssetMenu(fileName = "Custom Sequence", menuName = "Scriptable Objects/Number Sequence/Custom")]
public class CustomSequence : NumberSequence
{
    public int[] sequence;

    public override int GetNumber(int index)
    {
        if (index < sequence.Length)
            return sequence[index];     // index within sequence length
        else
            return sequence[^1];        // return last number in the sequence if upgrades exceed the limit
    }
}
