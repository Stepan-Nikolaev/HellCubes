using Analytics;
using Session;
using UnityEngine;
using UserProgress;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private LevelSession levelSession;
    [SerializeField] private PoolLevels poolLevels;

    // Вызывается из YandexSDKInitializer после загрузки облачных данных.
    // На других платформах вызывается сразу из Start().
    public void InitializeMenu()
    {
        AnalyticsService.SessionStart();

        var userProgress = ProgressStore.GetProgressData();
        if (userProgress != null)
        {
            poolLevels.SetUserProgress(userProgress.CompletedLevels, userProgress.UnlockedLevels);
        }
    }

    public void Start()
    {
#if !UNITY_WEBGL || UNITY_EDITOR
        // На WebGL инициализацию вызывает YandexSDKInitializer после загрузки SDK.
        // В редакторе и на других платформах — сразу.
        InitializeMenu();
#endif
    }

    public void ResetProgress()
    {
        ProgressStore.ResetProgressData();
        poolLevels.ResetProgress();
    }
}
