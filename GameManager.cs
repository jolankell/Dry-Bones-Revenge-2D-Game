using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public DryBones dryBones;
    public MarioController mario;
    [SerializeField] private string gameOverSceneName = "GameOver";
    [SerializeField] private string gameWonSceneName = "WinScreen";
    private bool gameEnded = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (dryBones.health <= 0)
        {
            gameEnded = true;
            SceneManager.LoadScene(gameOverSceneName);
        }
    }
    void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void MarioDead()
    {
        gameEnded = true;
        SceneManager.LoadScene(gameWonSceneName);
    }
}

