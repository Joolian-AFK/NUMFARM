using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NumballUI : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public TextMeshProUGUI textMesh;
    public Image ball;

    Color transparent = new(0f, 0f, 0f, 0f);
    int indexInInventory;
    PlayerInventory inventory;

    // so we can reference inventory we are in 
    public void Initialize(PlayerInventory newInventory)
    {
        inventory = newInventory;
    }

    // set slot values
    public void Set(int index, int number, Color color)
    {
        indexInInventory = index;
        textMesh.text = number.ToString();
        ball.color = color;
    }

    // remove slot visuals
    public void Erase()
    {
        indexInInventory = -1;
        textMesh.text = "";
        ball.color = transparent;
    }

    public void Pressed()
    {
        inventory.SetFirst(indexInInventory);
    }
}
