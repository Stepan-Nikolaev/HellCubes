using Shared.Model;
using UnityEngine;

namespace Config
{
    [CreateAssetMenu(menuName = "Config/Shapes")]
    public class ShapeLibrary : ScriptableObject
    {
        public ShapeEntity[] shapes;
    }
}