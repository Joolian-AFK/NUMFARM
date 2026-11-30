using UnityEngine;

public class Pause : MonoBehaviour
{
    public static Pause Instance;
    bool paused = false;

    void Awake()
    {
        Instance = this;
    }

    public void Unpause()
    {
        paused = false;
        Time.timeScale = 1f;
    }

    public void Toggle()
    {
        paused = !paused;

        if (paused) Time.timeScale = 0f;
        else Time.timeScale = 1f;
    }
}
