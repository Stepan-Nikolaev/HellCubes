using System.Collections.Generic;
using UnityEngine;

#if UNITY_WEBGL && !UNITY_EDITOR
using YG;
#endif

namespace UserProgress
{
    public static class ProgressStore
    {
        private static string UserDataKey => "UserData";

        public static void AddCompletedLevel(int completedLevel)
        {
            var currentProgress = GetProgressData() ?? new ProgressData
            {
                CompletedLevels = new List<int>(),
                UnlockedLevels = new List<int>()
            };

            currentProgress.CompletedLevels.Add(completedLevel);
            currentProgress.UnlockedLevels.Add(completedLevel + 1);

            UpdateProgressData(currentProgress);
        }

        public static ProgressData GetProgressData()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            var json = YG2.saves.ProgressDataJson;
            if (string.IsNullOrEmpty(json))
                return null;
            return JsonUtility.FromJson<ProgressData>(json);
#else
            var dataStr = PlayerPrefs.GetString(UserDataKey);
            return JsonUtility.FromJson<ProgressData>(dataStr);
#endif
        }

        public static void UpdateProgressData(ProgressData data)
        {
            var json = JsonUtility.ToJson(data, true);

#if UNITY_WEBGL && !UNITY_EDITOR
            YG2.saves.ProgressDataJson = json;
            YG2.SaveProgress();
#else
            PlayerPrefs.SetString(UserDataKey, json);
            PlayerPrefs.Save();
#endif
        }

        public static void ResetProgressData()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            YG2.saves.ProgressDataJson = "";
            YG2.SaveProgress();
#else
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
#endif
        }

        public static void SetNotFirstLaunch(bool notFirstLaunch)
        {
            var userData = GetProgressData() ?? new ProgressData
            {
                CompletedLevels = new List<int>(),
                UnlockedLevels = new List<int> { 1 }
            };

            userData.NotFirstLaunch = notFirstLaunch;
            UpdateProgressData(userData);
        }
    }
}
