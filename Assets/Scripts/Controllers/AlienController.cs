using System.Collections;
using UnityEngine;

public class AlienController : UnitController
{
    [Header("Alien Properties")]
    [SerializeField] private AlienType alienType = AlienType.Grunt;
    [SerializeField] private bool isRanged = false;
    [SerializeField] private float projectileSpeed = 20f;
    [SerializeField] private GameObject projectilePrefab;

    [Header("Mutation Properties")]
    [SerializeField] private bool hasMutation = false;
    [SerializeField] private ElementalType elementalType = ElementalType.None;
    [SerializeField] private MutationConfig currentMutation;
    [SerializeField] private float sizeMultiplier = 1f;

    [Header("AI Settings")]
    [SerializeField] private float detectionRange = 30f;
    [SerializeField] private float targetUpdateInterval = 1f;
    [SerializeField] private bool useRangedAttacks = false;

    private float targetUpdateTimer = 0f;

    public bool HasMutation => hasMutation;
    public AlienType AlienType => alienType;
    public ElementalType ElementalType => elementalType;

    protected override void Awake()
    {
        base.Awake();
        faction = Faction.Alien;
    }

    private void Start()
    {
        SetAlienTypeProperties();
    }

    public void Initialize(float speedMult, float healthMult, float damageMult, AlienType type)
    {
        alienType = type;
        ApplyMultipliers(speedMult, healthMult, damageMult);
        SetAlienTypeProperties();
    }

    private void SetAlienTypeProperties()
    {
        switch (alienType)
        {
            case AlienType.Grunt:
                maxHealth = 80f;
                moveSpeed = 4f;
                attackDamage = 15f;
                attackRange = 2f;
                attackCooldown = 1.2f;
                isRanged = false;
                detectionRange = 25f;
                break;

            case AlienType.Runner:
                maxHealth = 50f;
                moveSpeed = 8f;
                attackDamage = 10f;
                attackRange = 1.5f;
                attackCooldown = 0.8f;
                isRanged = false;
                detectionRange = 35f;
                break;

            case AlienType.Brute:
                maxHealth = 200f;
                moveSpeed = 2.5f;
                attackDamage = 30f;
                attackRange = 3f;
                attackCooldown = 2f;
                isRanged = false;
                detectionRange = 20f;
                break;

            case AlienType.Spitter:
                maxHealth = 40f;
                moveSpeed = 3f;
                attackDamage = 12f;
                attackRange = 15f;
                attackCooldown = 2.5f;
                isRanged = true;
                detectionRange = 30f;
                useRangedAttacks = true;
                break;

            case AlienType.Crawler:
                maxHealth = 60f;
                moveSpeed = 6f;
                attackDamage = 8f;
                attackRange = 1f;
                attackCooldown = 0.6f;
                isRanged = false;
                detectionRange = 20f;
                break;

            case AlienType.Elder:
                maxHealth = 350f;
                moveSpeed = 3.5f;
                attackDamage = 40f;
                attackRange = 4f;
                attackCooldown = 1.5f;
                isRanged = false;
                detectionRange = 40f;
                break;

            case AlienType.Mutant:
                maxHealth = 150f;
                moveSpeed = 5f;
                attackDamage = 25f;
                attackRange = 2.5f;
                attackCooldown = 1f;
                isRanged = false;
                detectionRange = 30f;
                hasMutation = true;
                break;
        }

        currentHealth = maxHealth;
    }

    protected override void Update()
    {
        if (isDead)
            return;

        attackTimer -= Time.deltaTime;
        targetUpdateTimer -= Time.deltaTime;

        if (targetUpdateTimer <= 0)
        {
            targetUpdateTimer = targetUpdateInterval;
            FindTarget();
        }

        if (target != null)
        {
            float distanceToTarget = Vector3.Distance(transform.position, target.position);

            if (isRanged && distanceToTarget <= attackRange)
            {
                currentState = UnitState.Attacking;
                TryAttack();
            }
            else if (!isRanged && distanceToTarget <= attackRange)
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

    protected override void FindTarget()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null || gm.Defenders == null)
            return;

        Transform closest = null;
        float closestDist = detectionRange;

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

        target = closest;
    }

