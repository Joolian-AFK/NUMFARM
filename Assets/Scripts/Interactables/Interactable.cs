using UnityEngine;

public class Interactable : MonoBehaviour
{
    [Header("INTERACTABLE")]
    public Transform interactionPoint;      // needed to raycast properly to this object

    // interact with the interactable
    public virtual void Interact()
    {
        Debug.LogError("Interaction called in the superclass. Needs implementation in a child class.");
    }
}
