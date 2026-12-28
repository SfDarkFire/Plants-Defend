using System.Collections.Generic;
using UnityEngine;

namespace Daybreak
{
    // One-tick contacts are kept long enough for the view to draw them at low frame rates.
    public struct Link
    {
        public Vector3 start,end;
        public float life;
        public bool healing;
        public Walker source,target;
    }

    public sealed partial class Battle
    {
        public readonly List<Link> links=new();
        public const float DiveTransition=.7f;

        // A formation has a terrain contract. A restart rotates the two water lanes
        // independently of the four dry ones, without ever changing the wave asset.
        static int[] TerrainOrder(YardLevel map,IReadOnlyList<int> previous)
        {
            var order=new int[map.lanes];
            var slots=new List<int>();
            bool retry=previous!=null && previous.Count==map.lanes;
            foreach(bool water in new[]{false,true})
            {
                slots.Clear();
                for(int i=0;i<map.lanes;i++)
                    if(map.IsWater(i)==water)
                        slots.Add(i);
                int[] prior=retry?slots.ConvertAll(i=>previous[i]).ToArray():null;
                var rotation=ShuffleLanes(slots.Count,prior);
                for(int i=0;i<slots.Count;i++)
                    order[slots[i]]=retry?rotation[i]:slots[rotation[i]];
            }
            return order;
        }

        void LinkTo(int lane,float z,int targetLane,float targetZ,bool heal,Walker source=null,Walker target=null)
        {
            links.Add(new Link{start=level.Ground(lane,z)+Vector3.up*(heal?1.06f:1.43f),
                end=level.Ground(targetLane,targetZ)+Vector3.up*.87f,life=.28f,healing=heal,source=source,target=target});
        }

        bool Restore(Plant p)
        {
            Plant target=null;
            int missing=0;
            foreach(var q in plants)
            {
                if(Mathf.Abs(p.lane-q.lane)+Mathf.Abs(p.row-q.row)!=1) continue;
                int gap=q.type.health-q.hp;
                if(gap<=missing) continue;
                target=q;
                missing=gap;
            }
            if(target==null) return false;
            target.hp+=Mathf.Min(missing,p.type.healing);
            LinkTo(p.lane,p.z,target.lane,target.z,true);
            return true;
        }

        void Shock(Plant p, Walker first)
        {
            var second=First(first.lane,first.z,null,first);
            LinkTo(p.lane,p.z,first.lane,first.z,false,null,first);
            Damage(first,p.type.damage,p.type);
            if(second==null || second.z-first.z>p.type.radius) return;
            var third=First(second.lane,second.z,null,second,first);
            LinkTo(first.lane,first.z,second.lane,second.z,false,first,second);
            int bounce=Mathf.RoundToInt(p.type.damage*p.type.factor);
            Damage(second,bounce,p.type);
            if(third==null || third.z-second.z>p.type.radius) return;
            LinkTo(second.lane,second.z,third.lane,third.z,false,second,third);
            Damage(third,Mathf.RoundToInt(bounce*p.type.factor),p.type);
        }

        // Returns true only for the first contact of a piercing arrow.
        bool Contact(Pellet s,Walker e)
        {
            if(e.nets>0)
            {
                e.nets--;
                e.catchTime=.52f;
                return false;
            }
            if(s.source && s.source.ability==Botany.Flare)
                Burst(s.lane,e.z,s.source.radius,s.source);
            else
            {
                if(s.source && s.source.ability==Botany.Bubble)
                {
                    e.trapped=s.source.duration;
                    InterruptRush(e);
                    e.diving=0;
                    e.diveWait=e.type.waterPeriod;
                }
                if(s.source && s.source.ability==Botany.Sundew) e.dew=s.source.duration;
                Damage(e,s.damage,s.source);
                if(s.source && s.source.ability==Botany.Arrow && s.pierced==null)
                {
                    s.pierced=e;
                    s.damage=Mathf.RoundToInt(s.damage*s.source.factor);
                    return true;
                }
            }
            return false;
        }

        void Reveal()
        {
            foreach(var e in enemies)
            {
                e.lit=false;
                if(e.crossing || e.diving<=0 && !level.Foggy) continue;
                foreach(var p in plants)
                    if(p.type.ability==Botany.Beacon && p.silenced<=0 && p.z<=e.z &&
                       Mathf.Abs(p.lane-e.lane)<=1 && e.z-p.z<=p.type.radius)
                    {
                        e.lit=true;
                        break;
                    }
            }
        }

        void WaterMotion(Walker e,float dt,Plant target)
        {
            bool swimming=level.InPool(e.lane,e.z);
            if(e.type.trait==Trait.Row)
            {
                if(swimming && target==null && e.trapped<=0)
                {
                    e.stroke=Mathf.Repeat(e.stroke+dt/e.type.waterPeriod,1);
                    if(e.stroke<e.type.duration/e.type.waterPeriod) e.stride*=e.type.boost;
                }
                return;
            }
            if(e.type.trait!=Trait.Diver) return;
            if(!swimming) e.diving=0;
            else if(target!=null || e.z<level.PoolStart+1 || e.trapped>0)
            {
                e.diving=0;
                e.diveWait=e.type.waterPeriod;
            }
            else if(e.diving>0)
            {
                e.diving=Mathf.Max(0,e.diving-dt);
                if(e.diving<=0) e.diveWait=e.type.waterPeriod;
            }
            else if((e.diveWait-=dt)<=0) e.diving=e.type.duration;
            e.depth=Mathf.MoveTowards(e.depth,e.diving>0?1:0,dt/DiveTransition);
        }
    }
}
