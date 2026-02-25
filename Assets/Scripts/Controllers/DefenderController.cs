using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum StatusEffectType
{
    None,
    Burning,
    Slowed,
    Poisoned,
    Acid,
    Frozen,
    Void
}

public class DefenderController : UnitController
{
    [Header("Defender Properties")]
    [SerializeField] private bool isHumanControlled = true;
    [SerializeField] private float defendRadius = 15f;
    [SerializeField] private bool autoAttack = true;

    [Header("Combat Settings")]
    [SerializeField] private GameObject weaponPrefab;
    [SerializeField] private Transform weaponMount;
    [SerializeField] private float weaponDamage = 25f;
    [SerializeField] private float weaponRange = 20f;
    [SerializeField] private float fireRate = 0.2f;

    [Header("Status Effects")]
    [SerializeField] private Dictionary<StatusEffectType, float> activeStatusEffects = new Dictionary<StatusEffectType, float>();

    [Header("AI Settings")]
    [SerializeField] private float aiUpdateInterval = 0.5f;
    [SerializeField] private float aiRetargetRadius = 40f;
    [SerializeField] private Vector3 wanderDestination;
    [SerializeField] private float wanderRadius = 20f;

    private float aiTimer = 0f;
    private float statusEffectTimer = 0f;
    private List<AlienController> enemiesInRange = new List<AlienController>();

    public bool IsHumanControlled => isHumanControlled;

    protected override void Awake()
    {
        base.Awake();
        faction = Faction.Defender;
    }

    private void Start()
    {
        GameManager gm = GameManager.Instance;
        if (gm != null)
        {
            isHumanControlled = gm.DefenderIsHuman;
        }
    }

    protected override void Update()
    {
        if (isDead)
            return;

        if (isHumanControlled)
        {
            UpdateHumanControl();
        }
        else
        {
            UpdateAIControl();
        }

        UpdateStatusEffects();
        UpdateAnimator();
    }

    private void UpdateHumanControl()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        if (h != 0 || v != 0)
        {
            Vector3 moveDir = new Vector3(h, 0, v).normalized;
            transform.position += moveDir * moveSpeed * speedMultiplier * Time.deltaTime;
        }

