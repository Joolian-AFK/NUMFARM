using UnityEngine;

public class ForestTree : MonoBehaviour
{
    //[Header("DEPENDENCIES")]
    //public Transform trunk;
    //public Transform leaves;

    [Header("ATTRIBUTES")]
    public Vector2 scaleRange = new(1f, 2f);
    public float maxAngle = 5;

    public void RandomizeParameters()
    {
        // randomize height
        float scale = Chance.RandomInRange(scaleRange);
        transform.localScale = new(scale, scale, scale);

        // randomize rotation
        float angleX = Random.Range(-maxAngle, maxAngle);
        float angleY = Random.Range(-maxAngle, maxAngle);
        float angleZ = Random.Range(-maxAngle, maxAngle);
        transform.localRotation = Quaternion.Euler(angleX, angleY, angleZ);
    }
}
