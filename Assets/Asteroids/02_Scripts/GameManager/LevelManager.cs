using Unity.VisualScripting;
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
        if (Application.platform != RuntimePlatform.WebGLPlayer) // Project is only currently built for web and desktop
        {
            Application.Quit();
        }
        //Debug.Log("Quit message");
    }
}
