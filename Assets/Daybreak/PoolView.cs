using System.Collections.Generic;
using UnityEngine;

namespace Daybreak
{
    public sealed partial class YardView
    {
        public Renderer water;
        readonly MaterialPropertyBlock ripples=new();
        readonly List<Transform> air=new();
        readonly List<LineRenderer> arcs=new();
        static readonly int Climb=Animator.StringToHash("Base Layer.Climb");
        static readonly int Descend=Animator.StringToHash("Base Layer.Descend");
        static readonly int Stroke=Animator.StringToHash("Base Layer.Row");
        static readonly int Dive=Animator.StringToHash("Base Layer.Dive");
        static readonly int Swim=Animator.StringToHash("Base Layer.Swim");
        static readonly int Surface=Animator.StringToHash("Base Layer.Surface");
        static readonly int Catch=Animator.StringToHash("Base Layer.Catch");

        static readonly int Vent=Animator.StringToHash("Base Layer.Vent");
        static readonly int PrepareRush=Animator.StringToHash("Base Layer.Prepare");
        static readonly int Heal=Animator.StringToHash("Base Layer.Heal");
        float Height(Walker e)
        {
            if(level.roof)return e.crossing?RoofRoute.Climb(level,e).y:level.Surface(e.z);
            if(e.crossing) return FenceRoute.Position(0,e.age).y;
            if(!level.backyard) return 0;
            float depth=level.WaterDepth(e.lane,e.z);
            if(e.type.trait==Trait.Bobber)return -.74f*depth;
            if(e.type.trait==Trait.Row)
                return depth*(-.685f+.03f*Mathf.Sin(2*Mathf.PI*e.stroke));
            if(e.type.trait==Trait.Diver)
                return -.77f*depth-(e.lit || e.sonar>0 || e.dew>0?.11f:1.04f)*e.depth;
            return -.55f*depth;
        }

        bool PoolPose(ActorSkin skin,Walker e)
        {
            if(e.crossing)
            {
                if(e.age<FenceRoute.Summit) skin.Sample(Climb,Mathf.Repeat(e.age/.8f,1));
                else if(e.age<FenceRoute.Down) skin.Sample(ActorSkin.Walk,(e.age-FenceRoute.Summit)/(FenceRoute.Down-FenceRoute.Summit));
                else skin.Sample(Descend,Mathf.Repeat((e.age-FenceRoute.Down)/.8f,1));
            }
            else if(e.trapped>0) skin.Sample(ActorSkin.Idle,.32f);
            else if(e.vent>0)skin.Sample(Vent,1-e.vent/e.type.preparation);
            else if(e.music>0)skin.Sample(Heal,1-e.music/e.type.duration);
            else if(e.charge>0)skin.Sample(PrepareRush,1-e.charge/e.type.preparation);
            else if(e.type.trait==Trait.Bobber && !e.biting && level.InPool(e.lane,e.z))
                skin.Sample(e.rushReady?ActorSkin.Dash:Swim,Mathf.Repeat(e.age/(e.rushReady?.39f:1.2f),1));
            else if(e.catchTime>0) skin.Sample(Catch,1-e.catchTime/.8f);
            else if(e.type.trait==Trait.Diver && e.depth>0)
            {
                if(e.diving<=0) skin.Sample(Surface,1-e.depth);
                else if(e.depth<1) skin.Sample(Dive,e.depth);
                else skin.Sample(Swim,Mathf.Repeat(e.age/1.2f,1));
            }
            else if(e.type.trait==Trait.Row && !e.biting && level.InPool(e.lane,e.z))
                skin.Sample(Stroke,e.stroke);
            else return false;
            return true;
        }

        void ClearEffects()
        {
            foreach(var p in air) p.gameObject.SetActive(false);
            foreach(var line in arcs) line.enabled=false;
            if(water) water.SetPropertyBlock(null);
        }

        void Air(ref int n,Vector3 position,float diameter)
        {
            if(n==air.Count) air.Add(Object.Instantiate(level.air,root).transform);
            var drop=air[n++];
            drop.gameObject.SetActive(true);
            drop.position=position;
            drop.localScale=Vector3.one*diameter;
        }

        void DrawEffects(Battle round)
        {
            float t=round.TimeInWave;
            int n=0;
            if(water && level.backyard)
            {
                Vector4 hull=Vector4.zero,plant=Vector4.zero;
                foreach(var e in round.enemies)
                {
                    if(round.Visibility(e)<=0)continue;
                    float x=level.X(e.lane);
                    if(e.trapped>0) Air(ref n,new Vector3(x,Height(e)+1.08f,e.z),1.87f);
                    if(!level.InPool(e.lane,e.z)) continue;
                    if(hull.z==0 || e.type.trait==Trait.Row) hull=new Vector4(x,e.z,1-e.depth*.73f,0);
                    if(e.depth<=0) continue;
                    for(int i=0;i<7;i++)
                    {
                        float f=Mathf.Repeat(t+i*.17f,1.2f)/1.2f;
                        Air(ref n,new Vector3(x+.18f*Mathf.Sin(i+t*5),.03f+f*.42f,e.z-.6f+f*1.41f),
                            .166f*Mathf.Sin(f*Mathf.PI)*e.depth);
                    }
                }
                foreach(var p in round.plants)
                    if(level.IsWater(p.lane)) { plant=new Vector4(level.X(p.lane),p.z,1,0);break; }
                ripples.SetFloat("_PoolTime",t);
                ripples.SetFloat("_Night",level.Foggy?1:0);
                ripples.SetVector("_Boat",hull);
                ripples.SetVector("_Plant",plant);
                water.SetPropertyBlock(ripples);
            }
            for(int i=n;i<air.Count;i++) air[i].gameObject.SetActive(false);
            for(int i=0;i<round.links.Count;i++)
            {
                if(i==arcs.Count)
                {
                    var g=new GameObject("Garden link");
                    g.transform.SetParent(root,false);
                    var arc=g.AddComponent<LineRenderer>();
                    arc.sharedMaterial=signalPaint;
                    arc.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                    arc.positionCount=11;
                    arc.numCornerVertices=2;
                    arcs.Add(arc);
                }
                var line=arcs[i];
                var link=round.links[i];
                line.enabled=(link.source==null || round.Visibility(link.source)>0) &&
                    (link.target==null || round.Visibility(link.target)>0);
                if(!line.enabled)continue;
                line.widthMultiplier=.078f*link.life/.28f;
                pelletColor.SetColor(Pigment,link.healing?new Color(.15f,3,.43f):new Color(.17f,2.4f,5));
                line.SetPropertyBlock(pelletColor);
                for(int j=0;j<=10;j++)
                {
                    float f=j*.1f;
                    Vector3 offset=link.healing ? Vector3.up*(2.5f*f*(1-f)) :
                        new Vector3(.14f*Mathf.Cos(j*5+t*42),.2f*Mathf.Sin(j*9+t*42),0);
                    line.SetPosition(j,Vector3.Lerp(link.start,link.end,f)+(j==0||j==10?Vector3.zero:offset));
                }
            }
            for(int i=round.links.Count;i<arcs.Count;i++) arcs[i].enabled=false;
        }
    }
}
