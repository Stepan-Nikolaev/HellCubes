using System.Collections.Generic;
using UnityEngine;

namespace UserProgress
{
    public static class ProgressStore
    {
        private static string UserDataKey => "UserData";

        public static void AddCompletedLevel(int completedLevel)
        {
            var currentProgress = GetProgressData();

            if (currentProgress != null)
            {
                currentProgress.CompletedLevels.Add(completedLevel);
                currentProgress.UnlockedLevels.Add(completedLevel + 1);
            }
            else
            {
                currentProgress = new ProgressData()
                {
                    CompletedLevels = new List<int>() { completedLevel },
                    UnlockedLevels = new List<int>{completedLevel + 1}
                };
            }
            
            UpdateProgressData(currentProgress);
        }

        public static ProgressData GetProgressData()
        {
            var dataStr = PlayerPrefs.GetString(UserDataKey);
            
            var data = JsonUtility.FromJson<ProgressData>(dataStr);
            
            return data;
        }

        public static void UpdateProgressData(ProgressData data)
        {
            var dataStr = JsonUtility.ToJson(data, true);

            PlayerPrefs.SetString(UserDataKey, dataStr);
            
            PlayerPrefs.Save();
        }

        public static void ResetProgressData()
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
        }

        public static void SetNotFirstLaunch(bool notFirstLaunch)
        {
            var userData = GetProgressData();

            if (userData != null)
            {
                userData.NotFirstLaunch = notFirstLaunch;
            }
            else
            {
                userData = new ProgressData()
                {
                    CompletedLevels = new List<int>(),
                    UnlockedLevels = new List<int>{1}
                };
            }

            

            UpdateProgressData(userData);
            
            PlayerPrefs.Save();
        }
    }
}