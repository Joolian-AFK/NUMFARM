using UnityEngine;

public static class Coin
{
    public static bool Flip()
    {
        return Random.value > 0.5f;
    }
}
