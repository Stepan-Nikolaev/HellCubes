using System.Linq;
using Analytics;
using Config;
using Onboarding;
using Session;
using UnityEngine;

public class LevelInitializer : MonoBehaviour
{
    [SerializeField] private Spawner _spawner;
    [SerializeField] private UserInput _userInputController;
    [SerializeField] private ColorLibrary _colorLibrary;
    [SerializeField] private ShapeLibrary _shapeLibrary;
    [SerializeField] private Timer _timer;
    [SerializeField] private OnboardingManager onboardingManager;

    public void Awake()
    {
        var session = LevelSession.Instance;
        var config = session?.SelectedLevel;
        
        if (config == null)
        {
            Debug.LogError("LevelConfig not selected! Returning to menu...");
            return;
        }

        ConfigurateLevel(config);

        AnalyticsService.LevelStart(config.LevelId);

        if (session.NeedOnboarding)
        {
            _spawner.SetOnboardingMode(true);
            _timer.SetOnboardingMod(true);
            onboardingManager.gameObject.SetActive(true);
            onboardingManager.StartOnboarding(StartLevel);
            
        }
        else
        {
            StartLevel();
        }
    }

    private void ConfigurateLevel(LevelConfig config)
    {
        var availableColors = _colorLibrary.colors
            .Where(x => config.availableColorsId.Contains(x.Id))
            .ToArray();
        var availableShapes = _shapeLibrary.shapes
            .Where(x => config.availableShapesId.Contains(x.Id))
            .ToArray();
        
        _spawner.SetSessionConfig(config, availableColors, availableShapes);
        _userInputController.SetSessionConfig(config, availableColors, availableShapes);
        _userInputController.SetMainFigureDefault();
        _timer.SetSessionConfig(config);
    }

    private void StartLevel()
    {
        onboardingManager.gameObject.SetActive(false);
        // var config = LevelSession.Instance?.SelectedLevel;
        
        _userInputController.StartSession();
        // _timer.SetSessionConfig(config);
        _timer.SetOnboardingMod(false);
        _spawner.SetOnboardingMode(false);
        onboardingManager.gameObject.SetActive(false);
    }
}
