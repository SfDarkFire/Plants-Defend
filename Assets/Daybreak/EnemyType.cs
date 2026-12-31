using UnityEngine;

namespace Daybreak
{
    public enum Trait { Gardener, Armour, Courier, Apiarist, Potter, Lamp, Sleeper, Bell, Row, Diver, Net, Brewer, Bobber, Organist, Roofer, Sweep, Stovemaker, Riveter, Signalman }
    [CreateAssetMenu(menuName = "Daybreak/Enemy")]
    public sealed class EnemyType : ScriptableObject
    {
        public GameObject prefab;
        public Trait trait;
        [Min(1)] public int spawnCost=2;

        public bool CanEnter(YardLevel level,int lane)
        {
            if (!level.backyard) return true;
            if (trait==Trait.Row || trait==Trait.Gardener) return true;
            return level.IsWater(lane)==(trait==Trait.Diver || trait==Trait.Bobber);
        }
        public string title, description;
        public Sprite portrait;
        public float boost=1, radius;
        public float duration, ringInterval;
        public int splash, catches;
        public int healing;
        public float preparation;
        public float openAt, closeAt;
        public int tileHealth;
        public GameObject plate;
        public float waterPeriod, firstDive;
        public int health, armor, bite;
        public float speed, biteDelay;
        [Min(.1f)] public float reach = 1f;
    }
}
