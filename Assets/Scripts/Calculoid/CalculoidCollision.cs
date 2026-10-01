using UnityEngine;

public class CalculoidCollision : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public CalculoidAgent calculoid;

    [Header("ATTRIBUTES")]
    public float stunSpeedThreshold = 5f;        // amount of speed for a numball to stun the Calculoid

    void OnCollisionEnter(Collision collision)
    {
        Numball numball = collision.gameObject.GetComponent<Numball>();
        
        // fast Numball will stun the Calculoid
        if (numball != null && collision.relativeVelocity.magnitude > stunSpeedThreshold)
        {
            numball.Shatter();
            calculoid.HitByNumball(numball);
        }
    }
}
