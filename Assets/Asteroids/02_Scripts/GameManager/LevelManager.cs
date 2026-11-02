using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public void ChangeLevelPlay(int levelIn)
    {
        SceneManager.LoadScene(levelIn);
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit message");
    }
}
