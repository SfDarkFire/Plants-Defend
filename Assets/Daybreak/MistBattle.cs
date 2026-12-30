using UnityEngine;

namespace Daybreak
{
    public sealed partial class Battle
    {
        void DecayMist(float dt)
        {
            foreach(var p in plants) p.gust=Mathf.Max(0,p.gust-dt);
            foreach(var e in enemies)
            {
                e.dew=Mathf.Max(0,e.dew-dt);
                e.sonar=Mathf.Max(0,e.sonar-dt);
                e.cloud=Mathf.Max(0,e.cloud-dt);
            }
        }

        // Sight is separate from target acquisition. A sonar echo does not bring
        // a diver to the surface, and mist never changes a projectile's lane.
        public bool ClearAt(int lane,float z)
        {
            foreach(var p in plants)
            {
                if(p.silenced>0 || Mathf.Abs(p.lane-lane)>1 || z<p.z) continue;
                if(p.type.ability==Botany.Beacon && z-p.z<=p.type.radius) return true;
                if(p.gust>0 && z<=level.visibleFrom) return true;
            }
            return false;
        }

        public bool InCloud(Walker target)
        {
            foreach(var brewer in enemies)
            {
                if(brewer.cloud<=0 || brewer.lane!=target.lane)continue;
                if(brewer==target)return true;
                if(target.z<brewer.z || target.z>brewer.z+brewer.type.radius)continue;
                if(FirstBehind(brewer)==target)return true;
            }
            return false;
        }

        Walker FirstBehind(Walker front)
        {
            Walker next=null;
            foreach(var other in enemies)
                if(other!=front && !other.crossing && other.lane==front.lane && other.z>=front.z &&
                   (next==null || other.z<next.z))next=other;
            return next;
        }

        public float Visibility(Walker e)
        {
            if(!level.Foggy)return 1;
            if(e.crossing || e.z>level.visibleFrom)return 0;
            if(e.dew>0 || e.sonar>0 || ClearAt(e.lane,e.z))return 1;
            if(InCloud(e))return 0;
            return 1-Mathf.SmoothStep(0,1,(e.z-level.MistEdge)/level.spacing+.5f);
        }

        static void InterruptRush(Walker e)
        {
            if(e.type.trait!=Trait.Bobber || e.charge<=0)return;
            e.charge=0;
            e.rushed=true;
        }

        void Pulse(Plant p)
        {
            foreach(var e in enemies)
            {
                if(e.crossing || !level.InPool(e.lane,e.z))continue;
                e.sonar=p.type.duration;
                InterruptRush(e);
            }
        }

        void Gust(Plant p)
        {
            p.gust=p.type.duration;
            foreach(var e in enemies)
            {
                if(e.lane!=p.lane || e.z<p.z || e.z>level.visibleFrom || e.crossing || e.diving>0)continue;
                e.z=Mathf.Min(level.visibleFrom,e.z+p.type.radius);
                e.biting=false;
            }
        }

        void Lob(Plant plant)
        {
            var target=First(plant.lane,plant.z,plant.type);
            if(target==null && !AimRobot(plant))return;
            float lift=SupportHeight(plant);
            var offset=Vector3.up*lift;
            if(level.roof)offset=level.Tilt(plant.z)*offset;
            int index=plant.type.ability==Botany.Rowan?3-plant.remaining:0;
            offset+=plant.type.releases is {Length:>0} ? plant.type.releases[index] : Vector3.up*1.2f;
            float start=level.Surface(plant.z)+offset.y;
            float origin=plant.z+offset.z;
            int power=plant.type.damage*(plant.charged?2:1);
            plant.charged=false;
            plant.light=0;
            if(target==null){ShootRobot(plant,offset.x,start,origin,power);return;}
            shots.Add(new Pellet{source=plant.type,damage=power,lane=plant.lane,offset=offset.x,
                origin=origin,z=origin,target=target,rise=start,arc=plant.type.ability==Botany.Hazel?1.55f:2.55f,
                flight=.32f+(target.z-plant.z)/level.shotSpeed});
        }

