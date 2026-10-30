using UnityEngine;

public class TerrainProp : MonoBehaviour
{
    [Header("ATTRIBUTES")]
    public Vector3 maxRandomRotation = new(15f, 360f, 15f);
    public Vector2 scaleRangeX = new(1f, 2f);
    public Vector2 scaleRangeY = new(1f, 2f);
    public Vector2 scaleRangeZ = new(1f, 2f);

    public void Randomize()
    {
        // randomize rotation
        transform.rotation = Quaternion.Euler(
            Random.Range(-maxRandomRotation.x, maxRandomRotation.x),
            Random.Range(-maxRandomRotation.y, maxRandomRotation.y),
            Random.Range(-maxRandomRotation.z, maxRandomRotation.z)
            );

        // randomize size
        transform.localScale = new(
            Chance.RandomInRange(scaleRangeX),
            Chance.RandomInRange(scaleRangeY),
            Chance.RandomInRange(scaleRangeZ)
            );
    }
}
