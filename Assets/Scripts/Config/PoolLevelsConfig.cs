using System.Linq;
using UnityEngine;

namespace Config
{
    [CreateAssetMenu(menuName = "Config/PoolLevels")]
    public class PoolLevelsConfig : ScriptableObject
    {
        public LevelConfig[] levelConfigs;
        
        public bool TryGetNextLevelConfig(int currentLevelId, out LevelConfig nextLevelConfig)
        {
            nextLevelConfig = levelConfigs.FirstOrDefault(x => x.LevelId == currentLevelId + 1);

            return nextLevelConfig != null;
        }
    }
}