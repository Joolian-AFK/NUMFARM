using UnityEngine;

public class PlayerVacuum : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public PlayerInput input;
    public Transform playerCamera;          // for raycast purposes
    public Transform vacuumEnd;             // to visually absorb the Numball
    public PlayerInventory inventory;       // to store Numballs vacuumed
    [Header("")]
    public PlayerAnimator animator;         // to display vacuum gun animations
    public ParticleSystem dustParticles;    // to play animation while vacuuming
    [Header("")]
    public LayerMask numballLayer;      // to check if we hit a Numball;
    public LayerMask obstructionLayer;  // to check if numball is obstructed by terrain or walls

    [Header("ATTRIBUTES")]
    public float vacuumDistance;            // distance of vacuum raycast

    [Header("ANIMATION")]
    public float absorbAnimationDuration;   // how much time for Numball to get absorbed

    // control variables
    bool on = false;

    void Update()
    {
        if (!on) return;

        // while gun is on, raycast and detect Numballs
        RaycastHit hit;
        Physics.Raycast(playerCamera.position, playerCamera.forward, out hit, vacuumDistance, numballLayer);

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
        Debug.Log("ON");
        on = true;
        dustParticles.Play();
    }

    // turn vacuum gun off
    public void Off()
    {
        Debug.Log("OFF");
        on = false;
        dustParticles.Stop();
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

    // INPUT SUBSCRIPTION
    void OnEnable() { input.VacuumFired += On; input.VacuumReleased += Off; }
    void OnDisable() { input.VacuumFired -= On; input.VacuumReleased -= Off; }
}
