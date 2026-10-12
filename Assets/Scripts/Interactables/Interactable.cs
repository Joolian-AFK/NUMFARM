
using UnityEngine;

public class Interactable : MonoBehaviour
{
    [Header("INTERACTABLE")]
    public bool allowInteraction = true;                // if player interaction is allowed
    public bool externalTriggerOnly = false;            // for items that are not interactable by the player
    public GameObject interactionIconPrefab;            // to spawn interaction icon
    public Transform interactionPoint;                  // needed to raycast properly to this object

    InteractionIcon icon;                               // interaction prompt icon in world space
    PlayerInteraction playerInteraction;                // important so we tell player interaction to ignore us or consider us
    

    protected virtual void Start()
    {
        if (externalTriggerOnly) return;

        if (interactionPoint == null) interactionPoint = transform;
        icon = Instantiate(interactionIconPrefab, interactionPoint.position, Quaternion.identity, transform).GetComponent<InteractionIcon>();
    }

    // interact with the interactable
    public virtual void Interact()
    {
        Debug.LogError("Interaction called in the superclass. Needs implementation in a child class.");
    }

    // set if interactable is allowed to be interacted with or not
    public virtual void AllowInteraction(bool allowed)
    {
        allowInteraction = allowed;

        // check if we are in the player's interaction area and if so update highlighting correctly
        if (HasPlayerReference() && playerInteraction.Contains(this))
        {
            Highlight(allowed);
        }
    }

    // show icon of the interactable
    public virtual void Highlight(bool highlight)
    {
        if (highlight && allowInteraction) icon.Show();
        else icon.Hide();
    }

    public bool HasPlayerReference()
    {
        return playerInteraction != null;
    }

    public void AssignPlayer(PlayerInteraction player)
    {
        playerInteraction = player;
    }

    public bool IsInteractionAllowed()
    {
        return allowInteraction;
    }
}
