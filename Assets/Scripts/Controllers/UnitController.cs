using System.Collections;
using UnityEngine;

public enum UnitState
{
    Idle,
    Moving,
    Attacking,
    Dead
}

public abstract class UnitController : MonoBehaviour
{
    [Header("Base Stats")]
    [SerializeField] protected float maxHealth = 100f;
    [SerializeField] protected float currentHealth = 100f;
    [SerializeField] protected float moveSpeed = 5f;
    [SerializeField] protected float attackDamage = 10f;
    [SerializeField] protected float attackRange = 2f;
    [SerializeField] protected float attackCooldown = 1f;
    [SerializeField] protected float attackTimer = 0f;

    [Header("State")]
    [SerializeField] protected UnitState currentState = UnitState.Idle;
    [SerializeField] protected Faction faction;
    [SerializeField] protected Transform target;
    [SerializeField] protected bool isDead = false;

    [Header("Components")]
    [SerializeField] protected Animator animator;
    [SerializeField] protected Rigidbody rb;
    [SerializeField] protected Collider unitCollider;

    protected float speedMultiplier = 1f;
    protected float damageMultiplier = 1f;
    protected float healthMultiplier = 1f;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public float MoveSpeed => moveSpeed * speedMultiplier;
    public UnitState CurrentState => currentState;
    public Faction Faction => faction;
    public bool IsDead => isDead;
    public Transform Target => target;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        unitCollider = GetComponent<Collider>();
        currentHealth = maxHealth;
    }

    protected virtual void Update()
    {
        if (isDead)
            return;

        attackTimer -= Time.deltaTime;

        if (target != null)
        {
            float distanceToTarget = Vector3.Distance(transform.position, target.position);
            
            if (distanceToTarget <= attackRange)
            {
                currentState = UnitState.Attacking;
                TryAttack();
            }
            else
            {
                currentState = UnitState.Moving;
                MoveTowardsTarget();
            }
        }
        else
        {
            currentState = UnitState.Idle;
            FindTarget();
        }

        UpdateAnimator();
    }

    protected virtual void FindTarget()
    {
        if (faction == Faction.Defender)
        {
            target = FindClosestAlien();
        }
        else
        {
            target = FindClosestDefender();
        }
    }

    protected Transform FindClosestAlien()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null || gm.Aliens == null)
            return null;

        Transform closest = null;
        float closestDist = Mathf.Infinity;

        foreach (var alien in gm.Aliens)
        {
            if (alien != null)
            {
                float dist = Vector3.Distance(transform.position, alien.transform.position);
                if (dist < closestDist)
                {
                    closestDist = dist;
                    closest = alien.transform;
                }
            }
        }

        return closest;
    }

    protected Transform FindClosestDefender()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null || gm.Defenders == null)
            return null;

        Transform closest = null;
        float closestDist = Mathf.Infinity;

        foreach (var defender in gm.Defenders)
        {
            if (defender != null)
            {
                float dist = Vector3.Distance(transform.position, defender.transform.position);
                if (dist < closestDist)
                {
                    closestDist = dist;
                    closest = defender.transform;
                }
            }
        }

        return closest;
    }

    protected virtual void MoveTowardsTarget()
    {
        if (target == null)
            return;

        Vector3 direction = (target.position - transform.position).normalized;
        direction.y = 0;

        transform.position += direction * MoveSpeed * Time.deltaTime;
        transform.LookAt(target);
    }

    protected virtual void TryAttack()
    {
        if (attackTimer <= 0 && target != null)
        {
            PerformAttack();
            attackTimer = attackCooldown;
        }
    }

    protected abstract void PerformAttack();

    protected virtual void UpdateAnimator()
    {
        if (animator != null)
        {
            animator.SetBool("IsMoving", currentState == UnitState.Moving);
            animator.SetBool("IsAttacking", currentState == UnitState.Attacking);
        }
    }

    public virtual void TakeDamage(float damage)
    {
        if (isDead)
            return;

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        isDead = true;
        currentState = UnitState.Dead;

        if (unitCollider != null)
            unitCollider.enabled = false;

        if (rb != null)
            rb.isKinematic = true;

        if (animator != null)
            animator.SetTrigger("Die");

        StartCoroutine(DeathSequence());
    }

    protected IEnumerator DeathSequence()
    {
        yield return new WaitForSeconds(3f);
        
        OnUnitDeath?.Invoke(gameObject);
        Destroy(gameObject);
    }

    public event System.Action<GameObject> OnUnitDeath;

    public void ApplyMultipliers(float speedMult, float healthMult, float damageMult)
    {
        speedMultiplier = speedMult;
        healthMultiplier = healthMult;
        damageMultiplier = damageMult;
        
        maxHealth *= healthMultiplier;
        currentHealth = maxHealth;
        attackDamage *= damageMultiplier;
    }

    public float GetCurrentHealthPercent()
    {
        return currentHealth / maxHealth;
    }
}
