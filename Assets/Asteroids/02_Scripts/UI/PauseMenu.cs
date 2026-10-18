using System;
using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenu;
    private GlobalInput input;
    public bool paused = false;

    public static event Action playerRotToggle;
    public static event Action playerShootToggle;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        input = FindFirstObjectByType<GlobalInput>();

        if (input != null)
        {
            Debug.Log($"Found global input: {input.name}");
        }
    }

    private void OnEnable()
    {
        input.PausePressed += TogglePause;
    }

    void TogglePause()
    {
        paused = !paused;

        if (paused)
        {
            pauseMenu.SetActive(true);
            Time.timeScale = 0f;
        }
        else
        {
            pauseMenu.SetActive(false);
            Time.timeScale = 1f;
        }

        // Toggle player rotation and firing component when paused

        playerRotToggle?.Invoke();
        playerShootToggle?.Invoke();
    }
}
