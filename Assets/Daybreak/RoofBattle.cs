using System.Collections.Generic;
using UnityEngine;

namespace Daybreak
{
    // At spawn even the chimney is below the gutter. Only the last part of the climb
    // is visible. The actor turns onto the tiles before becoming a target.
    public static class RoofRoute
    {
        public const float LadderHeight=1.86f;
        public static float Duration(Walker e)=>e.type.trait==Trait.Stovemaker?4:2.6f;
        public static Vector3 Climb(YardLevel l,Walker e)
        {
            float duration=Duration(e);
            float t=Mathf.Clamp01(e.age/duration);
            float step=Mathf.Clamp01((e.age-(duration-.84f))/.84f);
            float z=Mathf.Lerp(l.spawn,l.visibleFrom,Mathf.SmoothStep(0,1,step));
            float hidden=e.type.trait==Trait.Stovemaker?6.6f:2.72f;
            float y=Mathf.Lerp(-hidden,LadderHeight+.1f,Mathf.Min(1,t/(1-.84f/duration)));
            // Step over the last rung, then drop onto the far tiles under gravity.
            if(step>0)
                y=Mathf.Lerp(LadderHeight+.1f,l.Surface(l.visibleFrom)+l.roofRise,step)
                    +.5f*9.81f*.84f*.84f*step*(1-step);
            return new Vector3(l.X(e.lane),y-l.roofRise,z);
        }
    }

    public sealed class RoofEffect
    {
        public int lane;
        public float z,time;
        public PlantType source;
        public bool Resin=>source.ability==Botany.Resin;
    }

    public sealed partial class Battle
    {
        public readonly List<RoofEffect> patches=new();

        void DecayRoof(float dt)
        {
            for(int i=patches.Count-1;i>=0;i--)
                if((patches[i].time-=dt)<=0)patches.RemoveAt(i);
        }

        static float Muzzle(Botany kind)=>kind switch
        {
            Botany.Twins=>1.04f, Botany.Spore=>.61f, Botany.Sundew=>1.21f, _=>.79f
        };

        bool HasLine(Plant p,Walker target) => !level.roof || p.type.Lobbed || p.type.ability==Botany.Thorns ||
            level.ClearLine(p.z,level.Surface(p.z)+SupportHeight(p)+Muzzle(p.type.ability),
                target.z,level.Surface(target.z)+1);

        public float ShotHeight(Pellet shot)
        {
            if(shot.boss)
            {
                float t=Mathf.Clamp01(shot.age/shot.flight);
                return Mathf.Lerp(shot.rise,shot.aim,t)+4*t*(1-t)*shot.arc;
            }
            if(shot.target==null)
                return Mathf.Lerp(shot.rise,shot.aim,Mathf.InverseLerp(shot.origin,shot.endpoint,shot.z));
            float end=shot.target.z;
            float aim=level.Surface(end)+(shot.target.type.trait==Trait.Stovemaker?2.45f:1);
            float u=Mathf.Clamp01(shot.age/shot.flight);
            float arc=shot.arc;
            // Each roof segment is linear. Clearing its endpoints with a concave
            // parabola clears every tile in between, even for a moving target.
            if(level.roof)
                for(int i=1;i<=2;i++)
                {
                    float f=Mathf.InverseLerp(shot.origin,end,level.Run*i);
                    if(f<=0 || f>=1)continue;
                    float gap=.45f-Mathf.Lerp(shot.rise,aim,f);
                    arc=Mathf.Max(arc,gap/(4*f*(1-f)));
                }
            return Mathf.Lerp(shot.rise,aim,u)+4*u*(1-u)*arc;
        }

        static void Regrow(Plant p,float dt)
        {
            p.recovery=Mathf.Max(0,p.recovery-dt);
            if(p.hp>=p.type.health || (p.rest+=dt)<p.type.interval)return;
            p.rest=0;
            p.hp=Mathf.Min(p.type.health,p.hp+p.type.healing);
            p.recovery=p.type.duration;
        }

        void RoofImpact(Pellet shot,Walker hit)
        {
            if(hit.nets>0){Contact(shot,hit);return;}
            var source=shot.source;
            if(source.ability==Botany.Resin)
            {
                float center=level.firstRow+Mathf.Round((hit.z-level.firstRow)/level.spacing)*level.spacing;
                RoofEffect patch=null;
                foreach(var mark in patches)
                    if(mark.Resin && mark.lane==hit.lane && Mathf.Abs(mark.z-center)<.01f){patch=mark;break;}
                if(patch==null)
                {
                    patch=new RoofEffect{source=source,lane=hit.lane,z=center};
                    patches.Add(patch);
                }
                patch.time=source.duration;
                hit.braked=true;
            }
            if(source.ability==Botany.Pomegranate)
            {
                Area(hit.lane,RowAt(hit.z),source);
                return;
            }
            if(source.ability!=Botany.Firepoppy){Contact(shot,hit);return;}

            patches.Add(new RoofEffect{source=source,lane=hit.lane,z=hit.z,time=source.duration});
            int row=RowAt(hit.z);
            for(int i=enemies.Count-1;i>=0;i--)
            {
                var e=enemies[i];
                if(e.crossing || e.z>level.visibleFrom || (e.diving>0 && !e.lit))continue;
                int distance=Mathf.Abs(e.lane-hit.lane)+Mathf.Abs(RowAt(e.z)-row);
                if(distance>1)continue;
                Damage(e,distance==0?shot.damage:Mathf.RoundToInt(shot.damage*source.factor),source);
            }
        }

        int RowAt(float z)=>Mathf.FloorToInt((z-level.firstRow)/level.spacing+.5f);

        bool RoofMotion(Walker e,Plant target,float dt)
        {
            e.tileHit=Mathf.Max(0,e.tileHit-dt);
            e.sticky=false;
            foreach(var patch in patches)
            {
                if(!patch.Resin || patch.lane!=e.lane || Mathf.Abs(e.z-patch.z)>level.spacing*.5f)continue;
                e.sticky=e.braked=true;
                e.stride*=patch.source.factor;
                break;
            }
            if(e.type.trait==Trait.Sweep)
            {
                if(e.sliding && target!=null)e.braked=true;
                e.sliding=!e.braked && target==null && e.z<=level.Run;
                if(e.sliding)e.stride*=e.type.boost;
            }
            if(e.type.trait!=Trait.Stovemaker)return false;
            e.biting=target!=null;
            if(e.hammer<=0)
            {
                if(target==null)return false;
                if(e.cooldown>0)return true;
                e.hammerTarget=target;
                e.cooldown=e.type.biteDelay;
            }
            float before=e.hammer;
            e.hammer+=dt;
            // Digging or losing the upper plant during wind-up leaves an empty
            // swing. The same hit cannot transfer to the support or a new plant.
            if(before<e.type.preparation && e.hammer>=e.type.preparation &&
                target!=null && target==e.hammerTarget)Bite(target,e.type.bite);
            if(e.hammer>=e.type.duration)
            {
                e.hammer=0;
                e.hammerTarget=null;
            }
            return true;
        }
    }
}
