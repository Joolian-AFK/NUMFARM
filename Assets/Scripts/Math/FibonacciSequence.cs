using UnityEngine;

[CreateAssetMenu(fileName = "Fibonacci Sequence", menuName = "Scriptable Objects/Number Sequence/Fibonacci")]
public class FibonacciSequence : NumberSequence
{
    public int firstNumber;
    public int secondNumber;

    public override int GetNumber(int index)
    {
        // first two number edge cases
        if (index == 0) return firstNumber;
        if (index == 1) return secondNumber; 

        // anything else can be derived from previous two numbers summed up
        return GetNumber(index - 2) + GetNumber(index - 1);
    }
}
