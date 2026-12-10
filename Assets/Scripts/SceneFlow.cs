using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneFlow : MonoBehaviour
{
    public void Play() { StartNewGame(); SceneManager.LoadScene("Gameplay3D"); }
    public void Retry() { StartNewGame(); SceneManager.LoadScene("Gameplay3D"); }
    public void Menu() => SceneManager.LoadScene("MainMenu");

    public void Quit()
    {
        Application.Quit();
    }

    private void StartNewGame()
    {
        if (GameSession.Instance != null)
            GameSession.Instance.ResetResult();
    }
}