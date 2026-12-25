using UnityEngine;

namespace Daybreak
{
    public enum Botany { Seed, Light, Guard, Frost, Flare, Thorns, Twins }
    [CreateAssetMenu(menuName = "Daybreak/Plant")]
    public sealed class PlantType : ScriptableObject
    {
        public string title;
        public string description;
        public Sprite portrait;
        public Botany ability;
        public float firstProduction=3f, radius, duration, factor=1, secondDelay=.28f;
        public GameObject prefab;
        public int price, health, damage;
        [Min(.05f)] public float interval;
        public bool IsGenerator => ability==Botany.Light || (ability==Botany.Seed && damage==0);
    }
}
