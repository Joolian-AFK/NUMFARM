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
    public Transform handTransform;         // follow hand when not used
    public Transform vacuumTransform;       // follow this transform when vacuuming
    public Transform aimTransform;          // follow this transform when aiming

    [Header("")]
    public Animator animator;               // to display vacuum gun animations
    public ParticleSystem dustParticles;    // to play animation while vacuuming

    [Header("")]
    public LayerMask numballLayer;          // to check if we hit a Numball;
    public LayerMask obstructionLayer;      // to check if numball is obstructed by terrain or walls

    [Header("ATTRIBUTES")]
    public float vacuumDistance = 5f;       // distance of vacuum raycast
    public float vacuumSpread = 0.1f;       // vacuum will cover this spread
    public float ejectForce = 10f;          // how fast the ball is shot out
    public float verticalForce = 2.5f;      // add a slight vertical arc to the ball's movement
    public float handAdjustSpeed = 100f;           // how fast the vacuum follows the hand when not used
    public float aimAdjustSpeed = 50f;           // how fast the vacuum adjusts into aiming position
    

    [Header("ANIMATION")]
    public float absorbAnimationDuration;   // how much time for Numball to get absorbed

    // -------------------

    // state of vacuum gun
    enum State { None, Vacuum, Aim }
    State state = State.None;

    // control variables
    Vector3 raycastDirection;

    // gun shaking
    public float frequency = 10f;
    public float amplitude = 25f;

    void Update()
    {
        switch(state)
        {
            case State.None:

                // gun follows hand
                transform.position = Vector3.Lerp(transform.position, handTransform.position, Time.deltaTime * handAdjustSpeed);
                transform.rotation = Quaternion.Lerp(transform.rotation, handTransform.rotation, Time.deltaTime * handAdjustSpeed);
                break;


            case State.Vacuum:

                // aim visually
                transform.position = Vector3.Lerp(transform.position, vacuumTransform.position, Time.deltaTime * aimAdjustSpeed);
                transform.rotation = Quaternion.Lerp(transform.rotation, vacuumTransform.rotation, Time.deltaTime * aimAdjustSpeed);

                // raycast in a randomized cone and detect Numballs
                RaycastHit hit;
                raycastDirection = playerCamera.forward + Random.onUnitSphere * vacuumSpread;
                Physics.Raycast(playerCamera.position, raycastDirection, out hit, vacuumDistance, numballLayer);

                // uncomment this to check how the cone looks occurs
                // Debug.DrawRay(playerCamera.position, (playerCamera.forward + Random.onUnitSphere * vacuumSpread) * vacuumDistance, Color.red, 0.1f);

                // checklist
                if (hit.collider == null) return;       // check if we have hit Numball
                if (IsObstructed(hit.point)) return;    // check if numball is obstructed 

                Numball numball = hit.transform.GetComponent<Numball>();
                if (!numball.Grabbable) return;         // check if Numball itself is grabbable

                // now absorb numball into our inventory
                numball.Absorb(vacuumEnd, absorbAnimationDuration);
                inventory.Gain(numball);
                break;


            case State.Aim:

                // aim visually
                transform.position = Vector3.Lerp(transform.position, aimTransform.position, Time.deltaTime * aimAdjustSpeed);
                transform.rotation = Quaternion.Lerp(transform.rotation, aimTransform.rotation, Time.deltaTime * aimAdjustSpeed);
                break;
        }
    }

    public void Aim()
    {
        if (state == State.None)
            state = State.Aim;
    }

    public void StopAim()
    {
        if (state == State.Aim)
            state = State.None;
    }

    // turn vacuum gun on
    public void StartVacuum()
    {
        state = State.Vacuum;

        // visuals
        dustParticles.Play();
        animator.SetBool("Shake", true);
    }

    // turn vacuum gun off
    public void StopVacuum()
    {
        state = State.None;

        // visuals
        dustParticles.Stop();
        animator.SetBool("Shake", false);
    }

    public void ShootNumball()
    {
        // shoot Numball
        int lastNumber = inventory.PopLastNumber();

        // check if inventory is empty
        if (lastNumber == -1)
        {
            // TODO: play some kind of error animation for feedback
            return;
        }

        // now shoot the numball
        Numball numball = numballManager.SpawnNumball(lastNumber, vacuumEnd.position, playerCamera.forward, ejectForce);
        numball.Push(Vector3.up, verticalForce);
    }

    // shoot Numball
    public void Fire()
    {
        switch (state)
        {
            case State.None:
                StartVacuum();
                break;

            case State.Aim:
                ShootNumball();
                break;
        }
    }

    public void StopFire()
    {
        switch (state)
        {
            case State.Vacuum:

                StopVacuum();
                break;
        }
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
    void OnEnable() { input.PrimaryPressed += Fire; input.PrimaryReleased += StopFire; input.SecondaryPressed += Aim; input.SecondaryReleased += StopAim; }
    void OnDisable() { input.PrimaryPressed -= Fire; input.PrimaryReleased -= StopFire; input.SecondaryPressed -= Aim; input.SecondaryReleased -= StopAim; }
}
