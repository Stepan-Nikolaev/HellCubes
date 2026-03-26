// Централизованный сервис аналитики.
// На WebGL отправляет события в Яндекс Метрику через PluginYG2.
// В редакторе пишет в Debug.Log — удобно для проверки.

using UnityEngine;

#if UNITY_WEBGL && !UNITY_EDITOR
using YG;
#endif

namespace Analytics
{
    public static class AnalyticsService
    {
        private static float _levelStartTime;
        private static int _currentAttempt;
        private static int _currentLevelId = -1;

        // --- Сессия ---

        public static void SessionStart()
        {
            Send("session_start", "{}");
        }

        // --- Онбординг ---

        public static void OnboardingComplete()
        {
            Send("onboarding_complete", "{}");
        }

        // --- Уровни ---

        public static void LevelStart(int levelId)
        {
            // Если это новый уровень (не рестарт) — сбрасываем счётчик попыток
            if (levelId != _currentLevelId)
            {
                _currentLevelId = levelId;
                _currentAttempt = 1;
            }

            _levelStartTime = Time.realtimeSinceStartup;

            Send("level_start", $"{{\"level_id\":{levelId},\"attempt\":{_currentAttempt}}}");
        }

        public static void LevelComplete(int levelId)
        {
            var timeSec = Mathf.RoundToInt(Time.realtimeSinceStartup - _levelStartTime);
            Send("level_complete", $"{{\"level_id\":{levelId},\"attempt\":{_currentAttempt},\"time_sec\":{timeSec}}}");
        }

        public static void LevelFail(int levelId)
        {
            var timeSec = Mathf.RoundToInt(Time.realtimeSinceStartup - _levelStartTime);
            Send("level_fail", $"{{\"level_id\":{levelId},\"attempt\":{_currentAttempt},\"time_sec\":{timeSec}}}");
            _currentAttempt++;
        }

        public static void LevelRestart(int levelId)
        {
            Send("level_restart", $"{{\"level_id\":{levelId},\"attempt\":{_currentAttempt}}}");
        }

        // --- Внутренний метод отправки ---

        private static void Send(string eventName, string jsonParams)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            YG2.MetricaSend(eventName, jsonParams);
#else
            Debug.Log($"[Analytics] {eventName}: {jsonParams}");
#endif
        }
    }
}