        public float SupportHeight(Plant p) => !OnPad(p)?0:
            pads[p.lane,p.row].type.ability==Botany.Rootpot?.444f:.349f;

        // Only a successful direct impact can roll once. Never jump lanes or roll
        // against a replacement if the intended target disappeared in flight.
        bool FlyNut(Pellet s)
        {
            var hit=s.target;
            if(hit.hp<=0 || !enemies.Contains(hit)) return false;
            s.z=Mathf.Lerp(s.origin,hit.z,s.age/s.flight);
            if(s.age<s.flight)return true;
            if(hit.diving>0 && !hit.lit)return false;
            if(s.source.ability!=Botany.Hazel)
            {
                RoofImpact(s,hit);
                return false;
            }
            bool blocked=hit.nets>0;
            Contact(s,hit);
            if(s.bounced || blocked)return false;
            var next=First(s.lane,hit.z,s.source,hit);
            if(next==null || s.source.bounceChance<=0 ||
                (s.source.bounceChance<1 && Random.value>=s.source.bounceChance))return false;
            s.bounced=true;
            s.origin=s.z;
            s.rise=level.Surface(s.origin)+1;
            s.arc=.8f;
            s.target=next;
            s.age=0;
            s.flight=.22f+(next.z-s.origin)/level.shotSpeed;
            return true;
        }

        bool WoundedNeighbour(Walker musician,Walker other) =>
            other!=musician && !other.crossing && other.hp>0 && other.hp<other.type.health &&
            Mathf.Abs(other.lane-musician.lane)<=1 &&
            Mathf.Abs(other.z-musician.z)<=1.5f*level.spacing;

        bool MistAction(Walker e,Plant target,float dt)
        {
            if(e.trapped>0)return false;
            var type=e.type;
            switch(type.trait)
            {
                case Trait.Brewer:
                    if(!e.vented && e.z<=level.MistEdge)
                    {
                        e.vented=true;
                        e.vent=type.preparation;
                    }
                    if(e.vent<=0)return false;
                    float before=e.vent;
                    e.vent=Mathf.Max(0,e.vent-dt);
                    if(before>type.preparation*.6f && e.vent<=type.preparation*.6f)e.cloud=type.duration;
                    break;
                case Trait.Bobber:
                    if(!level.InPool(e.lane,e.z))
                    {
                        e.rushReady=false;
                        e.charge=0;
                        return false;
                    }
                    if(e.rushReady)
                    {
                        if(target==null)e.stride*=type.boost;
                        return false;
                    }
                    if(target!=null)
                    {
                        InterruptRush(e);
                        return false;
                    }
                    if(!e.rushed && e.charge<=0 && e.z<=type.radius)
                    {
                        foreach(var p in plants)
                            if(p.lane==e.lane && p.z<e.z){e.charge=type.preparation;break;}
                    }
                    if(e.charge<=0)return false;
                    e.charge=Mathf.Max(0,e.charge-dt);
                    if(e.charge<=0)e.rushed=e.rushReady=true;
                    break;
                case Trait.Organist:
                    e.ringDelay-=dt;
                    if(e.music<=0 && e.ringDelay<=0)
                    {
                        foreach(var other in enemies)
                            if(WoundedNeighbour(e,other))
                            {
                                e.music=type.duration;
                                e.ringDelay=type.ringInterval;
                                break;
                            }
                    }
                    if(e.music<=0)return false;
                    e.music=Mathf.Max(0,e.music-dt);
                    if(e.music<=0)
                        foreach(var other in enemies)
                        {
                            if(!WoundedNeighbour(e,other))continue;
                            other.hp=Mathf.Min(other.type.health,other.hp+type.healing);
                            LinkTo(e.lane,e.z,other.lane,other.z,true,e,other);
                        }
                    break;
                default:return false;
            }
            e.biting=false;
            e.stride=0;
            return true;
        }
    }
}
