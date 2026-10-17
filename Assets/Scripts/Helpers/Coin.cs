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

    public static float RandomInRange(Vector2 range)
    {
        return Random.Range(range.x, range.y);
    }

    public static int RandomInRange(Vector2Int range)
    {
        return Random.Range(range.x, range.y + 1);
    }
}
