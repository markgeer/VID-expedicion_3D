using UnityEngine;

public class EnemyDetection : MonoBehaviour
{
    [Header("Referencia al Orquestador")]
    [SerializeField] private EnemyStateMachine stateMachine;

    private void Awake()
    {
        if (stateMachine == null)
            stateMachine = GetComponentInParent<EnemyStateMachine>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player detectado");
            stateMachine.OnPlayerDetected(other.transform);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player perdido");
            stateMachine.OnPlayerLost();
        }
    }
}