using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NumballUI : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public CanvasGroup group;
    public TextMeshProUGUI textMesh;
    public Image ball;

    int indexInInventory;
    PlayerInventory inventory;

    // so we can reference inventory we are in 
    public void Initialize(PlayerInventory newInventory)
    {
        inventory = newInventory;

        group.alpha = 0;
        group.interactable = false;
    }

    // set slot values
    public void Set(int index, int number, Color color)
    {
        indexInInventory = index;

        textMesh.text = number.ToString();
        ball.color = color;

        group.interactable = true;
        group.alpha = 1;
    }

    // remove slot visuals
    public void Erase()
    {
        group.interactable = false;
        group.alpha = 0;

        indexInInventory = -1;
    }

    public void Pressed()
    {
        inventory.SetFirst(indexInInventory);
    }
}
