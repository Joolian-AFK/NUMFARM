using UnityEngine;

public class Interactable : MonoBehaviour
{
    [Header("INTERACTABLE")]
    public GameObject interactionIconPrefab;    
    public Transform interactionPoint;          // needed to raycast properly to this object
    InteractionIcon icon;

    public virtual void Start()
    {
        icon = Instantiate(interactionIconPrefab, transform.position, Quaternion.identity).GetComponent<InteractionIcon>();
    }

    // interact with the interactable
    public virtual void Interact()
    {
        Debug.LogError("Interaction called in the superclass. Needs implementation in a child class.");
    }

    // show icon of the interactable
    public virtual void Highlight(bool highlight)
    {
        if (highlight) icon.Show();
        else icon.Hide();
    }
}
