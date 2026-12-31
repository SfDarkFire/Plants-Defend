using UnityEngine;

namespace Daybreak
{
    [System.Serializable]
    public struct Arrival
    {
        [Min(0)] public float delay;
        [Min(0)] public int lane;
        public EnemyType type;
        [Min(1)] public int count;
        [Min(0)] public float spacing;
    }

    [CreateAssetMenu(menuName = "Daybreak/Wave")]
    public sealed class Wave : ScriptableObject
    {
        [Tooltip("Seconds after the previous wave is cleared")]
        public float preparation;
        public Arrival[] arrivals;
        public float[] flags = new float[0];
        // Campaign levels use this budget. Authored arrivals remain a reference for tuning.
        public SpawnBudget budget;
        public bool UsesBudget => budget?.roster is {Length:>0};

        // Timed formations may overlap. Expand a copy, never mutate the shared asset.
        public Arrival[] Timeline()
        {
            var result = new System.Collections.Generic.List<Arrival>();
            foreach (var group in arrivals)
                for (int i=0;i<Mathf.Max(1,group.count);i++)
                    result.Add(new Arrival {type=group.type,lane=group.lane,delay=group.delay+i*group.spacing,count=1});
            result.Sort((a,b)=>a.delay.CompareTo(b.delay));
            return result.ToArray();
        }
    }
}
