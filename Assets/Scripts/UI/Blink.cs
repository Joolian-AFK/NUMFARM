using UnityEngine;

public class Blink : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public Animator animator;

    public void Open()
    {
        animator.SetBool("Open", true);
    }

    public void Close()
    {
        animator.SetBool("Open", false);
    }
}
