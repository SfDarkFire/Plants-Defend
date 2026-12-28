using UnityEngine;

namespace Daybreak
{
    [CreateAssetMenu(menuName = "Daybreak/Level")]
    public sealed class YardLevel : ScriptableObject
    {
        public int lanes = 5, cells = 8;
        public float laneWidth = 2.8f, spacing = 2.45f, firstRow = 2.6f;
        public float spawn = 34, visibleFrom = 30, mowerAt = 1, home = -.8f;
        public int startEnergy = 100, pickupValue = 20;
        public float skyPeriod = 4, pickupRange = 1.75f, shotSpeed = 16;
        public PlantType[] plants;
        public Wave[] waves;
        public Wave schedule;
        public string title;
        public PlantType reward;
        public float firstSky = 1, lifetime = 10;
        public bool night, backyard;
        public Material mist;
        public bool Foggy => backyard && night;
        public float MistEdge => Z(3);
        public float PoolStart => firstRow-spacing*.5f;
        public float PoolEnd => PoolStart+cells*spacing;
        public bool InPool(int lane,float z) => IsWater(lane) && z>=PoolStart && z<=PoolEnd;
        public float WaterDepth(int lane,float z) => !InPool(lane,z) ? 0 :
            Mathf.SmoothStep(0,1,Mathf.Min(z-PoolStart,PoolEnd-z)/.9f);
        public int[] waterLanes = new int[0];
        public bool IsWater(int lane) => waterLanes!=null && System.Array.IndexOf(waterLanes,lane)>=0;
        public GameObject mower, shot, sun, marker, air;
        public float X(int lane) => (lane - (lanes - 1) * .5f) * laneWidth;
        public float Z(int row) => firstRow + row * spacing;
        public Vector3 Position(int lane, int row) => new Vector3(X(lane), 0, Z(row));

        public bool Cell(Vector3 position, out int lane, out int row)
        {
            lane = Mathf.RoundToInt(position.x / laneWidth + (lanes - 1) * .5f);
            row = Mathf.RoundToInt((position.z - firstRow) / spacing);
            return lane >= 0 && lane < lanes && row >= 0 && row < cells;
        }
    }
}
