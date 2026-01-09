using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseGame : MonoBehaviour
{
    public void GamePause()
    {
        SceneManager.LoadSceneAsync("PAUSE");
    }
}
