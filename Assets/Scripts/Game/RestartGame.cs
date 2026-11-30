using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartGame : MonoBehaviour
{
    public static RestartGame Instance;

    [Header("SCENES")]
    public int gameOverSceneIndex = 1;
    public int winSceneIndex = 2;

    private void Awake()
    {
        Instance = this;
    }

    public void Restart()
    {
        Pause.Instance.Unpause();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }


    public void Win()
    {
        SceneManager.LoadScene(winSceneIndex);
    }

    public void GameOver()
    {
        SceneManager.LoadScene(gameOverSceneIndex);
    }

    void OnEnable()
    {
        FindAnyObjectByType<Quota>().Fulfilled += Win;
        FindAnyObjectByType<PlayerHealth>().Died += GameOver;
    }

    //void OnDisable()
    //{
    //    FindAnyObjectByType<Quota>().Fulfilled -= Win;
    //    FindAnyObjectByType<PlayerHealth>().Died -= GameOver;
    //}
}
