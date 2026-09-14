using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public PlayerInput input;
    public PlayerInventory inventory;

    [Header("")]
    public NumballManager numballManager;   // needed to determine how the numball slot should appear
    public GameObject slotPrefab;
    public Transform slotGrid;
    public CanvasGroup group;

    [Header("ATTRIBUTES")]
    public int slotsVisible = 100;

    bool open = false;
    NumballUI[] slots;
    int firstVisibleIndex = 0;          // track where we are in the inventory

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

        // close inventory just in case
        Close();
    }

    int scrollTimes = 0;

    void Scroll(float scroll)
    {
        if (open)
        {
            Debug.Log(scrollTimes++);

            // forward / backward scroll view
            if (scroll > 0f) firstVisibleIndex++;
            else if (scroll < 0f) firstVisibleIndex--;
                
            // display new stuff we are able to see
            Refresh();
        }
    }

    void Toggle()
    {
        open = !open;

        if (open) Open();
        else Close();
    }

    void Open()
    {
        // unlock cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // show inventory
        group.interactable = true;
        group.alpha = 1;

        // reset scroll of inventory any time we open it
        firstVisibleIndex = 0;
    }

    void Close()
    {
        // lock cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // close inventory
        group.interactable = false;
        group.alpha = 0;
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

    // automatically update UI based on inventory changes
    void OnEnable() { input.InventoryFired += Toggle; input.Scrolled += Scroll; inventory.InventoryUpdated += Refresh; }
    void OnDisable() { input.InventoryFired -= Toggle; input.Scrolled -= Scroll;  inventory.InventoryUpdated -= Refresh; }
}
