using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class WaveConfig
{
    public int waveNumber;
    public int alienCount;
    public float spawnInterval = 2f;
    public float waveDuration = 60f;
    public float alienSpeedMultiplier = 1f;
    public float alienHealthMultiplier = 1f;
    public float alienDamageMultiplier = 1f;
    public int rangedAlienCount = 0;
    public AlienType[] alienTypes;
}

public enum AlienType
{
    Grunt,
    Runner,
    Brute,
    Spitter,
    Crawler,
    Elder,
    Mutant
}

public class WaveManager : MonoBehaviour
{
    [Header("Wave Configuration")]
    [SerializeField] private List<WaveConfig> waves = new List<WaveConfig>();
    [SerializeField] private int currentWaveIndex = 0;
    [SerializeField] private bool wavesActive = false;
    [SerializeField] private float timeBetweenWaves = 30f;

    [Header("Spawn Points")]
    [SerializeField] private Transform[] alienSpawnPoints;
    [SerializeField] private Transform[] defenderSpawnPoints;

    [Header("Prefabs")]
    [SerializeField] private GameObject[] alienPrefabs;
    [SerializeField] private GameObject defenderPrefab;

    [Header("References")]
    [SerializeField] private SpawnManager spawnManager;
    [SerializeField] private GameManager gameManager;

    private float waveTimer = 0f;
    private float spawnTimer = 0f;
    private int aliensSpawnedThisWave = 0;
    private int aliensRemaining = 0;
    private Coroutine waveCoroutine;

    private void Awake()
    {
        if (gameManager == null)
            gameManager = FindObjectOfType<GameManager>();

        InitializeDefaultWaves();
    }

    private void InitializeDefaultWaves()
    {
        waves.Clear();

        // Pre-mutation waves (0-15 minutes)
        for (int i = 1; i <= 10; i++)
        {
            WaveConfig wave = new WaveConfig
            {
                waveNumber = i,
                alienCount = 5 + (i * 3),
                spawnInterval = Mathf.Max(0.5f, 2f - (i * 0.1f)),
                waveDuration = 45f,
                alienSpeedMultiplier = 1f + (i * 0.05f),
                alienHealthMultiplier = 1f + (i * 0.1f),
                alienDamageMultiplier = 1f + (i * 0.08f),
                rangedAlienCount = Mathf.Min(i - 3, 3),
                alienTypes = new AlienType[] { AlienType.Grunt, AlienType.Runner }
            };
            waves.Add(wave);
        }

        // Post-mutation waves (15+ minutes) - harder
        for (int i = 11; i <= 20; i++)
        {
            WaveConfig wave = new WaveConfig
            {
                waveNumber = i,
                alienCount = 10 + (i * 4),
                spawnInterval = Mathf.Max(0.3f, 1.5f - (i * 0.08f)),
                waveDuration = 50f,
                alienSpeedMultiplier = 1.5f + ((i - 10) * 0.1f),
                alienHealthMultiplier = 2f + ((i - 10) * 0.2f),
                alienDamageMultiplier = 1.5f + ((i - 10) * 0.15f),
                rangedAlienCount = Mathf.Min(2 + (i - 10), 8),
                alienTypes = new AlienType[] { AlienType.Grunt, AlienType.Runner, AlienType.Brute, AlienType.Spitter, AlienType.Mutant }
            };
            waves.Add(wave);
        }
    }

    public void StartWaves()
    {
        wavesActive = true;
        currentWaveIndex = 0;
        StartWave(waves[0]);
    }

    public void StartNextWave()
    {
        currentWaveIndex++;

        if (currentWaveIndex < waves.Count)
        {
            StartCoroutine(DelayBetweenWaves());
        }
        else
        {
            // Generate infinite waves after predefined ones
            GenerateEndlessWave();
        }
    }

    private IEnumerator DelayBetweenWaves()
    {
        yield return new WaitForSeconds(timeBetweenWaves);
        StartWave(waves[currentWaveIndex]);
    }

    private void StartWave(WaveConfig config)
    {
        if (waveCoroutine != null)
            StopCoroutine(waveCoroutine);

        waveCoroutine = StartCoroutine(RunWave(config));
    }

