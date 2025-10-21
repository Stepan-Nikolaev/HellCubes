using System.Collections.Generic;
using Config;
using Session;
using UnityEngine;
using UserProgress;

public class PoolLevels : MonoBehaviour
{
    [SerializeField] private Transform _container;
    [SerializeField] private ButtonChoiceLevelView _levelButtonPrefab;
    [SerializeField] private PoolLevelsConfig _poolLevelsConfig;
    [SerializeField] private GameObject menuChoiceOnboarding;

    private List<ButtonChoiceLevelView> _poolLevels = new List<ButtonChoiceLevelView>();
    private List<int> _unlockedLevelsId = new List<int>() { 1};
    private List<int> _completedLevelsId = new List<int>();
    

    private void Awake()
    {
        InitializeListLevels();
    }

    private void InitializeListLevels()
    {
        for(int i = 0; i < _poolLevelsConfig.levelConfigs.Length; i++)
        {
            var newLevel = Instantiate(_levelButtonPrefab, _container);
            
            _poolLevels.Add(newLevel);
            if (_poolLevelsConfig.levelConfigs.Length > i)
            {
                _poolLevels[i].SetLevelCharacteristics(i + 1, _poolLevelsConfig.levelConfigs[i]);
            }
            else
            {
                _poolLevels[i].SetLevelCharacteristics(i + 1, _poolLevelsConfig.levelConfigs[1]);
            }

            if (_unlockedLevelsId.Contains(i + 1))
            {
                _poolLevels[i].UnlockLevel();
            }

            if (_completedLevelsId.Contains(i + 1))
            {
                _poolLevels[i].PassedLevel();
            }
        }
    }

    public void SetUserProgress(IEnumerable<int> completedLevels, IEnumerable<int> unlockedLevels)
    {
        _completedLevelsId.AddRange(completedLevels);
        _unlockedLevelsId.AddRange(unlockedLevels);
    }

    public void ResetProgress()
    {
        _completedLevelsId = new List<int>();
        _unlockedLevelsId = new List<int>() { 1};
    }

    public void PassedLevel(int numberLevel)
    {
        _unlockedLevelsId.Add(numberLevel + 1);
        _completedLevelsId.Add(numberLevel);
    }
    
    public void ChooseLevel(LevelConfig levelConfig)
    {
        var userProgress = ProgressStore.GetProgressData();
        if (userProgress == null || !userProgress.NotFirstLaunch)
        {
            menuChoiceOnboarding.SetActive(true);
            ProgressStore.SetNotFirstLaunch(true);
        }
        else
        {
            LaunchLevel(false);
        }
        // SceneManager.LoadScene("CurrentLevel");
        LevelSession.Instance.SetLevel(levelConfig);
        // LevelSession.Instance.SetMod(SessionMod.Walkthrough);
        // LevelSession.Instance.SetNeedOnboarding(true);//todo Добавить здесь какое нибудь решение, которое будет спрашивать пользователя о том
        //хочет ли он обучение, и если да, пускать флоу по нужной ветке
    }
    
    public void LaunchLevel(bool needOnboarding)
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("CurrentLevel");
        // LevelSession.Instance.SetLevel(levelConfig);
        LevelSession.Instance.SetMod(SessionMod.Walkthrough);
        LevelSession.Instance.SetNeedOnboarding(needOnboarding);//todo Добавить здесь какое нибудь решение, которое будет спрашивать пользователя о том
        //хочет ли он обучение, и если да, пускать флоу по нужной ветке
    }
}
