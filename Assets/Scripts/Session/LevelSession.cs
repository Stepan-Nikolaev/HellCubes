using Config;
using UnityEngine;

namespace Session
{
    public class LevelSession : MonoBehaviour
    {
        public static LevelSession Instance { get; private set; }
        public LevelConfig SelectedLevel { get; private set; }
        public LevelResult LevelResult { get; private set; }
        public SessionMod Mod { get; private set; }
        public bool NeedOnboarding { get; private set; }

        void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void SetLevel(LevelConfig config) => SelectedLevel = config;
        public void SetMod(SessionMod mod) => Mod = mod;
        public void SetNeedOnboarding(bool needOnboarding) => NeedOnboarding = needOnboarding;
        
        public void ReportResult(LevelResult result) => LevelResult = result;
    }
}