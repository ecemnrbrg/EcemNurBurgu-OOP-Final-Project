using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameMenu : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private DeliveryPoint market;
    [SerializeField] private LevelManager levels;
    [SerializeField] private GameObject startScreen;
    [SerializeField] private GameObject gameScreen;
    [SerializeField] private GameObject pauseScreen;
    [SerializeField] private GameObject upgradeScreen;
    [SerializeField] private GameObject gameOverScreen;
    [SerializeField] private GameObject comingSoonScreen;
    [SerializeField] private Text levelDoneText;
    [SerializeField] private Text finalScoreText;
    [SerializeField] private Text finalOrdersText;
    [SerializeField] private Text winScoreText;

    private static bool skipStartScreen;

    private void Start()
    {
        if (skipStartScreen)
        {
            skipStartScreen = false;
            Play();
        }
        else
        {
            ShowScreen(startScreen, 0f);
        }
    }

    private void Update()
    {
        if (gameScreen.activeSelf && !player.HasEnergy)
        {
            finalScoreText.text = $"{player.Score}";
            finalOrdersText.text = $"{market.CompletedOrders}";
            ShowScreen(gameOverScreen, 0f);
        }
        else if (gameScreen.activeSelf && levels.IsLevelDone)
        {
            FinishLevel();
        }
        else if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (gameScreen.activeSelf)
            {
                Pause();
            }
            else if (pauseScreen.activeSelf)
            {
                Play();
            }
        }
    }

    private void FinishLevel()
    {
        if (levels.IsLastLevel)
        {
            winScoreText.text = $"{player.Score}";
            ShowScreen(comingSoonScreen, 0f);
        }
        else
        {
            levelDoneText.text = $"Level {levels.LevelNumber} done!";
            ShowScreen(upgradeScreen, 0f);
        }
    }

    public void NextLevel()
    {
        levels.NextLevel();
        Play();
    }

    public void Play()
    {
        ShowScreen(gameScreen, 1f);
    }

    public void Pause()
    {
        ShowScreen(pauseScreen, 0f);
    }

    public void PlayAgain()
    {
        skipStartScreen = true;
        MainMenu();
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void ShowScreen(GameObject screen, float gameSpeed)
    {
        startScreen.SetActive(screen == startScreen);
        gameScreen.SetActive(screen == gameScreen);
        pauseScreen.SetActive(screen == pauseScreen);
        upgradeScreen.SetActive(screen == upgradeScreen);
        gameOverScreen.SetActive(screen == gameOverScreen);
        comingSoonScreen.SetActive(screen == comingSoonScreen);
        Time.timeScale = gameSpeed;
    }
}
