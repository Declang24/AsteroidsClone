using TMPro;
using UnityEngine;

public class ScoreResults : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText, highScoreText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText.text = GameManager.instance.GetScore().ToString();
        highScoreText.text = GameManager.instance.GetHighScore().ToString();
    }
}
