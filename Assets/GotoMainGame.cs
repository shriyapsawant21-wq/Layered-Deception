using UnityEngine;
using UnityEngine.SceneManagement;
public class GotoMainGame : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadSceneAsync("Main");
    }
}
