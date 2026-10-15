using UnityEngine;

public static class Chance
{
    public static bool FlipCoin()
    {
        return Random.value < 0.5f;
    }

    public static bool Roll(float chance)
    {
        return Random.value < chance;
    }
}
