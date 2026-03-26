using Analytics;
using Config;
using Session;
using UnityEngine;
using UnityEngine.SceneManagement;
using UserProgress;

public class ControllerPassingLevel : MonoBehaviour
{
    // [SerializeField] private LevelInitializer _levelInitializer;
    [SerializeField] private Timer timer;
    [SerializeField] private MainFigure mainFigure;
    [SerializeField] private GameObject loseMenu;
    [SerializeField] private GameObject winMenu;
    [SerializeField] private GameObject controlButtons;
    [SerializeField] private GameObject pauseButton;
    [SerializeField] private PoolLevelsConfig poolLevels;
    private LevelSession _levelSession;

    public void Start()
    {
        _levelSession = LevelSession.Instance;
    }
    
    private void OnEnable()
    {
        mainFigure.LoseLevel += LoseLevel;
        timer.PassedLevel += PassedLevel;
    }

    private void OnDisable()
    {
        mainFigure.LoseLevel += LoseLevel;
        timer.PassedLevel -= PassedLevel;
    }

    public void PassedLevel()
    {
        Time.timeScale = 0;
        controlButtons.SetActive(false);
        pauseButton.SetActive(false);
        timer.gameObject.SetActive(false);
        winMenu.SetActive(true);
        
        _levelSession.ReportResult(new LevelResult()
        {
            Reason = LevelEndReason.Win,
            LevelId = _levelSession.SelectedLevel.LevelId
        });

        AnalyticsService.LevelComplete(_levelSession.SelectedLevel.LevelId);
        ProgressStore.AddCompletedLevel(_levelSession.SelectedLevel.LevelId);
    }

    public void LoseLevel()
    {
        Time.timeScale = 0;
        controlButtons.SetActive(false);
        pauseButton.SetActive(false);
        loseMenu.SetActive(true);

        AnalyticsService.LevelFail(_levelSession.SelectedLevel.LevelId);
    }

    public void ReloadLevel()
    {
        AnalyticsService.LevelRestart(_levelSession.SelectedLevel.LevelId);
        loseMenu.SetActive(false);
        controlButtons.SetActive(true);
        pauseButton.SetActive(true);
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1;
    }

    public void ToMainMenu()
    {
        _levelSession.ReportResult(new LevelResult()
        {
            Reason = LevelEndReason.Quit,
            LevelId = _levelSession.SelectedLevel.LevelId
        });
        
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }

    public void ToNextLevel()
    {
        if (poolLevels.TryGetNextLevelConfig(_levelSession.SelectedLevel.LevelId, out var levelConfig))
        {
            _levelSession.SetLevel(levelConfig);
            _levelSession.SetMod(SessionMod.Walkthrough);
            _levelSession.SetNeedOnboarding(false);
            winMenu.SetActive(false);
            controlButtons.SetActive(true);
            pauseButton.SetActive(true);
            timer.gameObject.SetActive(true);
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
            Time.timeScale = 1;
        }
        else
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
        }
    }
}
