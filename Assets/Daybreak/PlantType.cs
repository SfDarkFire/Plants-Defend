using UnityEngine;

namespace Daybreak
{
    [CreateAssetMenu(menuName = "Daybreak/Plant")]
    public sealed class PlantType : ScriptableObject
    {
        public string title;
        public GameObject prefab;
        public int price, health, damage;
        [Min(.05f)] public float interval;
        public bool IsGenerator => damage == 0;
    }
}
