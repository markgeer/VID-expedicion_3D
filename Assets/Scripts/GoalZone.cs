using UnityEngine;
using UnityEngine.SceneManagement;

public class GoalZone : MonoBehaviour
{
    private bool completed;

    private void OnTriggerEnter(Collider other)
    {
        if (completed || !other.CompareTag("Player"))
            return;

        if (GameSession.Instance == null)
        {
            Debug.LogWarning("GoalZone: no existe GameSession. Inicia desde MainMenu.");
            return;
        }

        completed = true;
        GameSession.Instance.SetResult(GameResult.Victory);
        SceneManager.LoadScene("Result");
    }
}