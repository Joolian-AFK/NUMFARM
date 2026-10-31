using UnityEngine;

public class CalculoidVacuum : MonoBehaviour
{
    [Header("REFERENCES")]
    public NumballDetector detector;
    public CalculoidInventory inventory;
    public Transform raycastOrigin;
    public LayerMask obstructionLayer;
    public LayerMask numballLayer;
    NumballManager numballManager;

    [Header("ATTRIBUTES")]
    public float vacuumDistance = 15f;              // distance of vacuum raycast
    public float vacuumSpread = 0.5f;              // vacuum will cover this spread
    public float ejectForce = 50f;                  // how fast the ball is shot out
    public float verticalForce = 2.5f;              // add a slight vertical arc to the ball's movement
    public float absorbAnimationDuration = 0.5f;

    // state of vacuum gun
    public bool IsAbsorbing { get; private set; } = false;

    // control variables
    Vector3 raycastDirection;

    void Start()
    {
        // get global dependencies
        numballManager = FindAnyObjectByType<NumballManager>();
    }

    void Update()
    {
        if (IsAbsorbing)
        {
            // raycast in a randomized cone and detect Numballs
            RaycastHit hit;
            raycastDirection = raycastOrigin.forward + Random.onUnitSphere * vacuumSpread;
            Physics.Raycast(raycastOrigin.position, raycastDirection, out hit, vacuumDistance, numballLayer);

            // uncomment this to check how the cone looks occurs
            Debug.DrawRay(raycastOrigin.position, (raycastOrigin.forward + Random.onUnitSphere * vacuumSpread) * vacuumDistance, Color.red, 0.1f);

            // checklist
            if (hit.collider == null) return;       // check if we have hit Numball
            if (IsObstructed(hit.point)) return;    // check if numball is obstructed 

            Numball numball = hit.transform.GetComponent<Numball>();
            if (!numball.Absorbable) return;         // check if Numball itself is grabbable

            // now absorb numball into our inventory
            numball.Absorb(raycastOrigin, absorbAnimationDuration);
            inventory.Gain(numball);
            detector.RemoveNumball(numball);
        }
    }

    public void StartVacuum()
    {
        IsAbsorbing = true;
    }

    public void StopVacuum()
    {
        IsAbsorbing = false;
    }

    public void Shoot()
    {
        if (inventory.IsEmpty()) return;

        int numball = inventory.PopLastIn();
        numballManager.SpawnNumball(numball, raycastOrigin.position, raycastOrigin.forward, ejectForce);
    }

    // check if a point is obstructed from view or not
    bool IsObstructed(Vector3 point)
    {
        // get direction towards point
        Vector3 directionToPoint = point - raycastOrigin.position;
        float distance = directionToPoint.magnitude;
        directionToPoint.Normalize();

        // if raycast hits obstruction, then we are obstructed
        return Physics.Raycast(raycastOrigin.position, directionToPoint, distance, obstructionLayer);
    }
}
