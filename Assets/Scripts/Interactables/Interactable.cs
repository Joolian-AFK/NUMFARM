using UnityEngine;

public class Interactable : MonoBehaviour
{
    [Header("INTERACTABLE")]
    public GameObject interactionIconPrefab;    
    public Transform interactionPoint;          // needed to raycast properly to this object
    InteractionIcon icon;

    public virtual void Start()
    {
        if (interactionPoint == null) interactionPoint = transform;
        icon = Instantiate(interactionIconPrefab, interactionPoint.position, Quaternion.identity, transform).GetComponent<InteractionIcon>();
    }

    // interact with the interactable
    public virtual void Interact()
    {
        Debug.LogError("Interaction called in the superclass. Needs implementation in a child class.");
    }

    // show icon of the interactable
    public virtual void Highlight(bool highlight)
    {
        Debug.Log("Highlight");

        if (highlight) icon.Show();
        else icon.Hide();
    }
}
