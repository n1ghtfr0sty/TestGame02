using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("HUD Elements")]
    [SerializeField] private TextMeshProUGUI gameTimeText;
    [SerializeField] private TextMeshProUGUI waveText;
    [SerializeField] private TextMeshProUGUI defenderCountText;
    [SerializeField] private TextMeshProUGUI alienCountText;
    [SerializeField] private Slider mutationProgressBar;
    [SerializeField] private Image mutationProgressFill;

    [Header("Health Display")]
    [SerializeField] private Slider playerHealthSlider;
    [SerializeField] private TextMeshProUGUI playerHealthText;

    [Header("Menus")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject hudPanel;

    [Header("Game Over/Victory")]
    [SerializeField] private TextMeshProUGUI gameOverTitleText;
    [SerializeField] private TextMeshProUGUI gameOverStatsText;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;

    [Header("Settings")]
    [SerializeField] private Toggle defenderHumanToggle;
    [SerializeField] private Toggle alienHumanToggle;
    [SerializeField] private Button startGameButton;

    [Header("Mutation Alert")]
    [SerializeField] private GameObject mutationAlertPanel;
    [SerializeField] private TextMeshProUGUI mutationAlertText;
    [SerializeField] private float mutationAlertDuration = 5f;

    [Header("References")]
    [SerializeField] private GameManager gameManager;

    private float mutationAlertTimer = 0f;

    private void Awake()
    {
        if (gameManager == null)
            gameManager = FindObjectOfType<GameManager>();

        SetupButtonListeners();
    }

    private void Start()
    {
        ShowMainMenu();
    }

    private void Update()
    {
        if (gameManager == null)
            return;

        if (gameManager.CurrentState == GameState.Playing)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
            }
        }

        if (mutationAlertTimer > 0)
        {
            mutationAlertTimer -= Time.deltaTime;
            if (mutationAlertTimer <= 0 && mutationAlertPanel != null)
            {
                mutationAlertPanel.SetActive(false);
            }
        }
    }

    private void SetupButtonListeners()
    {
        if (startGameButton != null)
        {
            startGameButton.onClick.AddListener(OnStartGameClicked);
        }

        if (restartButton != null)
        {
            restartButton.onClick.AddListener(OnRestartClicked);
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.AddListener(OnMainMenuClicked);
        }

        if (defenderHumanToggle != null)
        {
            defenderHumanToggle.onValueChanged.AddListener(OnDefenderControlChanged);
        }

        if (alienHumanToggle != null)
        {
            alienHumanToggle.onValueChanged.AddListener(OnAlienControlChanged);
        }
    }

    public void ShowMainMenu()
    {
        HideAllPanels();
        
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);

        if (hudPanel != null)
            hudPanel.SetActive(false);
    }

    public void StartGame()
    {
        HideAllPanels();
        
        if (hudPanel != null)
            hudPanel.SetActive(true);
    }

    public void UpdateGameTime(float time)
    {
        if (gameTimeText != null)
        {
            int minutes = Mathf.FloorToInt(time / 60f);
            int seconds = Mathf.FloorToInt(time % 60f);
            gameTimeText.text = $"{minutes:00}:{seconds:00}";
        }

        if (mutationProgressBar != null && gameManager != null)
        {
            mutationProgressBar.value = gameManager.MutationProgress;
        }

        if (mutationProgressFill != null && gameManager != null)
        {
            float progress = gameManager.MutationProgress;
            if (progress >= 1f)
            {
                mutationProgressFill.color = Color.red;
            }
            else if (progress >= 0.8f)
            {
                mutationProgressFill.color = new Color(1f, 0.5f, 0f);
            }
            else
            {
                mutationProgressFill.color = Color.green;
            }
        }
    }

    public void UpdateWave(int wave)
    {
        if (waveText != null)
        {
            waveText.text = $"Wave {wave}";
        }
    }

    public void UpdateUnitCounts(int defenders, int aliens)
    {
        if (defenderCountText != null)
        {
            defenderCountText.text = $"Defenders: {defenders}";
        }

        if (alienCountText != null)
        {
            alienCountText.text = $"Aliens: {aliens}";
        }
    }

    public void UpdateMutationProgress(float progress)
    {
        if (mutationProgressBar != null)
        {
            mutationProgressBar.value = progress;
        }
    }

    public void UpdatePlayerHealth(float current, float max)
    {
        if (playerHealthSlider != null)
        {
            playerHealthSlider.maxValue = max;
            playerHealthSlider.value = current;
        }

        if (playerHealthText != null)
        {
            playerHealthText.text = $"{current:0}/{max:0}";
        }
    }

    public void ShowMutationAlert()
    {
        if (mutationAlertPanel != null)
        {
            mutationAlertPanel.SetActive(true);
            mutationAlertTimer = mutationAlertDuration;
        }

        if (mutationAlertText != null)
        {
            mutationAlertText.text = "WARNING: ALIENS ARE MUTATING!";
        }
    }

    public void ShowGameOver(bool victory)
    {
        HideAllPanels();

        if (victory)
        {
            if (victoryPanel != null)
            {
                victoryPanel.SetActive(true);
            }
            
            if (gameOverTitleText != null)
            {
                gameOverTitleText.text = "VICTORY!";
                gameOverTitleText.color = Color.green;
            }
        }
        else
        {
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }
            
            if (gameOverTitleText != null)
            {
                gameOverTitleText.text = "DEFEAT";
                gameOverTitleText.color = Color.red;
            }
        }

        if (gameOverStatsText != null)
        {
            gameOverStatsText.text = $"Waves Survived: {gameManager.CurrentWave}\n" +
                                    $"Time: {FormatTime(gameManager.GameTime)}";
        }
    }

    public void TogglePause()
    {
        if (gameManager == null)
            return;

        if (gameManager.CurrentState == GameState.Playing)
        {
            gameManager.PauseGame();
            ShowPauseMenu();
        }
        else if (gameManager.CurrentState == GameState.Paused)
        {
            gameManager.ResumeGame();
            HidePauseMenu();
        }
    }

    public void ShowPauseMenu()
    {
        if (pausePanel != null)
            pausePanel.SetActive(true);
    }

    public void HidePauseMenu()
    {
        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    private void HideAllPanels()
    {
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
        if (victoryPanel != null)
            victoryPanel.SetActive(false);
        if (pausePanel != null)
            pausePanel.SetActive(false);
        if (mutationAlertPanel != null)
            mutationAlertPanel.SetActive(false);
    }

    private void OnStartGameClicked()
    {
        if (defenderHumanToggle != null)
        {
            gameManager.SetDefenderControl(defenderHumanToggle.isOn);
        }

        if (alienHumanToggle != null)
        {
            gameManager.SetAlienControl(alienHumanToggle.isOn);
        }

        gameManager.StartGame();
        StartGame();
    }

    private void OnRestartClicked()
    {
        gameManager.StartGame();
        StartGame();
    }

    private void OnMainMenuClicked()
    {
        gameManager.ReturnToMenu();
    }

    private void OnDefenderControlChanged(bool isHuman)
    {
        if (gameManager != null)
        {
            gameManager.SetDefenderControl(isHuman);
        }
    }

    private void OnAlienControlChanged(bool isHuman)
    {
        if (gameManager != null)
        {
            gameManager.SetAlienControl(isHuman);
        }
    }

    private string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);
        return $"{minutes:00}:{seconds:00}";
    }

    public void OnResumeClicked()
    {
        TogglePause();
    }

    public void OnQuitClicked()
    {
        gameManager.QuitGame();
    }
}
