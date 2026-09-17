using UnityEngine;
using TMPro;

public class MeasureTime : MonoBehaviour
{
    [SerializeField] private TMP_Text timerText;
    private float timer;

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        timerText.text = $"Time:\t\t{timer.ToString("F1")}";
    }
}
