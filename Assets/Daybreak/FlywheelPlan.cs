using UnityEngine;

namespace Daybreak
{
    [CreateAssetMenu(menuName="Daybreak/Flywheel")]
    public sealed class FlywheelPlan : ScriptableObject
    {
        public GameObject prefab;
        public Material effects;
        public EnemyType[] crew;
        public int health=16500;
        public float firstLift=10, betweenLifts=1.6f, firstCar=35, betweenCars=32;
        public float dropZ=28.35f, targetZ=39, targetHeight=4.8f;
        public float wake=3.6f, lift=5.6f, release=109f/30, hurl=6.9f, impact=148f/30;
        public float breakPanel=2.7f, breach=3.4f, shutdown=4.5f;
    }
}
