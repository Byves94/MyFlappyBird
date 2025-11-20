using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LogicManager : MonoBehaviour
{
    [SerializeField] Text scoreText;
    [SerializeField] GameObject gameOverScreen;
    [SerializeField] GameObject bird;
    private int playerScore = 0;

    public void AddScore(int scoreToAdd)
    {
        playerScore += scoreToAdd;
        scoreText.text = playerScore.ToString();
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        playerScore = 0;
        scoreText.text = playerScore.ToString();
        gameOverScreen.SetActive(false);
    }

    public void GameOver()
    {
        gameOverScreen.SetActive(true);
        bird.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.None;
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
