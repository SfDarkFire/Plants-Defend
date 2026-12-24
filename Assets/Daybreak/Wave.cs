using UnityEngine;

namespace Daybreak
{
    [System.Serializable]
    public struct Arrival
    {
        [Min(0)] public float delay;
        [Min(0)] public int lane;
        public EnemyType type;
    }

    [CreateAssetMenu(menuName = "Daybreak/Wave")]
    public sealed class Wave : ScriptableObject
    {
        [Tooltip("Seconds after the previous wave is cleared")]
        public float preparation;
        public Arrival[] arrivals;
    }
}
