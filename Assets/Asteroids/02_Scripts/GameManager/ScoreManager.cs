using UnityEngine;
using TMPro;
using System;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text statusText;
    private float scoreValue = 0;

    private float asteroidCount = 0;

    public static event Action<float> onGameEndScore;

    private void OnEnable()
    {
        Asteroid.onScoreIncrement += IncrementScore;
        Asteroid.onUpdateAsteroidCount += TrackAsteroids;
        PlayerMovement.onPlayerDeath += UpdatePlayerStatus;
    }

    private void IncrementScore(float scoreIn)
    {
        scoreValue += scoreIn;
        scoreText.text = "Score:\t" + scoreValue.ToString();
    }

    private void TrackAsteroids(float asteroidsIn) //Use minus signs to denote asteroid decrement
    {
        asteroidCount += asteroidsIn;
        statusText.text = $"Asteroids left:\t{asteroidCount.ToString()}";
        if (asteroidCount == 0)
        {
            statusText.text = "You win!";
        }
    }

    private void UpdatePlayerStatus(int livesIn)
    {
        if (livesIn == 0)
        {
            onGameEndScore?.Invoke(scoreValue);
            SceneManager.LoadScene(2);
        }
        else
        {
            statusText.text = $"You died! Player has {livesIn} lives left...";
        }
    }
}