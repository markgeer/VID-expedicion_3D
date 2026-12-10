using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [SerializeField] private float damageAmount = 10f;
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private GameObject impactVFX;
    [SerializeField] private AudioSource audioSource;

    private float nextAttackTime = 0f;

    public bool CanAttack() => Time.time >= nextAttackTime;

    public void ExecuteAttack(GameObject target)
    {
        if (Time.time < nextAttackTime) return;
        nextAttackTime = Time.time + attackCooldown;

        Debug.Log("ExecuteAttack sobre: " + target.name);

        Health targetHealth = target.GetComponentInParent<Health>();
        if (targetHealth == null)
        {
            Debug.LogWarning("'" + target.name + "' NO tiene el componente Health. Sin él no hay daño, VFX ni audio.");
            return;
        }

        targetHealth.TakeDamage(damageAmount);

        if (impactVFX != null)
            Instantiate(impactVFX, target.transform.position + Vector3.up, Quaternion.identity);
        else
            Debug.LogWarning("Impact VFX sin asignar en EnemyAttack.");

        if (audioSource == null)
            Debug.LogWarning("AudioSource sin asignar en EnemyAttack.");
        else if (audioSource.clip == null)
            Debug.LogWarning("El AudioSource no tiene AudioClip.");
        else
            audioSource.Play();
    }
}