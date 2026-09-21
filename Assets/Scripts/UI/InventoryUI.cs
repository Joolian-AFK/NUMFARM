using System.Collections;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public RectTransform rectTransform;
    public PlayerInput input;               // needed to get scroll input
    public PlayerInventory inventory;       // needed to respond to inventory updates

    [Header("")]
    public NumballManager numballManager;   // needed to determine how the numball slot should appear
    public GameObject slotPrefab;           // slot prefab to instantiate in a grid
    public Transform slotGrid;              // grid container of slots
    public CanvasGroup group;               // the whole inventory group to control alpha and interaction globally

    [Header("ATTRIBUTES")]
    public int slotsVisible = 100;          // needs tinkering so we display the right amount of slots we are able to see
    public float alpha = 0.75f;             // control transparency of inventory

    [Header("ANIMATION")]
    public float openingDuration = 0.25f;
    public float closingDuration = 0.25f;

    bool open = false;                      // state of inventory

    NumballUI[] slots;                  
    int firstVisibleIndex = 0;              // track where we are in the inventory

    Coroutine scaleRoutine;
    Coroutine alphaRoutine;

    void Start()
    {
        slots = new NumballUI[slotsVisible];

        // create grid of Numball slots
        for (int i = 0; i < slotsVisible; i++)
        {
            GameObject slot = Instantiate(slotPrefab, slotGrid);
            NumballUI numball = slot.GetComponent<NumballUI>();
            numball.Initialize(inventory);
            slots[i] = numball;
        }

        // close inventory just in case at start
        Close();
    }

    void Scroll(float scroll)
    {
        // enables to scroll through inventory when it is open
        if (open)
        {
            // forward / backward scroll
            if (scroll > 0f) firstVisibleIndex++;
            else if (scroll < 0f) firstVisibleIndex--;
                
            // display new stuff we are able to see
            Refresh();
        }
    }

    void Toggle()
    {
        // toggle inventory on & off
        open = !open;

        if (open) Open();
        else Close();
    }

    void Open()
    {
        // lock movement
        input.killLook = true;
        input.killPrimaryFire = true;
        input.killSecondaryFire = true;

        // unlock cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // reset scroll of inventory any time we open it
        firstVisibleIndex = 0;

        // show inventory
        ScaleTo(Vector3.one, openingDuration);
        AlphaTo(alpha, openingDuration);
        group.interactable = true;
    }

    void Close()
    {
        // lock cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // close inventory
        ScaleTo(Vector3.zero, closingDuration);
        AlphaTo(0f, closingDuration);
        group.interactable = false;

        // unlock movement
        input.killLook = false;
        input.killPrimaryFire = false;
        input.killSecondaryFire = false;
    }

    void Refresh()
    {
        for (int i = firstVisibleIndex; i < firstVisibleIndex + slotsVisible; i++)
        {
            // display nothing if outside of inventory
            if (i < 0 || i > inventory.Numballs.Count - 1)
            {
                slots[i - firstVisibleIndex].Erase();
                continue;
            }

            // get numball and display it in the slot
            int numball = inventory.Numballs[i];
            slots[i - firstVisibleIndex].Set(i, numball, numballManager.NumberToColor(numball));
        }
    }

    void ScaleTo(Vector3 targetScale, float duration)
    {
        // start routine while ending previous ones
        if (scaleRoutine != null) StopCoroutine(scaleRoutine);
        scaleRoutine = StartCoroutine(ScaleRoutine(targetScale, duration));
    }

    void AlphaTo(float targetAlpha, float duration)
    {
        // start routine while ending previous ones
        if (alphaRoutine != null) StopCoroutine(alphaRoutine);
        alphaRoutine = StartCoroutine(AlphaRoutine(targetAlpha, duration));
    }

    IEnumerator ScaleRoutine(Vector3 targetScale, float duration)
    {
        // prepare lerp process
        Vector3 startScale = rectTransform.localScale;
        float time = 0f;

        // lerp overtime
        while(time < duration)
        {
            time += Time.deltaTime;
            rectTransform.localScale = Vector3.Lerp(startScale, targetScale, time / duration);
            yield return null;
        }

        // end routine
        rectTransform.localScale = targetScale;
        scaleRoutine = null;
    }

    IEnumerator AlphaRoutine(float targetAlpha, float duration)
    {
        // prepare lerp process
        float startAlpha = group.alpha;
        float time = 0f;

        // lerp overtime
        while (time < duration)
        {
            time += Time.deltaTime;
            group.alpha = Mathf.Lerp(startAlpha, targetAlpha, time / duration);
            yield return null;
        }

        // end routine
        group.alpha = targetAlpha;
        alphaRoutine = null;
    }

    // automatically update UI based on inventory changes
    void OnEnable() { input.InventoryFired += Toggle; input.Scrolled += Scroll; inventory.InventoryUpdated += Refresh; }
    void OnDisable() { input.InventoryFired -= Toggle; input.Scrolled -= Scroll;  inventory.InventoryUpdated -= Refresh; }
}
