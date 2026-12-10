using UnityEngine;
using UnityEngine.AI;

public class EnemyTestChase : MonoBehaviour
{
    [SerializeField] private Transform target; // arrastra aquí al Player
    private NavMeshAgent agent;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        if (target != null) agent.SetDestination(target.position);
    }
}