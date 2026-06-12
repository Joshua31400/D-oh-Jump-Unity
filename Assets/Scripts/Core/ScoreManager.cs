using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public Transform player;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;

    private float topScore = 0.0f; // Actual score based on top heigher jump
    private float highScore = 0.0f;

    void Start()
    {
        highScore = PlayerPrefs.GetFloat("HighScore", 0f);
        highScoreText.text = "High Score: " + Mathf.RoundToInt(highScore * 10).ToString();
    }

    void Update()
    {
        if (player != null && player.position.y > topScore)
        {
            topScore = player.position.y;
            int currentScoreInt = Mathf.RoundToInt(topScore * 10);
            
            scoreText.text = "Score: " + currentScoreInt.ToString();

            // If the score is heigher than record, update high score live
            if (topScore > highScore)
            {
                highScore = topScore;
                highScoreText.text = "High Score: " + currentScoreInt.ToString();
                
                PlayerPrefs.SetFloat("HighScore", highScore);
            }
        }
    }
}