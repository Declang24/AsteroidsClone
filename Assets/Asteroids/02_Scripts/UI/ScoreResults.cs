using UnityEngine;
using TMPro;

public class ScoreResults : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreValue;
    [SerializeField] private TMP_Text highScoreValue;
    [SerializeField] private FloatSO scoreSO;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (scoreValue != null && highScoreValue != null)
        {
            scoreValue.text = scoreSO.Value.ToString();
            highScoreValue.text = scoreSO.HighestValue.ToString();
        }
    }
}
