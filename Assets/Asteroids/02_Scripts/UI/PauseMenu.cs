using System;
using UnityEngine;
using FMODUnity;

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
            RuntimeManager.PauseAllEvents(true);
            Time.timeScale = 0f;
        }
        else
        {
            pauseMenu.SetActive(false);
            RuntimeManager.PauseAllEvents(false);
            Time.timeScale = 1f;
        }

        // Toggle player rotation and firing component when paused

        playerRotToggle?.Invoke();
        playerShootToggle?.Invoke();
    }
}
