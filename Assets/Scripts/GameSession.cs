using UnityEngine;

public enum GameResult { None, Victory, Defeat }

public class GameSession : MonoBehaviour
{
    public static GameSession Instance { get; private set; }

    [SerializeField] private GameResult result = GameResult.None; // visible en el Inspector
    public GameResult Result => result;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetResult(GameResult value)
    {
        result = value;
        Debug.Log("GameSession: resultado = " + value);
    }

    public void ResetResult() => result = GameResult.None;
}