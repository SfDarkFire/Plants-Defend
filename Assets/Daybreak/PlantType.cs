using UnityEngine;

namespace Daybreak
{
    public enum Botany { Seed, Light, Guard, Frost, Flare, Thorns, Twins, Spore, Ink, Shield, Float, Arrow, Bubble, Nectar, Thunder, Beacon, Sundew, Cattail, Wind, Hazel, Rootpot, Rowan, Resin, Houseleek, Thistle, Firepoppy, Starleaf, Sparkcone, Pomegranate, Parasol, Lungwort }
    [CreateAssetMenu(menuName = "Daybreak/Plant")]
    public sealed class PlantType : ScriptableObject
    {
        public string title;
        public string description;
        public Sprite portrait;
        public Botany ability;
        public float firstProduction=3f, radius, duration, factor=1, secondDelay=.28f;
        [Min(0)] public float matureAfter;
        public int YieldAt(float age, int standard)
        {
            if (matureAfter <= 0) return standard;
            return Mathf.RoundToInt(standard * (age < matureAfter ? .5f : 1.5f));
        }
        public float SizeAt(float age) => matureAfter <= 0 ? 1 :
            Mathf.SmoothStep(.6f, 1, Mathf.InverseLerp(matureAfter - 1, matureAfter, age));
        public GameObject prefab;
        public int price, health, damage;
        public int healing;
        public float preparation;
        [Range(0,1)] public float bounceChance;
        public bool Lobbed => ability is Botany.Hazel or Botany.Rowan or Botany.Resin or Botany.Thistle or Botany.Firepoppy or Botany.Starleaf or Botany.Pomegranate;
        public float ReloadPhase => ability switch
        {
            Botany.Rowan or Botany.Lungwort => .83f,
            _ => .75f
        };

        // Match the visible release in the new rig to the combat timer. Retiming the
        // wind-up and recovery independently keeps the interval and the volley intact.
        public float AttackPhase(float elapsed,float duration)
        {
            float release=ability switch
            {
                Botany.Hazel => .45f,
                Botany.Sundew => .48f,
                Botany.Resin or Botany.Thistle or Botany.Firepoppy => .57f,
                Botany.Starleaf => .607f,
                Botany.Pomegranate => .579f,
                Botany.Lungwort => .732f,
                _ => 0
            };
            if(release==0) return Mathf.Clamp01(elapsed/duration);
            if(elapsed<secondDelay) return release*Mathf.Clamp01(elapsed/secondDelay);
            return Mathf.Lerp(release,1,Mathf.InverseLerp(secondDelay,duration,elapsed));
        }

        public bool Support => ability is Botany.Float or Botany.Rootpot;
        public GameObject projectile;
        public Vector3[] releases;
        public bool Aquatic => ability is Botany.Float or Botany.Arrow or Botany.Bubble or Botany.Cattail;
        [Min(.05f)] public float interval;
        public bool IsGenerator => ability==Botany.Light || (ability==Botany.Seed && damage==0);
    }
}
