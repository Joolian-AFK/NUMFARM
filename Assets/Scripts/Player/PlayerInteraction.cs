using System.Collections.Generic;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public PlayerInput input;
    public Transform interactionRaycastOrigin;
    public LayerMask obstructionLayer;                  // anything that obstructs view

    List<Interactable> interactablesInArea = new();     // interactables in the area of interaction

    void OnTriggerEnter(Collider other)
    {
        // detect interactables in the area
        Interactable interactable = other.GetComponent<Interactable>();

        // add interactable
        if (interactable != null && !interactablesInArea.Contains(interactable))
        {
            interactablesInArea.Add(interactable);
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
        // get unobstructed interactables  ->  find closest one  ->  that's the one we interact with
        Interactable closestInteractable =
            GetClosestInteractable
            (
                GetValidInteractables
                (
                    interactablesInArea
                )
            );

        // interact (if this interactable exists)
        if (closestInteractable != null)
        {
            closestInteractable.Interact();
        }
    }

    public List<Interactable> GetValidInteractables(List<Interactable> interactables)
    {
        List<Interactable> validInteractables = new();

        foreach (Interactable interactable in interactables)
        {
            // first of all, does interactable allow interaction?
            if (!interactable.IsInteractionAllowed()) continue;

            // raycast data
            Vector3 raycastDirection = interactable.interactionPoint.position - interactionRaycastOrigin.position;
            float distance = Vector3.Distance(interactable.interactionPoint.position, interactionRaycastOrigin.position);

            // check if raycast hits anything that obstructs the interactable
            if (!Physics.Raycast(interactionRaycastOrigin.position, raycastDirection, distance, obstructionLayer))
            {
                // raycast didn't hit anything, therefore interactable is NOT obstructed!!
                validInteractables.Add(interactable);
            }
        }

        return validInteractables;
    }

    // get the closest interactable to the player to interact with it
    public Interactable GetClosestInteractable(List<Interactable> interactables)
    {
        Interactable closestInteractable = null;
        float closestDistance = Mathf.Infinity;

        foreach (Interactable interactable in interactables)
        {
            // get distance between player and interactable
            float playerDistance = Vector3.Distance(interactable.interactionPoint.position, interactionRaycastOrigin.position);

            // gradually check to find closest interactable
            if (closestDistance > playerDistance)
            {
                closestInteractable = interactable;
                closestDistance = playerDistance;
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
