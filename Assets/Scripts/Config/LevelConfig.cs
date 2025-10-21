using UnityEngine;

namespace Config
{
    [CreateAssetMenu(menuName = "Config/Levels")]
    public class LevelConfig : ScriptableObject
    {
        public int LevelId;
        public int[] availableColorsId;
        public int[] availableShapesId;
        public float secondsBetweenSpawn;
        public float speed;
        public float finishValue;
        public float startValue;
        public int direction;
    }
}