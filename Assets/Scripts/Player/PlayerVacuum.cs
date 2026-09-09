using UnityEngine;

public class PlayerVacuum : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public NumballManager numballManager;   // to shoot numballs
    public PlayerInput input;               // to detect input
    public Transform playerCamera;          // for raycast purposes
    public Transform vacuumEnd;             // to visually absorb the Numball
    public PlayerInventory inventory;       // to store Numballs vacuumed

    [Header("")]
    public PlayerAnimator animator;         // to display vacuum gun animations
    public ParticleSystem dustParticles;    // to play animation while vacuuming

    [Header("")]
    public LayerMask numballLayer;          // to check if we hit a Numball;
    public LayerMask obstructionLayer;      // to check if numball is obstructed by terrain or walls

    [Header("ATTRIBUTES")]
    public float vacuumDistance = 5f;       // distance of vacuum raycast
    public float vacuumSpread = 0.1f;       // vacuum will cover this spread
    public float ejectForce = 10f;          // how fast the ball is shot out
    public float verticalForce = 2.5f;      // add a slight vertical arc to the ball's movement

    [Header("ANIMATION")]
    public float absorbAnimationDuration;   // how much time for Numball to get absorbed

    // control variables
    bool on = false;
    Vector3 raycastDirection;

    void Update()
    {
        if (!on) return;

        // while gun is on, raycast in a randomized cone and detect Numballs
        RaycastHit hit;
        raycastDirection = playerCamera.forward + Random.onUnitSphere * vacuumSpread;
        Physics.Raycast(playerCamera.position, raycastDirection, out hit, vacuumDistance, numballLayer);

        // uncomment this to check how the cone looks occurs
        Debug.DrawRay(playerCamera.position, (playerCamera.forward + Random.onUnitSphere * vacuumSpread) * vacuumDistance, Color.red, 0.1f);

        // checklist
        if (hit.collider == null) return;       // check if we have hit Numball
        if (IsObstructed(hit.point)) return;    // check if numball is obstructed 
        
        Numball numball = hit.transform.GetComponent<Numball>();
        if (!numball.Grabbable) return;         // check if Numball itself is grabbable

        // absorb numball into our inventory
        numball.Absorb(vacuumEnd, absorbAnimationDuration);
        inventory.Gain(numball);
    }

    // turn vacuum gun on
    public void On()
    {
        on = true;
        dustParticles.Play();
    }

    // turn vacuum gun off
    public void Off()
    {
        on = false;
        dustParticles.Stop();
    }

    // shoot Numball
    public void Shoot()
    {
        int lastNumber = inventory.PopLastNumber();

        // check if inventory is empty
        if (lastNumber == -1)
        {
            // TODO: play some kind of error animation for feedback
            return;
        }

        Numball numball = numballManager.SpawnNumball(lastNumber, vacuumEnd.position, playerCamera.forward, ejectForce);
        numball.Push(Vector3.up, verticalForce);
    }

    // check if a point is obstructed from view or not
    bool IsObstructed(Vector3 point)
    {
        // get direction towards point
        Vector3 directionToPoint = point - playerCamera.position;
        float distance = directionToPoint.magnitude;
        directionToPoint.Normalize();

        // if raycast hits obstruction, then we are obstructed
        return Physics.Raycast(playerCamera.position, directionToPoint, distance, obstructionLayer);
    }

    // subscribe to firing inputs
    void OnEnable() { input.PrimaryPressed += On; input.PrimaryReleased += Off; input.SecondaryPressed += Shoot; }
    void OnDisable() { input.PrimaryPressed -= On; input.PrimaryReleased -= Off; input.SecondaryPressed -= Shoot; }
}
