using UnityEngine;
using UnityEngine.SceneManagement;
using FMODUnity;
using TMPro;

public class GameManager : MonoBehaviour
{

    [SerializeField] private Texture2D cursorSprite;
    [SerializeField] private AnimationCurve spawnDelayCurve; /// TBA
    private CursorMode cursorMode = CursorMode.Auto;
    private GlobalInput input;
    private Vector2 hotspot = new Vector2(16, 16);

    [SerializeField] private string busPath = "";
    private FMOD.Studio.Bus masterBus;

    private bool canRestart;

    private float currentScore, highScore;

    public static GameManager instance { get; private set; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (instance != null)
        {
            Debug.LogError("Error: More than one AudioManager found in scene");
        }
        instance = this;

        Cursor.SetCursor(cursorSprite, hotspot, cursorMode);
        //Cursor.lockState = CursorLockMode.Confined;
        input = FindFirstObjectByType<GlobalInput>();
        canRestart = true;

        if (busPath != "")
        {
            masterBus = RuntimeManager.GetBus(busPath);
        }
    }

    private void OnEnable()
    {
        input.ResetPressed += ResetGame;
        input.PausePressed += DetermineRestartApplicability;
        ScoreManager.onGameEndScore += DetermineScores;
    }

    void ResetGame()
    {
        if(canRestart)
        {
            Debug.Log("Resetting Scene...");
            masterBus.stopAllEvents(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        else
        {
            Debug.Log("Cannot restart, player in pause mode");
        }
    }

    void DetermineRestartApplicability()
    {
        canRestart = !canRestart;
    }

    public void PlayUISelection()
    {
        AudioManager.instance.PlayOneShot(FMODEvents.instance.UIClick, transform.position);
    }

    private void DetermineScores(float scoreIn)
    {
        if (scoreIn <= 0)
        {
            currentScore = 0;
        }
        else
        {
            currentScore = scoreIn;
        }

        if (currentScore > highScore)
        {
            highScore = currentScore;
        }
    }

    public float GetScore()
    {
        return currentScore;
    }

    public float GetHighScore()
    {
        return highScore;
    }
}
