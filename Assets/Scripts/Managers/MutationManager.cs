using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ElementalType
{
    None,
    Fire,
    Ice,
    Lightning,
    Acid,
    Void
}

[System.Serializable]
public class MutationConfig
{
    public ElementalType element;
    public float damageMultiplier = 1.5f;
    public float attackSpeedMultiplier = 1.2f;
    public float moveSpeedBonus = 0.5f;
    public float healthBonus = 1.25f;
    public Color elementColor = Color.white;
    public string mutationName = "";
    public string description = "";
}

public class MutationManager : MonoBehaviour
{
    [Header("Mutation Settings")]
    [SerializeField] private bool mutationsActive = false;
    [SerializeField] private float mutationInterval = 30f;
    [SerializeField] private float mutationChance = 0.3f;

    [Header("Elemental Mutations")]
    [SerializeField] private List<MutationConfig> elementalMutations = new List<MutationConfig>();

    [Header("Size Mutations")]
    [SerializeField] private float sizeMultiplierMin = 1.2f;
    [SerializeField] private float sizeMultiplierMax = 2.5f;
    [SerializeField] private float sizeMutationChance = 0.2f;

    [Header("Speed Mutations")]
    [SerializeField] private float speedBonusMin = 0.3f;
    [SerializeField] private float speedBonusMax = 1.0f;
    [SerializeField] private float speedMutationChance = 0.25f;

    [Header("References")]
    [SerializeField] private GameManager gameManager;

    private float mutationTimer = 0f;

    private void Awake()
    {
        if (gameManager == null)
            gameManager = FindObjectOfType<GameManager>();

        InitializeElementalMutations();
    }

    private void InitializeElementalMutations()
    {
        elementalMutations.Clear();

        elementalMutations.Add(new MutationConfig
        {
            element = ElementalType.Fire,
            damageMultiplier = 1.5f,
            attackSpeedMultiplier = 1.1f,
            moveSpeedBonus = 0.3f,
            healthBonus = 1.2f,
            elementColor = new Color(1f, 0.4f, 0f),
            mutationName = "Infernal",
            description = "Deals fire damage and leaves burning effect"
        });

        elementalMutations.Add(new MutationConfig
        {
            element = ElementalType.Ice,
            damageMultiplier = 1.3f,
            attackSpeedMultiplier = 1.3f,
            moveSpeedBonus = 0.4f,
            healthBonus = 1.15f,
            elementColor = new Color(0.4f, 0.8f, 1f),
            mutationName = "Frost",
            description = "Slows targets and has chance to freeze"
        });

        elementalMutations.Add(new MutationConfig
        {
            element = ElementalType.Lightning,
            damageMultiplier = 1.6f,
            attackSpeedMultiplier = 1.5f,
            moveSpeedBonus = 0.6f,
            healthBonus = 1.1f,
            elementColor = new Color(1f, 1f, 0.2f),
            mutationName = "Storm",
            description = "Chain lightning attacks nearby units"
        });

        elementalMutations.Add(new MutationConfig
        {
            element = ElementalType.Acid,
            damageMultiplier = 1.4f,
            attackSpeedMultiplier = 1.0f,
            moveSpeedBonus = 0.2f,
            healthBonus = 1.4f,
            elementColor = new Color(0.4f, 1f, 0.2f),
            mutationName = "Corrosive",
            description = "Dissolves armor over time"
        });

        elementalMutations.Add(new MutationConfig
        {
            element = ElementalType.Void,
            damageMultiplier = 2.0f,
            attackSpeedMultiplier = 0.8f,
            moveSpeedBonus = 0.1f,
            healthBonus = 1.5f,
            elementColor = new Color(0.5f, 0f, 0.8f),
            mutationName = "Void",
            description = "Drains life and ignores armor"
        });
    }

    public void Initialize()
    {
        mutationsActive = false;
        mutationTimer = 0f;
    }

    public void ActivateMutations()
    {
        mutationsActive = true;
        MutateExistingAliens();
    }

    private void Update()
    {
        if (!mutationsActive || gameManager == null)
            return;

        mutationTimer += Time.deltaTime;

        if (mutationTimer >= mutationInterval)
        {
            mutationTimer = 0f;
            ApplyRandomMutations();
        }
    }

    private void MutateExistingAliens()
    {
        if (gameManager.Aliens == null)
            return;

        foreach (var alien in gameManager.Aliens)
        {
            if (alien != null)
            {
                ApplyMutationToAlien(alien);
            }
        }
    }

    private void ApplyRandomMutations()
    {
        if (gameManager.Aliens == null)
            return;

        foreach (var alien in gameManager.Aliens)
        {
            if (alien != null && Random.value < mutationChance)
            {
                ApplyMutationToAlien(alien);
            }
        }
    }

    public void ApplyMutationToAlien(AlienController alien)
    {
        if (alien == null || alien.HasMutation)
            return;

        alien.ApplyMutation(
            GetRandomElementalMutation(),
            GetRandomSizeMultiplier(),
            GetRandomSpeedBonus()
        );
    }

    private MutationConfig GetRandomElementalMutation()
    {
        if (elementalMutations == null || elementalMutations.Count == 0)
            return null;

        int index = Random.Range(0, elementalMutations.Count);
        return elementalMutations[index];
    }

    private float GetRandomSizeMultiplier()
    {
        if (Random.value < sizeMutationChance)
        {
            return Random.Range(sizeMultiplierMin, sizeMultiplierMax);
        }
        return 1f;
    }

    private float GetRandomSpeedBonus()
    {
        if (Random.value < speedMutationChance)
        {
            return Random.Range(speedBonusMin, speedBonusMax);
        }
        return 0f;
    }

    public MutationConfig GetMutationForElement(ElementalType element)
    {
        foreach (var mutation in elementalMutations)
        {
            if (mutation.element == element)
                return mutation;
        }
        return null;
    }

    public bool IsMutationsActive()
    {
        return mutationsActive;
    }

    public float GetMutationChance()
    {
        return mutationChance;
    }

    public void SetMutationChance(float chance)
    {
        mutationChance = Mathf.Clamp01(chance);
    }
}
