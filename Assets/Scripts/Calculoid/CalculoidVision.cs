using System.Collections;
using UnityEngine;

public class CalculoidVision : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public Transform raycastOrigin;
    public LayerMask obstructionLayer;                    // anything that blocks raycasts

    [Header("ATTRIBUTES")]
    public float visionCheckInterval = 0.1f;              // interval between vision checks

    public bool IsPlayerSeen { get; private set; }
    bool playerInsideCone = false;

    public Vector3 LastKnownPlayerPosition { get; private set; }                      // always track where we have last seen the player
    Transform player;

    void Start()
    {
        player = Camera.main.transform;
    }

    void OnEnable()
    {
        StartCoroutine(VisionRoutine());
    }

    IEnumerator VisionRoutine()
    {
        WaitForSeconds wait = new(visionCheckInterval);

        // check for vision
        while(true)
        {
            yield return wait;
            yield return new WaitForFixedUpdate();  // synchronize with physics update

            if (!playerInsideCone)
            {
                IsPlayerSeen = false;
                continue;
            }

            // player is inside cone, so raycast to see if we can see them
            Vector3 direction = Camera.main.transform.position - raycastOrigin.position;
            float distance = direction.magnitude;
            direction.Normalize();

            if (Physics.Raycast(raycastOrigin.position, direction, distance, obstructionLayer))
            {
                // line of sight is blocked by a wall
                IsPlayerSeen = false;
                continue;
            }

            // all checks have passed, so player is seen
            IsPlayerSeen = true;
            LastKnownPlayerPosition = Camera.main.transform.position;
        }
    }

    public bool IsPlayerFacingAway()
    {
        return Vector3.Dot(player.forward, player.position - transform.position) > 0f;
    }

    void OnTriggerEnter(Collider other)
    {
        PlayerMovement player = other.GetComponentInParent<PlayerMovement>();
        if (player != null)
        {
            playerInsideCone = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        PlayerMovement player = other.GetComponentInParent<PlayerMovement>();
        if (player != null)
        {
            playerInsideCone = false;
        }
    }
}
