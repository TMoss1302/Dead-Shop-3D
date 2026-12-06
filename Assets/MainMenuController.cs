using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Scene Name")]
    public string gameplaySceneName = "DeadShopMain";

    public void StartGame()
    {
        Time.timeScale = 1f; // Ensures game isn't frozen if returning from Pause
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
