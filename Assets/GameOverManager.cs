using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    [Header("End Game UI")]
    public GameObject endGameCanvas;
    public TextMeshProUGUI resultTitleText; // Displays "YOU WIN" or "YOU LOSE"
    public Button retryButton;
    public Button mainMenuButton;

    [Header("Scene Names")]
    public string mainMenuSceneName = "MainMenu";

    [Header("Check Settings")]
    public float checkInterval = 0.5f; // Checks every half-second instead of every frame

    private bool gameEnded = false;
    private float nextCheckTime = 1.5f; // Short grace period on scene start

    void Start()
    {
        if (endGameCanvas != null)
        {
            endGameCanvas.SetActive(false);
        }

        if (retryButton != null)
        {
            retryButton.onClick.AddListener(RetryLevel);
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.AddListener(ReturnToMainMenu);
        }
    }

    void Update()
    {
        if (gameEnded || Time.time < nextCheckTime) return;

        nextCheckTime = Time.time + checkInterval;
        CheckWinLoseConditions();
    }

    private void CheckWinLoseConditions()
    {
        // Count living Zombies
        ZombieUnit[] zombies = FindObjectsByType<ZombieUnit>(FindObjectsSortMode.None);
        int aliveZombies = 0;
        foreach (ZombieUnit z in zombies)
        {
            Health h = z.GetComponent<Health>();
            if (h != null && h.currentHealth > 0)
            {
                aliveZombies++;
            }
        }

        // Count living Humans (Civilians)
        CivilianDefend[] humans = FindObjectsByType<CivilianDefend>(FindObjectsSortMode.None);
        int aliveHumans = 0;
        foreach (CivilianDefend c in humans)
        {
            Health h = c.GetComponent<Health>();
            if (h != null && h.currentHealth > 0)
            {
                aliveHumans++;
            }
        }

        // All humans wiped out -> Horde Wins!
        if (aliveHumans == 0)
        {
            ShowEndScreen("YOU WIN!", Color.green);
        }
        // All zombies wiped out -> Horde Loses!
        else if (aliveZombies == 0)
        {
            ShowEndScreen("YOU LOSE!", Color.red);
        }
    }

    private void ShowEndScreen(string message, Color titleColor)
    {
        gameEnded = true;

        if (resultTitleText != null)
        {
            resultTitleText.text = message;
            resultTitleText.color = titleColor;
        }

        if (endGameCanvas != null)
        {
            endGameCanvas.SetActive(true);
        }

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RetryLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
