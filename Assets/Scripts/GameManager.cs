using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int lives = 3;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    public void PlayerDied()
    {
        lives--;
        if (lives <= 0)
        {
            SceneManager.LoadScene("GameOver");
        }
    }
}