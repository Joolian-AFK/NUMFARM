using UnityEngine;

public class NubbieCollision : MonoBehaviour
{
    [Header("REFERENCES")]
    public NubbieAgent nubbie;

    [Header("ATTRIBUTES")]
    public float stunSpeedThreshold;

    void OnCollisionEnter(Collision collision)
    {
        Numball numball = collision.gameObject.GetComponent<Numball>();

        // fast Numball will damage Nubbie
        if (numball != null && collision.relativeVelocity.magnitude > stunSpeedThreshold)
        {
            numball.Shatter();
            nubbie.HitByNumball(numball);
        }
    }
}
