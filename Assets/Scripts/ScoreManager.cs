using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;
    private int score = 0;

    private TMP_Text scoreText; // Private reference to the score text

    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Make this object persist across scenes
        }
        else
        {
            Destroy(gameObject); // Destroy duplicate ScoreManager instances
        }
    }

    private void Start()
    {
        // Find the scoreText in the Persistent UI
        GameObject persistentUI = GameObject.Find("PersistentUI"); // Change to your actual name
        if (persistentUI != null)
        {
            scoreText = persistentUI.GetComponentInChildren<TMP_Text>();
            UpdateScoreText(); // Set the initial score on the screen
        }
        else
        {
            Debug.LogWarning("PersistentUI GameObject not found!");
        }
    }

    public void AddScore(int amount)
    {
        score += amount;
        Debug.Log("Score: " + score);
        UpdateScoreText();
    }

    private void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
        else
        {
            Debug.LogWarning("Score TextMeshProUGUI element is not assigned in the ScoreManager.");
        }
    }

    // Other methods...
}

