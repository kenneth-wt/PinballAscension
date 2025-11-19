using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    // The player's score
    public int currentScore { get; private set; }

    // TMP element to display the score
    public TextMeshProUGUI scoreText;

    void Awake()
    {
        // Singleton pattern to ensure there's only one ScoreManager instance
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);  // Keep this object across scenes
        }
        else
        {
            Destroy(gameObject);  // Destroy any duplicate ScoreManager
        }
    }

    void Start()
    {
        UpdateScoreUI();  // Initialize UI without resetting the score
    }

    // Method to add points to the current score
    public void AddScore(int points)
    {
        currentScore += points;
        UpdateScoreUI();
    }

    // Resets the score to 0 (call this explicitly if needed)
    public void ResetScore()
    {
        currentScore = 0;
        UpdateScoreUI();
    }

    // Updates the UI to display the score
    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + currentScore;
        }
    }
}


