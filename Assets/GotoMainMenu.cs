using UnityEngine;
using UnityEngine.SceneManagement;

public class GotoMainMenu : MonoBehaviour
{
    public void Main()
    {
        SceneManager.LoadSceneAsync("Scene start");
    }
}
