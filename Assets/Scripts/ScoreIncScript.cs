using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public GameObject gameOverScreen;

    private int score = 0;
    private bool isGameOver = false;

    void Start()
    {
        Time.timeScale = 1f;

        score = 0;
        isGameOver = false;

        scoreText.text = score.ToString();
        gameOverScreen.SetActive(false);
    }

    public void AddScore()
    {
        if (isGameOver) return;

        score++;
        scoreText.text = score.ToString();
    }

    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;
        gameOverScreen.SetActive(true);

        Time.timeScale = 0f;
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public bool IsGameOver()
    {
        return isGameOver;
    }
}