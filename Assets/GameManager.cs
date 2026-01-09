using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public CakeData[] allCakes;
    public GameObject cakePrefab;
    public Transform cakeSpawnPoint;
    public PaperDisplay paperDisplay;
    public TextMeshProUGUI LivesText;

    public int lives = 3;

    CakeInstance currentCake;
    GameObject currentCakeObj;

    void Start()
    {
        SpawnNewCakePair();
        UpdateLivesUI();
    }

    void SpawnNewCakePair()
    {
        if (currentCakeObj != null)
            Destroy(currentCakeObj);

        CakeData chosenCake = allCakes[Random.Range(0, allCakes.Length)];

        currentCakeObj = Instantiate(cakePrefab, cakeSpawnPoint.position, Quaternion.identity);
        currentCake = currentCakeObj.GetComponent<CakeInstance>();
        currentCake.cakeData = chosenCake;

        paperDisplay.SetPaper(chosenCake);
    }

    public void ReportCake(bool reportedParasite)
    {
        bool hasParasite = currentCake.cakeData.hasParasite;

        bool isCorrect =
            (reportedParasite && hasParasite) ||   // reported & parasite exists
            (!reportedParasite && !hasParasite);   // passed & clean cake

        if (!isCorrect)
        {
            lives--;
            UpdateLivesUI();
            //Debug.Log("Wrong decision! Lives left: " + lives);

            if (lives == 0)
            {
                GameOver();
                return;
            }
        }
        /*else
        {
            Debug.Log("Correct decision!");
        }*/

        SpawnNewCakePair();
    }

    public void GameOver()
    {
        SceneManager.LoadSceneAsync("GAMEOVER SCREEN");
    }

    void UpdateLivesUI()
    {
        if (LivesText!=null)
        {
            LivesText.text=""+lives;
        }
    }

}
