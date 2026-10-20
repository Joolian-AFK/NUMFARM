using UnityEngine;

[CreateAssetMenu(fileName = "Triangular Sequence", menuName = "Scriptable Objects/Number Sequence/Triangular")]
public class TriangularSequence : NumberSequence
{
    public override int GetNumber(int index)
    {
        int incrementedIndex = index + 1;
        return ( incrementedIndex * (incrementedIndex + 1) ) / 2;
    }
}
