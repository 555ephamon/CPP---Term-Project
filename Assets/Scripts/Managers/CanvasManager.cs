using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class CanvasManager : MonoBehaviour
{
    private enum MenuType
    {
        MainMenu,
        SettingsMenu,
        CreditsMenu,
        PauseMenu,
        GameOverMenu,
        VictoryMenu,
        None
    }
    private UIAudio uiAudio;
    private GameEndAudio gameEndAudio;

    [Header("Main Menu UI Elements")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button creditsButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;    
    [SerializeField] private Button backButton;
    [SerializeField] private Button creditsBackButton;

    [Header("Pause Menu UI Elements")]
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button pauseMainMenuButton;
    [SerializeField] private Button pauseQuitButton;

    [Header("Game Over UI Elements")]
    [SerializeField] private Button restartButton;
    [SerializeField] private Button gameOverMainMenuButton;
    [SerializeField] private Button gameOverQuitButton;


    [Header("In-Game UI")]
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text scoreText;

    [Header("Menu References")]
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject creditsMenu;
    [SerializeField] private GameObject settingsMenu;
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject gameOverMenu;
    [SerializeField] private GameObject victoryMenu;
    [SerializeField] private GameObject menuTitle;
    [SerializeField] private GameObject menuBackground;

    [Header("Victory UI Elements")]
    [SerializeField] private Button victoryMainMenuButton;
    [SerializeField] private Button victoryQuitButton;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        uiAudio = GetComponent<UIAudio>();
        gameEndAudio = GetComponent<GameEndAudio>();

        Button[] allButtons =
        {
            startButton,
            creditsButton,
            settingsButton,
            quitButton,
            backButton,
            creditsBackButton,
            resumeButton,
            pauseMainMenuButton,
            pauseQuitButton,
            restartButton,
            gameOverMainMenuButton,
            gameOverQuitButton,
            victoryMainMenuButton,
            victoryQuitButton
        };

        foreach (Button button in allButtons)
        {
            if (button != null)
                button.onClick.AddListener(PlayButtonSound);
        }

        if (startButton)
            startButton.onClick.AddListener(() =>
            {
                PlayButtonSound();
                StartNewGame();
            });
        if (creditsButton)
            creditsButton.onClick.AddListener(() => SetMenu(MenuType.CreditsMenu));
        if (settingsButton)
            settingsButton.onClick.AddListener(() => SetMenu(MenuType.SettingsMenu));
        if (quitButton)
            quitButton.onClick.AddListener(QuitButtonClicked);
        if (backButton)
            backButton.onClick.AddListener(() => SetMenu(MenuType.MainMenu));        
        if (creditsBackButton)
            creditsBackButton.onClick.AddListener(() => SetMenu(MenuType.MainMenu));

        if (resumeButton)
            resumeButton.onClick.AddListener(() => SetMenu(MenuType.None));
        if (pauseMainMenuButton)
            pauseMainMenuButton.onClick.AddListener(() =>
            {
                Time.timeScale = 1f;
                PlaySoundAndLoadScene("Title");
            });

        if (pauseQuitButton)
            pauseQuitButton.onClick.AddListener(QuitButtonClicked);

        if (restartButton)
            restartButton.onClick.AddListener(StartNewGame);
        if (gameOverMainMenuButton)
            gameOverMainMenuButton.onClick.AddListener(() =>
            {
                Time.timeScale = 1f;
                PlaySoundAndLoadScene("Title");
            });
        if (gameOverQuitButton)
            gameOverQuitButton.onClick.AddListener(QuitButtonClicked);

        if (victoryMainMenuButton)
            victoryMainMenuButton.onClick.AddListener(() =>
            {
                Time.timeScale = 1f;
                PlaySoundAndLoadScene("Title");
            });

        if (victoryQuitButton)
            victoryQuitButton.onClick.AddListener(QuitButtonClicked);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameOver.AddListener(() =>
            {
                SetMenu(MenuType.GameOverMenu);
                if (gameEndAudio != null)
                    gameEndAudio.PlayGameOverMusic();
            });
            GameManager.Instance.OnVictory.AddListener(() =>
            {
                SetMenu(MenuType.VictoryMenu);
                if (gameEndAudio != null) gameEndAudio.PlayVictoryMusic();
            });
        }

        if (healthText && GameManager.Instance != null)
        {
            healthText.text = $"Health: {GameManager.Instance.health}";
            GameManager.Instance.OnHealthChanged.AddListener((health) => healthText.text = $"Health: {health}"); // Subscribe to the OnLivesChanged event
        }

        if (scoreText && GameManager.Instance != null)
        {
            scoreText.text = $"Score: {GameManager.Instance.score}";

            GameManager.Instance.OnScoreChanged.AddListener(
                (score) => scoreText.text = $"Score: {score}"
            );
        }

        SetMenu(MenuType.MainMenu);

    }

    // Update is called once per frame
    void Update()
    {
        if (!pauseMenu) return; //early return if pauseMenu is not assigned - this prevents input from being checked if the pauseMenu is not assigned. HINT: Think about where you can use this pattern to prevent other inputs from happening...

        if (Input.GetKeyDown(KeyCode.P))
        {
            if (pauseMenu.activeSelf)
            {
                SetMenu(MenuType.None);
            }
            else
            {
                SetMenu(MenuType.PauseMenu);
            }
        }
    }

    void QuitButtonClicked()
    {
    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
    #else
        Application.Quit();
    #endif
    }

    private void OnDestroy()
    {
        if (startButton)
            startButton.onClick.RemoveAllListeners();
        if (settingsButton)
            settingsButton.onClick.RemoveAllListeners();
        if (quitButton)
            quitButton.onClick.RemoveAllListeners();
        if (backButton)
            backButton.onClick.RemoveAllListeners();
        if (resumeButton)
            resumeButton.onClick.RemoveAllListeners();
        if (pauseMainMenuButton)
            pauseMainMenuButton.onClick.RemoveAllListeners();
        if (pauseQuitButton)
            pauseQuitButton.onClick.RemoveAllListeners();
        if(restartButton)
            restartButton.onClick.RemoveAllListeners();
        if (gameOverMainMenuButton)
            gameOverMainMenuButton.onClick.RemoveAllListeners();
        if (gameOverQuitButton)
            gameOverQuitButton.onClick.RemoveAllListeners();
        if (victoryMainMenuButton)
            victoryMainMenuButton.onClick.RemoveAllListeners();
        if (victoryQuitButton)
            victoryQuitButton.onClick.RemoveAllListeners();
        if (creditsButton)
            creditsButton.onClick.RemoveAllListeners();
        if (creditsBackButton)
            creditsBackButton.onClick.RemoveAllListeners();

        if (healthText && GameManager.Instance != null)
            GameManager.Instance.OnHealthChanged.RemoveAllListeners();
    }

    void SetMenu(MenuType type)
    {
        if (mainMenu) mainMenu.SetActive(type == MenuType.MainMenu);
        if (settingsMenu) settingsMenu.SetActive(type == MenuType.SettingsMenu);
        if (creditsMenu) creditsMenu.SetActive(type == MenuType.CreditsMenu);
        if (pauseMenu) pauseMenu.SetActive(type == MenuType.PauseMenu);
        if (gameOverMenu) gameOverMenu.SetActive(type == MenuType.GameOverMenu);
        if (victoryMenu) victoryMenu.SetActive(type == MenuType.VictoryMenu);

        if (menuTitle) menuTitle.SetActive(type == MenuType.MainMenu);

        if (menuBackground)
        {
            menuBackground.SetActive(type == MenuType.PauseMenu ||type == MenuType.GameOverMenu || type == MenuType.VictoryMenu);
        }

        Time.timeScale = (type == MenuType.PauseMenu || type == MenuType.GameOverMenu || type == MenuType.VictoryMenu) ? 0f : 1f;
    }
    void StartNewGame()
    {
        PlayButtonSound();
        Time.timeScale = 1f;
        GameManager.Instance.ResetGame();
        StartCoroutine(LoadSceneAfterSound("Game"));
    }
    private void PlayButtonSound()
    {
        if (uiAudio != null)
            uiAudio.PlayButtonClick();
    }

    private IEnumerator LoadSceneAfterSound(string sceneName)
    {
        yield return new WaitForSecondsRealtime(0.08f);
        SceneManager.LoadScene(sceneName);
    }

    private void PlaySoundAndLoadScene(string sceneName)
    {
        PlayButtonSound();
        StartCoroutine(LoadSceneAfterSound(sceneName));
    }


}