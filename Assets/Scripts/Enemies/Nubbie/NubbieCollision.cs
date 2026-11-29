using UnityEngine;

public class NubbieCollision : MonoBehaviour
{
    [Header("REFERENCES")]
    public NubbieAgent nubbie;

    [Header("ATTRIBUTES")]
    public float hitSpeedThreshold;

    void OnCollisionEnter(Collision collision)
    {
        Numball numball = collision.gameObject.GetComponent<Numball>();

        // fast Numball will damage Nubbie
        if (numball != null && collision.relativeVelocity.magnitude > hitSpeedThreshold)
        {
            numball.Shatter();
            nubbie.HitByNumball(numball);
        }

        // collision with player = attack
        PlayerHealth player = collision.gameObject.GetComponentInParent<PlayerHealth>();

        if (player != null)
        {
            nubbie.Attack(player);
        }
    }
}
