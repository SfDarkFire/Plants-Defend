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
        public bool night, backyard, roof;
        public float roofRise;
        public PlantType initialPot;
        public int potRows;
        public FlywheelPlan finale;
        public float Run => spacing*5;
        public float Surface(float z) => roof ? Mathf.Clamp(Mathf.Min(z-Run,2*Run-z),-Run,0)*roofRise/Run : 0;
        public float Pitch(float z) => !roof ? 0 : Mathf.Atan(roofRise/Run)*Mathf.Rad2Deg*
            (Mathf.SmoothStep(0,1,(z-2*Run+.22f)/.44f)-Mathf.SmoothStep(0,1,(Run-z+.22f)/.44f));
        public Quaternion Tilt(float z) => Quaternion.Euler(Pitch(z),0,0);
        public Vector3 Ground(int lane,float z) => new(X(lane),Surface(z),z);

        public bool Aim(Ray ray,out int lane,out int row)
        {
            // Trace the two plantable planes in order. Never project through the ridge.
            lane=row=-1;
            float best=float.PositiveInfinity;
            for(int i=0;i<(roof?2:1);i++)
            {
                bool slope=i==1;
                var normal=slope?new Vector3(0,1,-roofRise/Run):Vector3.up;
                if(Vector3.Dot(ray.direction,normal)>=0 ||
                    !new Plane(normal,new Vector3(0,0,Run)).Raycast(ray,out float d) || d>=best)continue;
                var hit=ray.GetPoint(d);
                if(roof && (hit.z<Run)!=slope)continue;
                if(!Cell(hit,out int x,out int y))continue;
                best=d;lane=x;row=y;
            }
            return lane>=0;
        }

        // A straight shot must clear both corners of the piecewise-linear surface.
        public bool ClearLine(float start,float height,float end,float aim)
        {
            if(!roof)return true;
            for(int i=1;i<=2;i++)
            {
                float crest=i*Run;
                if(start<crest && end>crest && Mathf.Lerp(height,aim,(crest-start)/(end-start))<.14f)
                    return false;
            }
            return true;
        }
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
        public Vector3 Position(int lane, int row) => Ground(lane,Z(row));

        public bool Cell(Vector3 position, out int lane, out int row)
        {
            lane = Mathf.RoundToInt(position.x / laneWidth + (lanes - 1) * .5f);
            row = Mathf.RoundToInt((position.z - firstRow) / spacing);
            return lane >= 0 && lane < lanes && row >= 0 && row < cells;
        }
    }
}
