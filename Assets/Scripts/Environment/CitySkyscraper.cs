using UnityEngine;

public class CitySkyscraper : MonoBehaviour
{
    [Header("ATTRIBUTES")]
    public float[] heights = { 1f, 1.5f, 2.0f };

    public void Initialize()
    {
        // apply random height on Skyscraper
        float randomHeight = heights[Random.Range(0, heights.Length)];
        transform.localScale = new (transform.localScale.x, randomHeight, transform.localScale.z);
    }
}
