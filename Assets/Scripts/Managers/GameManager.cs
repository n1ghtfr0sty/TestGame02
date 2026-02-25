using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState
{
    Menu,
    Playing,
    Paused,
    GameOver,
    Victory
}

public enum Faction
{
    Defender,
    Alien
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game Settings")]
    [SerializeField] private float gameDuration = 1800f; // 30 minutes total
    [SerializeField] private float mutationTime = 900f; // 15 minutes
    [SerializeField] private int maxDefenders = 10;
    [SerializeField] private int maxAliens = 100;

    [Header("Game State")]
    [SerializeField] private GameState currentState = GameState.Menu;
    [SerializeField] private float gameTime = 0f;
    [SerializeField] private bool mutationsActive = false;
    [SerializeField] private int currentWave = 1;

    [Header("Player Settings")]
    [SerializeField] private bool defenderIsHuman = true;
    [SerializeField] private bool alienIsHuman = false;

    [Header("References")]
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private MutationManager mutationManager;
    [SerializeField] private UIManager uiManager;
    [SerializeField] private SpawnManager spawnManager;

    private List<DefenderController> defenders = new List<DefenderController>();
    private List<AlienController> aliens = new List<AlienController>();

    public GameState CurrentState => currentState;
    public float GameTime => gameTime;
    public float MutationTime => mutationTime;
    public bool MutationsActive => mutationsActive;
    public int CurrentWave => currentWave;
    public bool DefenderIsHuman => defenderIsHuman;
    public bool AlienIsHuman => alienIsHuman;
    public List<DefenderController> Defenders => defenders;
    public List<AlienController> Aliens => aliens;
    public float MutationProgress => Mathf.Clamp01(gameTime / mutationTime);

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (currentState == GameState.Playing)
        {
            StartGame();
        }
    }

    private void Update()
    {
        if (currentState == GameState.Playing)
        {
            gameTime += Time.deltaTime;

            if (!mutationsActive && gameTime >= mutationTime)
            {
                ActivateMutations();
            }

            if (gameTime >= gameDuration)
            {
                EndGame(true);
            }

            UpdateUI();
        }
    }

    public void StartGame()
    {
        currentState = GameState.Playing;
        gameTime = 0f;
        mutationsActive = false;
        currentWave = 1;

        if (waveManager != null)
            waveManager.StartWaves();

        if (mutationManager != null)
            mutationManager.Initialize();

        UpdateUI();
    }

    public void PauseGame()
    {
        if (currentState == GameState.Playing)
        {
            currentState = GameState.Paused;
            Time.timeScale = 0f;
        }
    }

    public void ResumeGame()
    {
        if (currentState == GameState.Paused)
        {
            currentState = GameState.Playing;
            Time.timeScale = 1f;
        }
    }

    public void EndGame(bool victory)
    {
        currentState = victory ? GameState.Victory : GameState.GameOver;
        
        if (uiManager != null)
            uiManager.ShowGameOver(victory);
    }

    public void RegisterDefender(DefenderController defender)
    {
        if (!defenders.Contains(defender))
        {
            defenders.Add(defender);
        }
    }

    public void UnregisterDefender(DefenderController defender)
    {
        defenders.Remove(defender);

        if (defenders.Count == 0 && currentState == GameState.Playing)
        {
            EndGame(false);
        }
    }

    public void RegisterAlien(AlienController alien)
    {
        if (!aliens.Contains(alien))
        {
            aliens.Add(alien);
        }
    }

    public void UnregisterAlien(AlienController alien)
    {
        aliens.Remove(alien);
    }

    public void SetDefenderControl(bool isHuman)
    {
        defenderIsHuman = isHuman;
    }

    public void SetAlienControl(bool isHuman)
    {
        alienIsHuman = isHuman;
    }

    public void NextWave()
    {
        currentWave++;
        if (waveManager != null)
        {
            waveManager.StartNextWave();
        }
    }

    private void ActivateMutations()
    {
        mutationsActive = true;
        
        if (mutationManager != null)
        {
            mutationManager.ActivateMutations();
        }

        if (uiManager != null)
        {
            uiManager.ShowMutationAlert();
        }
    }

    private void UpdateUI()
    {
        if (uiManager != null)
        {
            uiManager.UpdateGameTime(gameTime);
            uiManager.UpdateWave(currentWave);
            uiManager.UpdateUnitCounts(defenders.Count, aliens.Count);
            uiManager.UpdateMutationProgress(MutationProgress);
        }
    }

    public void ReturnToMenu()
    {
        currentState = GameState.Menu;
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
