using System.Collections.Generic;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("REFERENCES")]
    public PlayerInput input;
    public Transform interactionRaycastOrigin;
    public LayerMask obstructionLayer;                     // anything that obstructs view

    HashSet<Interactable> interactablesInArea = new();     // interactables in the area of interaction

    void OnTriggerEnter(Collider other)
    {
        // detect interactables in the area
        Interactable interactable = other.GetComponent<Interactable>();

        // add interactable
        if (interactable != null && interactablesInArea.Add(interactable))
        {
            // only run this if interactable was successfully added
            interactable.Highlight(true);
            if (!interactable.HasPlayerReference()) interactable.AssignPlayer(this);
        }
    }

    void OnTriggerExit(Collider other)
    {
        // detect interactables in the area
        Interactable interactable = other.GetComponent<Interactable>();

        // remove interactable
        if (interactable != null)
        {
            interactablesInArea.Remove(interactable);
            interactable.Highlight(false);
        }
    }

    // when interact is pressed, find closest valid interactable and interact with it
    void Interact()
    {
        // get closest unobstructed interactable that we can interact with
        Interactable closestInteractable = GetClosestValidInteractable();

        // interact (if this interactable exists to begin with)
        if (closestInteractable != null)
        {
            closestInteractable.Interact();
        }
    }

    // get the closest interactable to the player to interact with it
    public Interactable GetClosestValidInteractable()
    {
        Interactable closestInteractable = null;
        float closestDistance = Mathf.Infinity;

        foreach (Interactable interactable in interactablesInArea)
        {
            // first of all, does interactable allow interaction?
            if (!interactable.IsInteractionAllowed()) continue;

            // prepare raycast
            Vector3 raycastDirection = interactable.interactionPoint.position - interactionRaycastOrigin.position;
            float distance = Vector3.Distance(interactable.interactionPoint.position, interactionRaycastOrigin.position);

            // this will tell us if interactable is obstructed, in which case we skip it
            if (Physics.Raycast(interactionRaycastOrigin.position, raycastDirection, distance, obstructionLayer))
            {
                continue;
            }

            // all checks passed so store if this interactable is closer
            if (distance < closestDistance)
            {
                closestInteractable = interactable;
                closestDistance = distance;
            }
        }

        return closestInteractable;
    }

    // check if player contains interactable
    public bool Contains(Interactable interactable)
    {
        return interactablesInArea.Contains(interactable);
    }

    // trigger interaction automatically based on input
    void OnEnable() { input.InteractFired += Interact; }
    void OnDisable() { input.InteractFired -= Interact; }
}
