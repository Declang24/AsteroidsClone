using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    private float scoreValue = 0;

    private void OnEnable()
    {
        Asteroid.onScoreIncrement += IncrementScore;
    }

    private void IncrementScore(float scoreIn)
    {
        scoreValue += scoreIn;
        scoreText.text = "Score: " + scoreValue.ToString();
    }
}