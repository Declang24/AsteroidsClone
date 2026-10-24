using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private int levelToSwitchTo = 0;

    public void ChangeLevelPlay()
    {
        SceneManager.LoadScene(levelToSwitchTo);
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit message");
    }
}
