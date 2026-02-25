using System.Collections;
using UnityEngine;

public class ProjectileController : MonoBehaviour
{
    [SerializeField] private float speed = 20f;
    [SerializeField] private float damage = 10f;
    [SerializeField] private float lifeTime = 5f;
    [SerializeField] private Faction ownerFaction;
    [SerializeField] private ElementalType elementalType = ElementalType.None;
    [SerializeField] private bool isHoming = false;
    [SerializeField] private float rotationSpeed = 5f;

    private Transform target;
    private Vector3 direction;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    public void Initialize(float damageAmount, float projectileSpeed, Faction faction, ElementalType element)
    {
        damage = damageAmount;
        speed = projectileSpeed;
        ownerFaction = faction;
        elementalType = element;
        direction = transform.forward;
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        isHoming = true;
    }

    private void Update()
    {
        if (isHoming && target != null)
        {
            Vector3 targetDir = (target.position - transform.position).normalized;
            direction = Vector3.Lerp(direction, targetDir, rotationSpeed * Time.deltaTime);
        }

        transform.position += direction * speed * Time.deltaTime;
        transform.LookAt(transform.position + direction);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (ownerFaction == Faction.Defender)
        {
            AlienController alien = other.GetComponent<AlienController>();
            if (alien != null && !alien.IsDead)
            {
                ApplyDamage(alien);
            }
        }
        else if (ownerFaction == Faction.Alien)
        {
            DefenderController defender = other.GetComponent<DefenderController>();
            if (defender != null && !defender.IsDead)
            {
                ApplyDamage(defender);
            }
        }

        if (!other.isTrigger)
        {
            Destroy(gameObject);
        }
    }

    private void ApplyDamage(AlienController alien)
    {
        float finalDamage = damage;
        
        if (elementalType != ElementalType.None)
        {
            ApplyElementalEffect(alien);
        }

        alien.TakeDamage(finalDamage);
        Destroy(gameObject);
    }

    private void ApplyDamage(DefenderController defender)
    {
        float finalDamage = damage;
        
        if (elementalType != ElementalType.None)
        {
            ApplyElementalEffect(defender);
        }

        defender.TakeDamage(finalDamage);
        Destroy(gameObject);
    }

    private void ApplyElementalEffect(AlienController alien)
    {
        float bonusDamage = 0f;
        switch (elementalType)
        {
            case ElementalType.Fire:
                bonusDamage = damage * 0.3f;
                break;
            case ElementalType.Ice:
                bonusDamage = damage * 0.2f;
                break;
            case ElementalType.Acid:
                bonusDamage = damage * 0.4f;
                break;
            case ElementalType.Lightning:
                bonusDamage = damage * 0.5f;
                break;
            case ElementalType.Void:
                bonusDamage = damage * 0.6f;
                break;
        }
        
        if (bonusDamage > 0)
        {
            alien.TakeDamage(bonusDamage);
        }
    }

    private void ApplyElementalEffect(DefenderController defender)
    {
        switch (elementalType)
        {
            case ElementalType.Fire:
                defender.ApplyStatusEffect(StatusEffectType.Burning, 5f, damage * 0.2f);
                break;
            case ElementalType.Ice:
                defender.ApplyStatusEffect(StatusEffectType.Frozen, 2f, damage * 0.1f);
                break;
            case ElementalType.Acid:
                defender.ApplyStatusEffect(StatusEffectType.Acid, 5f, damage * 0.3f);
                break;
            case ElementalType.Void:
                defender.ApplyStatusEffect(StatusEffectType.Void, 5f, damage * 0.4f);
                defender.IgnoreArmor(3f);
                break;
        }
    }
}
