using UnityEngine;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth; // visible en el Inspector

    private bool defeated;

    public bool IsDead => currentHealth <= 0f;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        if (IsDead) return;

        currentHealth = Mathf.Max(0f, currentHealth - amount);
        Debug.Log($"{name} salud: {currentHealth}/{maxHealth}");

        CheckDefeat();
    }

    // Umbral de derrota: Health del Player llega a 0
    private void CheckDefeat()
    {
        if (!CompareTag("Player") || defeated || currentHealth > 0f)
            return;

        defeated = true;

        if (GameSession.Instance != null)
            GameSession.Instance.SetResult(GameResult.Defeat);

        SceneManager.LoadScene("Result");
    }
}