using Session;
using UnityEngine;
using UserProgress;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private LevelSession levelSession;
    [SerializeField] private PoolLevels poolLevels;
    
    public void Start()
    {
        var userProgress = ProgressStore.GetProgressData();
        if (userProgress != null)
        {
            poolLevels.SetUserProgress(userProgress.CompletedLevels, userProgress.UnlockedLevels);
        }
        
        // if (LevelSession.Instance != null)
        // {
        //     if (LevelSession.Instance.LevelResult.Reason == LevelEndReason.Win)
        //     {
        //         poolLevels.PassedLevel(LevelSession.Instance.LevelResult.LevelId);
        //         // обновить прогресс: открыть следующий уровень, записать звёзды и т.д.
        //         //todo Добавить здесь или лучше всё таки ещё в предыдущей сцене запись прогресса игрока в префы
        //     }
        //
        //     // показать всплывашку: “Уровень пройден/провален”
        // }
    }

    public void ResetProgress()
    {
       ProgressStore.ResetProgressData();
       poolLevels.ResetProgress();
    }
}
