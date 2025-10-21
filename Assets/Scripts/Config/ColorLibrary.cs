using Shared.Model;
using UnityEngine;

namespace Config
{
    [CreateAssetMenu(menuName = "Config/Colors")]
    public class ColorLibrary : ScriptableObject
    {
        public ColorEntity[] colors;
    }
}