    protected override void PerformAttack()
    {
        if (target == null)
            return;

        if (isRanged || useRangedAttacks)
        {
            PerformRangedAttack();
        }
        else
        {
            PerformMeleeAttack();
        }
    }

    private void PerformMeleeAttack()
    {
        DefenderController defender = target.GetComponent<DefenderController>();
        if (defender != null)
        {
            float finalDamage = attackDamage * damageMultiplier;
            
            if (hasMutation && currentMutation != null)
            {
                ApplyElementalEffect(defender);
            }

            defender.TakeDamage(finalDamage);

            if (animator != null)
                animator.SetTrigger("Attack");
        }
    }

    private void PerformRangedAttack()
    {
        if (projectilePrefab == null)
        {
            PerformMeleeAttack();
            return;
        }

        Vector3 direction = (target.position - transform.position).normalized;
        GameObject projectile = Instantiate(projectilePrefab, transform.position + direction * 1f, Quaternion.LookRotation(direction));
        
        ProjectileController projController = projectile.GetComponent<ProjectileController>();
        if (projController != null)
        {
            projController.Initialize(attackDamage * damageMultiplier, projectileSpeed, faction, elementalType);
        }

        if (animator != null)
            animator.SetTrigger("Attack");
    }

    private void ApplyElementalEffect(DefenderController defender)
    {
        if (currentMutation == null)
            return;

        switch (elementalType)
        {
            case ElementalType.Fire:
                defender.ApplyStatusEffect(StatusEffectType.Burning, 5f, 5f);
                break;
            case ElementalType.Ice:
                defender.ApplyStatusEffect(StatusEffectType.Slowed, 3f, 0.5f);
                break;
            case ElementalType.Acid:
                defender.ApplyStatusEffect(StatusEffectType.Acid, 5f, 3f);
                break;
            case ElementalType.Lightning:
                ApplyChainLightning();
                break;
            case ElementalType.Void:
                defender.ApplyStatusEffect(StatusEffectType.Void, 5f, 2f);
                defender.IgnoreArmor(5f);
                break;
        }
    }

    private void ApplyChainLightning()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null || gm.Defenders == null)
            return;

        var nearbyDefenders = gm.Defenders.FindAll(d => 
            d != null && Vector3.Distance(transform.position, d.transform.position) < 8f);

        for (int i = 0; i < Mathf.Min(nearbyDefenders.Count, 3); i++)
        {
            if (nearbyDefenders[i] != null)
            {
                nearbyDefenders[i].TakeDamage(attackDamage * damageMultiplier * 0.5f);
            }
        }
    }

    public void ApplyMutation(MutationConfig mutation, float sizeMult, float speedBonus)
    {
        if (mutation != null)
        {
            hasMutation = true;
            currentMutation = mutation;
            elementalType = mutation.element;

            attackDamage *= mutation.damageMultiplier;
            attackCooldown /= mutation.attackSpeedMultiplier;
            moveSpeed += mutation.moveSpeedBonus;
            maxHealth *= mutation.healthBonus;
            currentHealth = maxHealth;
        }

        if (sizeMult > 1f)
        {
            sizeMultiplier = sizeMult;
            transform.localScale *= sizeMult;
            attackRange *= sizeMult;
            maxHealth *= sizeMult;
            currentHealth = maxHealth;
        }

        if (speedBonus > 0)
        {
            moveSpeed += speedBonus;
        }

        UpdateAppearance();
    }

    private void UpdateAppearance()
    {
        if (hasMutation && currentMutation != null)
        {
            Renderer[] renderers = GetComponentsInChildren<Renderer>();
            foreach (var renderer in renderers)
            {
                renderer.material.color = currentMutation.elementColor;
            }
        }
    }

    public override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);
    }

    protected override void Die()
    {
        GameManager gm = GameManager.Instance;
        if (gm != null)
        {
            gm.UnregisterAlien(this);
        }

        base.Die();
    }
}
