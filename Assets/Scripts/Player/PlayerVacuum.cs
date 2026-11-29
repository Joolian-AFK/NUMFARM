using UnityEngine;

public class PlayerVacuum : MonoBehaviour
{
    [Header("REFERENCES")]
    public PlayerInput input;                   // to detect input
    public Transform playerCamera;              // for raycast purposes
    public PlayerInventory inventory;           // to store Numballs vacuumed
    NumballManager numballManager;              // to shoot numballs

    [Header("")]
    public Transform handTransform;             // follow hand when not used
    public Transform vacuumTransform;           // follow this transform when vacuuming
    public Transform aimTransform;              // follow this transform when aiming

    [Header("")]
    public Animator animator;                   // to display vacuum gun animations
    public ParticleSystem vacuumParticles;      // to play animation while vacuuming
    public ParticleSystem shotParticles;        // to play shot animation
    public Transform vacuumEnd;                 // to visually absorb the Numball

    [Header("")]
    public LayerMask numballLayer;              // to check if we hit a Numball;
    public LayerMask obstructionLayer;          // to check if numball is obstructed by terrain or walls

    [Header("ATTRIBUTES")]
    public float vacuumDistance = 15f;          // distance of vacuum raycast
    public float vacuumSpread = 0.125f;         // vacuum will cover this spread
    public float ejectForce = 50f;              // how fast the ball is shot out
    public float verticalForce = 2.5f;          // add a slight vertical arc to the ball's movement
    public float initialFireDelay = 0.5f;       // fire rate between shooting multiple balls
    public float lessFireDelayPerShot = 0.05f;  // fire rate increases per shot
    public float minimumFireDelay = 0.1f;       // how much fire rate can increase

    [Header("ANIMATION")]
    public float handAdjustSpeed = 30f;         // how fast the vacuum follows the hand when not used
    public float vacuumAdjustSpeed = 15f;       // how fast the vacuum adjusts to vacuum position
    public float aimAdjustSpeed = 30f;          // how fast the vacuum adjusts into aiming position
    public float absorbAnimationDuration;       // how much time for Numball to get absorbed
    public int numShotParticles = 6;            // number of particles emitted for each shot

    // -------------------

    // state of vacuum gun
    enum State { None, Vacuum, Aim }
    State state = State.None;

    // control variables
    Vector3 raycastDirection;
    float currentFireDelay;
    bool shooting = false;
    float shotTimer;

    void Start()
    {
        // get global dependencies
        numballManager = FindAnyObjectByType<NumballManager>();
    }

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
                transform.position = Vector3.Lerp(transform.position, vacuumTransform.position, Time.deltaTime * vacuumAdjustSpeed);
                transform.rotation = Quaternion.Lerp(transform.rotation, vacuumTransform.rotation, Time.deltaTime * vacuumAdjustSpeed);

                // raycast in a randomized cone and detect Numballs
                RaycastHit hit;
                raycastDirection = (playerCamera.forward + Random.onUnitSphere * vacuumSpread).normalized;
                Physics.Raycast(playerCamera.position, raycastDirection, out hit, vacuumDistance, numballLayer);

                // uncomment this to check how the cone looks occurs
                Debug.DrawRay(playerCamera.position, raycastDirection * vacuumDistance, Color.red, 0.1f);

                // checklist
                if (hit.collider == null) return;       // check if we have hit Numball
                if (IsObstructed(hit.point)) return;    // check if numball is obstructed 

                Numball numball = hit.transform.GetComponent<Numball>();
                if (!numball.Absorbable) return;         // check if Numball itself is grabbable

                // now absorb numball into our inventory
                numball.Absorb(vacuumEnd, absorbAnimationDuration);
                inventory.Gain(numball);
                break;


            case State.Aim:

                // aim visually
                transform.position = Vector3.Lerp(transform.position, aimTransform.position, Time.deltaTime * aimAdjustSpeed);
                transform.rotation = Quaternion.Lerp(transform.rotation, aimTransform.rotation, Time.deltaTime * aimAdjustSpeed);

                if (shooting)
                {
                    if (shotTimer <= 0f)
                    {
                        // shoot
                        ShootNumball();
                        
                        // increase fire rate
                        currentFireDelay -= lessFireDelayPerShot;
                        if (currentFireDelay < minimumFireDelay) 
                            currentFireDelay = minimumFireDelay;
                        
                        // put shot on timer
                        shotTimer = currentFireDelay;
                    }

                    else
                    {
                        shotTimer -= Time.deltaTime;
                    }
                }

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
        vacuumParticles.Play();
        animator.SetBool("Shake", true);
    }

    // turn vacuum gun off
    public void StopVacuum()
    {
        state = State.None;

        // visuals
        vacuumParticles.Stop();
        animator.SetBool("Shake", false);
    }

    public void ShootNumball()
    {
        // shoot Numball
        int lastNumber = inventory.PopFirst();

        // check if inventory is empty
        if (lastNumber == -1)
        {
            // TODO: play some kind of error animation for feedback
            return;
        }

        // now shoot the numball
        Numball numball = numballManager.SpawnNumball(lastNumber, vacuumEnd.position, playerCamera.forward, ejectForce);
        numball.Push(Vector3.up, verticalForce);

        // recoil and particles
        animator.SetTrigger("Recoil");
        shotParticles.Emit(numShotParticles);
    }

    public void StartShooting()
    {
        shotTimer = 0f;
        currentFireDelay = initialFireDelay;
        shooting = true;
    }

    public void StopShooting()
    {
        shooting = false;
    }

    // shoot Numball
    public void Fire()
    {
        // do not allow firing if inventory is open
        if (inventory.IsOpen) return;

        switch (state)
        {
            case State.None:

                StartVacuum();
                break;

            case State.Aim:

                StartShooting();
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

        // needed to reset shooting otherwise gun automatically shoots while aiming
        StopShooting();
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

    // return when vacuum is being used
    public bool InUse()
    {
        return state != State.None;
    }

    // subscribe to firing inputs
    void OnEnable() { input.PrimaryPressed += Fire; input.PrimaryReleased += StopFire; input.SecondaryPressed += Aim; input.SecondaryReleased += StopAim; }
    void OnDisable() { input.PrimaryPressed -= Fire; input.PrimaryReleased -= StopFire; input.SecondaryPressed -= Aim; input.SecondaryReleased -= StopAim; }
}
