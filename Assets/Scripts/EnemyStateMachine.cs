using UnityEngine;
using UnityEngine.AI;

public enum EnemyState { Idle, Chase, Attack, Return }

public class EnemyStateMachine : MonoBehaviour
{
    [Header("Referencias de Componentes")]
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private EnemyAttack attackSystem;
    [SerializeField] private Animator enemyAnimator; // Animator del modelo en Visual

    [Header("Configuración de Rangos")]
    [SerializeField] private float attackRange = 2.0f;
    [SerializeField] private float rotationSpeed = 8.0f;

    [Header("Estado actual (se ve en vivo en Play)")]
    [SerializeField] private EnemyState currentState = EnemyState.Idle;

    private Vector3 initialPosition;
    private Transform playerTarget;

    public EnemyState CurrentState => currentState;

    private void Start()
    {
        initialPosition = transform.position;
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        if (attackSystem == null) attackSystem = GetComponent<EnemyAttack>();
        if (enemyAnimator == null) enemyAnimator = GetComponentInChildren<Animator>();
    }

    public void OnPlayerDetected(Transform player)
    {
        playerTarget = player;
        if (currentState == EnemyState.Idle || currentState == EnemyState.Return)
        {
            ChangeState(EnemyState.Chase);
        }
    }

    public void OnPlayerLost()
    {
        playerTarget = null;
        if (currentState != EnemyState.Idle)
        {
            ChangeState(EnemyState.Return);
        }
    }

    private void Update()
    {
        // Pasa la velocidad real del agente al Blend Tree del enemigo
        if (enemyAnimator != null && agent != null)
        {
            float realSpeed = agent.velocity.magnitude;
            enemyAnimator.SetFloat("Speed", realSpeed, 0.1f, Time.deltaTime);
        }

        switch (currentState)
        {
            case EnemyState.Idle:
                break;
            case EnemyState.Chase:
                ExecuteChaseState();
                break;
            case EnemyState.Attack:
                ExecuteAttackState();
                break;
            case EnemyState.Return:
                ExecuteReturnState();
                break;
        }
    }

    private void ExecuteChaseState()
    {
        if (playerTarget == null) return;

        agent.isStopped = false;
        agent.SetDestination(playerTarget.position);

        float distanceToPlayer = Vector3.Distance(transform.position, playerTarget.position);
        if (distanceToPlayer <= attackRange)
        {
            ChangeState(EnemyState.Attack);
        }
    }

    private void ExecuteAttackState()
    {
        if (playerTarget == null) return;

        agent.isStopped = true;

        Vector3 direction = (playerTarget.position - transform.position).normalized;
        direction.y = 0;
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        // Ejecuta el ataque y dispara la animación solo cuando el cooldown lo permite
        if (attackSystem.CanAttack())
        {
            if (enemyAnimator != null)
            {
                enemyAnimator.SetTrigger("Attack");
            }
            attackSystem.ExecuteAttack(playerTarget.gameObject);
        }

        float distanceToPlayer = Vector3.Distance(transform.position, playerTarget.position);
        if (distanceToPlayer > attackRange)
        {
            ChangeState(EnemyState.Chase);
        }
    }

    private void ExecuteReturnState()
    {
        agent.isStopped = false;
        agent.SetDestination(initialPosition);

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.2f)
        {
            ChangeState(EnemyState.Idle);
        }
    }

    private void ChangeState(EnemyState newState)
    {
        currentState = newState;
    }
}