        if (Input.GetButton("Fire1"))
        {
            AttackNearestEnemy();
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            AttackNearestEnemy();
        }
    }

    private void UpdateAIControl()
    {
        if (autoAttack)
        {
            attackTimer -= Time.deltaTime;

            if (target == null || Vector3.Distance(transform.position, target.position) > aiRetargetRadius)
            {
                FindTarget();
            }

            if (target != null)
            {
                float distance = Vector3.Distance(transform.position, target.position);

                if (distance <= weaponRange)
                {
                    transform.LookAt(target);
                    if (attackTimer <= 0)
                    {
                        AttackWithWeapon();
                        attackTimer = attackCooldown;
                    }
                }
                else
                {
                    MoveTowardsTarget();
                }
            }
            else
            {
                Wander();
            }
        }
    }

    private void FindTarget()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null || gm.Aliens == null)
            return;

        enemiesInRange.Clear();
        foreach (var alien in gm.Aliens)
        {
            if (alien != null && Vector3.Distance(transform.position, alien.transform.position) <= aiRetargetRadius)
            {
                enemiesInRange.Add(alien);
            }
        }

        if (enemiesInRange.Count > 0)
        {
            enemiesInRange.Sort((a, b) => Vector3.Distance(transform.position, a.transform.position)
                .CompareTo(Vector3.Distance(transform.position, b.transform.position)));
            target = enemiesInRange[0].transform;
        }
        else
        {
            target = null;
        }
    }

    private void Wander()
    {
        aiTimer -= Time.deltaTime;
        if (aiTimer <= 0)
        {
            aiTimer = aiUpdateInterval;
            wanderDestination = transform.position + new Vector3(
                Random.Range(-wanderRadius, wanderRadius),
                0,
                Random.Range(-wanderRadius, wanderRadius)
            );
        }

        Vector3 direction = (wanderDestination - transform.position).normalized;
        direction.y = 0;
        transform.position += direction * moveSpeed * 0.5f * Time.deltaTime;
        transform.LookAt(wanderDestination);
    }

    private void AttackNearestEnemy()
    {
        FindTarget();
        if (target != null && Vector3.Distance(transform.position, target.position) <= weaponRange)
        {
            AttackWithWeapon();
        }
    }

    private void AttackWithWeapon()
    {
        if (weaponPrefab != null && weaponMount != null)
        {
            Vector3 direction = (target.position - transform.position).normalized;
            GameObject projectile = Instantiate(weaponPrefab, weaponMount.position, Quaternion.LookRotation(direction));
            
            ProjectileController projController = projectile.GetComponent<ProjectileController>();
            if (projController != null)
            {
                projController.Initialize(weaponDamage * damageMultiplier, 50f, faction, ElementalType.None);
            }
        }

        if (animator != null)
            animator.SetTrigger("Attack");
    }

    private void UpdateStatusEffects()
    {
        statusEffectTimer -= Time.deltaTime;
        
        List<StatusEffectType> expiredEffects = new List<StatusEffectType>();
        
        foreach (var effect in activeStatusEffects)
        {
            float remaining = effect.Value - Time.deltaTime;
            if (remaining <= 0)
            {
                expiredEffects.Add(effect.Key);
            }
            else
            {
                activeStatusEffects[effect.Key] = remaining;
                ApplyStatusEffectDamage(effect.Key);
            }
        }

        foreach (var expired in expiredEffects)
        {
            activeStatusEffects.Remove(expired);
        }

        if (activeStatusEffects.ContainsKey(StatusEffectType.Slowed))
        {
            moveSpeed = (GetBaseMoveSpeed() * 0.5f) * speedMultiplier;
        }
        else
        {
            moveSpeed = GetBaseMoveSpeed() * speedMultiplier;
        }
    }

    private void ApplyStatusEffectDamage(StatusEffectType type)
    {
        float dotDamage = 0f;
        
        switch (type)
        {
            case StatusEffectType.Burning:
                dotDamage = 2f;
                break;
            case StatusEffectType.Poisoned:
                dotDamage = 1.5f;
                break;
            case StatusEffectType.Acid:
                dotDamage = 3f;
                break;
            case StatusEffectType.Void:
                dotDamage = 4f;
                break;
        }

        if (dotDamage > 0)
        {
            currentHealth -= dotDamage * Time.deltaTime;
            if (currentHealth <= 0)
            {
                Die();
            }
        }
    }

    public void ApplyStatusEffect(StatusEffectType type, float duration, float initialDamage = 0)
    {
        if (isDead)
            return;

        activeStatusEffects[type] = duration;

        if (initialDamage > 0)
        {
            TakeDamage(initialDamage);
        }

        if (type == StatusEffectType.Frozen)
        {
            StartCoroutine(FrozenEffect(duration));
        }
    }

    private IEnumerator FrozenEffect(float duration)
    {
        float originalSpeed = moveSpeed;
        moveSpeed = 0;
        yield return new WaitForSeconds(duration);
        moveSpeed = originalSpeed;
    }

    private float GetBaseMoveSpeed()
    {
        return 6f;
    }

    public void IgnoreArmor(float duration)
    {
        StartCoroutine(IgnoreArmorRoutine(duration));
    }

    private IEnumerator IgnoreArmorRoutine(float duration)
    {
        yield return new WaitForSeconds(duration);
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
            gm.UnregisterDefender(this);
        }

        base.Die();
    }

    public bool HasStatusEffect(StatusEffectType type)
    {
        return activeStatusEffects.ContainsKey(type);
    }

    public Dictionary<StatusEffectType, float> GetActiveStatusEffects()
    {
        return new Dictionary<StatusEffectType, float>(activeStatusEffects);
    }
}
