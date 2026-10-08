using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    [SerializeField] private Texture2D cursorSprite;
    [SerializeField] private AnimationCurve spawnDelayCurve; /// TBA
    private CursorMode cursorMode = CursorMode.Auto;
    private GlobalInput input;
    private Vector2 hotspot = new Vector2(16, 16);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Cursor.SetCursor(cursorSprite, hotspot, cursorMode);
        //Cursor.lockState = CursorLockMode.Confined;
        input = FindFirstObjectByType<GlobalInput>();
    }

    private void OnEnable()
    {
        input.ResetPressed += ResetGame;
    }

    void ResetGame()
    {
        Debug.Log("Resetting Scene...");
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
