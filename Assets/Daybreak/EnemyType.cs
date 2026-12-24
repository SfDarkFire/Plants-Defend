using UnityEngine;

namespace Daybreak
{
    [CreateAssetMenu(menuName = "Daybreak/Enemy")]
    public sealed class EnemyType : ScriptableObject
    {
        public GameObject prefab;
        public int health, armor, bite;
        public float speed, biteDelay;
    }
}
