using UnityEngine;
using UnityEngine.SceneManagement;
using FMODUnity;

public class GameManager : MonoBehaviour
{

    [SerializeField] private Texture2D cursorSprite;
    [SerializeField] private AnimationCurve spawnDelayCurve; /// TBA
    [SerializeField] private FloatSO scoreSO;
    private CursorMode cursorMode = CursorMode.Auto;
    private GlobalInput input;
    private Vector2 hotspot = new Vector2(16, 16);

    [SerializeField] private string busPath = "";
    private FMOD.Studio.Bus masterBus;
    private bool canRestart;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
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
        //input.ResetPressed += ResetGame;
        input.PausePressed += DetermineRestartApplicability;
        PlayerMovement.onPlayerDeath += EndAudio;
    }

    void ResetGame()
    {
        if(canRestart)
        {
            if (SceneManager.GetActiveScene().buildIndex == 1)
            {
                Debug.Log("Resetting Scene...");
                scoreSO.ResetFloat();
                masterBus.stopAllEvents(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
            else
            {
                Debug.Log("Cannot restart scene, wrong scene index");
            }
        }
        else
        {
            Debug.Log("Cannot restart, player in pause mode");
        }
    }

    void EndAudio(int livesIn)
    {
        if (livesIn == 0)
        {
            masterBus.stopAllEvents(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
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
}