    private IEnumerator RunWave(WaveConfig config)
    {
        waveTimer = 0f;
        spawnTimer = 0f;
        aliensSpawnedThisWave = 0;
        aliensRemaining = config.alienCount;

        while (aliensSpawnedThisWave < config.alienCount && wavesActive)
        {
            spawnTimer += Time.deltaTime;

            if (spawnTimer >= config.spawnInterval)
            {
                spawnTimer = 0f;
                SpawnAlien(config);
            }

            waveTimer += Time.deltaTime;

            if (waveTimer >= config.waveDuration && aliensRemaining <= config.alienCount / 2)
            {
                break;
            }

            yield return null;
        }

        // Wait for all aliens to be defeated before next wave
        while (gameManager.Aliens.Count > 0 && wavesActive)
        {
            yield return null;
        }

        if (wavesActive)
        {
            gameManager.NextWave();
        }
    }

    private void SpawnAlien(WaveConfig config)
    {
        if (alienSpawnPoints.Length == 0 || alienPrefabs.Length == 0)
            return;

        Transform spawnPoint = alienSpawnPoints[Random.Range(0, alienSpawnPoints.Length)];
        
        AlienType alienType = SelectAlienType(config);
        GameObject alienPrefab = GetAlienPrefab(alienType);

        if (alienPrefab != null && spawnManager != null)
        {
            GameObject alien = spawnManager.SpawnAlien(alienPrefab, spawnPoint.position, spawnPoint.rotation);
            
            AlienController alienController = alien.GetComponent<AlienController>();
            if (alienController != null)
            {
                alienController.Initialize(config.alienSpeedMultiplier, config.alienHealthMultiplier, config.alienDamageMultiplier, alienType);
            }

            aliensSpawnedThisWave++;
        }
    }

    private AlienType SelectAlienType(WaveConfig config)
    {
        if (config.alienTypes == null || config.alienTypes.Length == 0)
            return AlienType.Grunt;

        // Before mutations: mostly basic types
        if (!gameManager.MutationsActive)
        {
            float runnerChance = Random.value;
            if (runnerChance < 0.3f)
                return AlienType.Runner;
            return AlienType.Grunt;
        }

        // After mutations: include mutated and special types
        float roll = Random.value;
        
        if (config.rangedAlienCount > 0 && aliensSpawnedThisWave < config.rangedAlienCount)
        {
            if (roll < 0.15f)
                return AlienType.Spitter;
        }

        if (gameManager.MutationsActive)
        {
            if (roll < 0.1f)
                return AlienType.Mutant;
            if (roll < 0.2f)
                return AlienType.Elder;
            if (roll < 0.35f)
                return AlienType.Brute;
            if (roll < 0.5f)
                return AlienType.Crawler;
        }

        if (roll < 0.6f)
            return AlienType.Runner;
        
        return AlienType.Grunt;
    }

    private GameObject GetAlienPrefab(AlienType type)
    {
        if (alienPrefabs == null || alienPrefabs.Length == 0)
            return null;

        int index = (int)type % alienPrefabs.Length;
        return alienPrefabs[index];
    }

    private void GenerateEndlessWave()
    {
        int waveNum = currentWaveIndex + 1;
        
        WaveConfig endlessWave = new WaveConfig
        {
            waveNumber = waveNum,
            alienCount = 30 + (waveNum * 5),
            spawnInterval = 0.2f,
            waveDuration = 60f,
            alienSpeedMultiplier = 3f + (waveNum * 0.2f),
            alienHealthMultiplier = 5f + (waveNum * 0.5f),
            alienDamageMultiplier = 3f + (waveNum * 0.3f),
            rangedAlienCount = 5 + waveNum,
            alienTypes = new AlienType[] { AlienType.Grunt, AlienType.Runner, AlienType.Brute, AlienType.Spitter, AlienType.Crawler, AlienType.Mutant, AlienType.Elder }
        };

        StartWave(endlessWave);
    }

    public Transform GetRandomDefenderSpawnPoint()
    {
        if (defenderSpawnPoints.Length == 0)
            return null;
        return defenderSpawnPoints[Random.Range(0, defenderSpawnPoints.Length)];
    }

    public WaveConfig GetCurrentWaveConfig()
    {
        if (currentWaveIndex < waves.Count)
            return waves[currentWaveIndex];
        return null;
    }

    public void StopWaves()
    {
        wavesActive = false;
        if (waveCoroutine != null)
            StopCoroutine(waveCoroutine);
    }
}
