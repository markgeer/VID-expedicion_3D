using TMPro;
using UnityEngine;

public class ResultUI : MonoBehaviour
{
    [SerializeField] private TMP_Text resultTitle;
    [SerializeField] private TMP_Text resultMessage;

    private void Start()
    {
        if (GameSession.Instance == null)
        {
            resultTitle.text = "SIN SESIÓN";
            resultMessage.text = "No se encontró el estado de la partida.";
            return;
        }

        switch (GameSession.Instance.Result)
        {
            case GameResult.Victory:
                resultTitle.text = "VICTORIA";
                resultMessage.text = "Has completado la expedición.";
                break;
            case GameResult.Defeat:
                resultTitle.text = "DERROTA";
                resultMessage.text = "La expedición ha terminado.";
                break;
            default:
                resultTitle.text = "RESULTADO";
                resultMessage.text = "No existe un resultado registrado.";
                break;
        }
    }
}