using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSession : MonoBehaviour
{
    [SerializeField] int playerLives = 3;
    [SerializeField] TextMeshProUGUI playerLivesTxt;
    [SerializeField] TextMeshProUGUI playerScoreTxt;
    int playerScore;

    void Awake()
    {
        int amountGameSessions = FindObjectsByType<GameSession>(FindObjectsSortMode.None).Length;
        if (amountGameSessions > 1) Destroy(gameObject);
        else DontDestroyOnLoad(gameObject);
        
    }

 void Start()
    {
        playerLivesTxt.text = playerLives.ToString();
        playerScoreTxt.text = playerScore.ToString();
    }

    public void ProcessPlayerDeath()
    {
        if (playerLives > 1)
        {
            TakeLife();
        }
        else
        {
            ResetGameSession();
        }
    }

    public void PlayerScore(int points)
    {
        playerScore+=points;
        playerScoreTxt.text = playerScore.ToString();
    }

    void TakeLife()
    {
        playerLives--;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        playerLivesTxt.text = playerLives.ToString();

    }

    void ResetGameSession()
    {
        FindFirstObjectByType<ScenePersist>().ResetScenePersist();
        SceneManager.LoadScene(0);
        Destroy(gameObject);
    }

   

    
    void Update()
    {
        
    }
}
