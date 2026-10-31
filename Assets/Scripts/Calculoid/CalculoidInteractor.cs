using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CalculoidInteractor : MonoBehaviour
{
    [Header("REFERENCES")]
    public CalculoidAgent calculoid;
    public Transform interactionOrigin;
    public LayerMask obstructionLayer;

    [Header("ATTRIBUTES")]
    public float interactAttemptDelay = 2f;       // interact attempts occur after each delay

    HashSet<Interactable> interactablesInRange = new();

    void OnEnable()
    {
        StartCoroutine(InteractionRoutine());
    }

    // gather nearby interactables
    void OnTriggerEnter(Collider other)
    {
        Interactable interactable = other.GetComponent<Interactable>();

        if (interactable != null) interactablesInRange.Add(interactable);
    }

    void OnTriggerExit(Collider other)
    {
        Interactable interactable = other.GetComponent<Interactable>();

        if (interactable != null) interactablesInRange.Remove(interactable);
    }

    IEnumerator InteractionRoutine()
    {
        WaitForSeconds interactAttemptWait = new(interactAttemptDelay);
        while (true)
        {
            yield return interactAttemptWait;
            yield return new WaitForFixedUpdate();      // sync with physics

            AttemptInteraction();
        }
    }

    void AttemptInteraction()
    {
        // skip if calculoid does not allow interaction
        if (!calculoid.CanInteract()) return;

        // try interacting with all interactables in range
        foreach (Interactable interactable in interactablesInRange)
        {
            if (IsValid(interactable))
            {
                // let calculoid press buttons
                Button button = interactable.GetComponent<Button>();
                if (button != null)
                {
                    // let calculoid open Warehouse Gates
                    WarehouseGate warehouseGate = button.connectedInteractable.GetComponent<WarehouseGate>();
                    if (warehouseGate != null && !warehouseGate.Open)
                    {
                        button.Interact();
                        continue;
                    }

                    // let Calculoid open farm gates
                    FarmGate farmGate = button.connectedInteractable.GetComponent<FarmGate>();
                    if (farmGate != null && !farmGate.Open)
                    {
                        button.Interact();
                        continue;
                    }
                }
            }
        }
    }

    bool IsValid(Interactable interactable)
    {
        // first of all, does interactable allow interaction?
        if (!interactable.IsInteractionAllowed()) return false;

        // prepare raycast
        Vector3 raycastDirection = interactable.interactionPoint.position - interactionOrigin.position;
        float distance = Vector3.Distance(interactable.interactionPoint.position, interactionOrigin.position);

        // this will tell us if interactable is obstructed, in which case we skip it
        if (Physics.Raycast(interactionOrigin.position, raycastDirection, distance, obstructionLayer))
        {
            return false;
        }

        // all checks passed so interactable is valid
        return true;
    }
}
