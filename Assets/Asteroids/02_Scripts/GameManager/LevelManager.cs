using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public void ChangeLevelPlay()
    {
        SceneManager.LoadScene("Main");
    }
}
