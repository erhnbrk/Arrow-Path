using UnityEngine;

namespace ArrowPath.Player
{
    /// <summary>
    /// Data for each arrow type
    /// </summary>
    [System.Serializable]
    public class ArrowTypeData
    {
        public ArrowType arrowType;
        public string displayName;
        public string description;
        public int ricochetCount;
        public int maxRicochetCount;
        public Color color = Color.white;
        public GameObject prefabOverride; // Optional custom prefab
    }
}