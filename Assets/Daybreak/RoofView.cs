using System.Collections.Generic;
using UnityEngine;

namespace Daybreak
{
    public sealed partial class YardView
    {
        static readonly int Slide=Animator.StringToHash("Base Layer.Slide");
        static readonly int Shatter=Animator.StringToHash("Base Layer.Shatter");
        static readonly int Brace=Animator.StringToHash("Base Layer.Brace");
        static readonly int Recover=Animator.StringToHash("Base Layer.Recover");
        readonly List<Renderer> beads=new();
        Light furnace;
        Transform chimney;
        ActorSkin stoker;
        int used;

        void MoveMower(int lane,float z)
        {
            mowers[lane].SetPositionAndRotation(level.Ground(lane,z),level.Tilt(z));
        }

        bool RoofPose(ActorSkin skin,Walker e)
        {
            if(e.crossing)
            {
                float remaining=RoofRoute.Duration(e)-e.age;
                var t=skin.transform;
                t.rotation=Quaternion.Euler(Mathf.Lerp(level.Pitch(e.z),0,Mathf.Clamp01(remaining*3)),0,0)
                    *Quaternion.Euler(0,180,0);
                if(remaining>.84f && skin.animator.HasState(0,Climb))
                    skin.Sample(Climb,Mathf.Repeat(e.age/.8f,1));
                else skin.Sample(ActorSkin.Walk,Mathf.Repeat(e.age/.84f,1));
                if(e.type.trait==Trait.Stovemaker)Chimney(skin,e);
                return true;
            }
            if(e.type.trait==Trait.Stovemaker)
            {
                if(e.hammer>0)skin.Sample(ActorSkin.Attack,e.hammer/e.type.duration);
                else
                {
                    skin.animator.speed=e.biting?1:e.type.speed*e.stride/.557f;
                    skin.Play(e.biting?ActorSkin.Idle:ActorSkin.Walk);
                }
                Chimney(skin,e);
                return true;
            }
            if(e.type.trait==Trait.Roofer)
            {
                int lost=3-e.tiles;
                skin.LostTiles(e.tileHit>0?lost-1:lost);
                if(e.tileHit>0)
                {
                    skin.Sample(Shatter,(lost-e.tileHit/.43f)/3);
                    return true;
                }
                if(e.hit>0 && e.tiles>0 && !e.biting)
                {
                    skin.Sample(Brace,(.12f-e.hit)*3.2f);
                    return true;
                }
            }
            if(!e.sliding)return false;
            skin.Sample(Slide,Mathf.Repeat(e.age,1));
            return true;
        }

        // Shared pool for globules of sap, seed fragments and the chimney plume.
        void Bead(Vector3 position,Quaternion rotation,Vector3 scale,Color color,Material paint)
        {
            if(used==beads.Count)
            {
                var item=GameObject.CreatePrimitive(PrimitiveType.Sphere);
                item.name="Roof effect";
                var collider=item.GetComponent<Collider>();
                collider.enabled=false;
                Object.Destroy(collider);
                item.transform.SetParent(root,false);
                var part=item.GetComponent<Renderer>();
                part.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                beads.Add(part);
            }
            var bead=beads[used++];
            bead.gameObject.SetActive(true);
            bead.sharedMaterial=paint;
            bead.transform.SetPositionAndRotation(position,rotation);
            bead.transform.localScale=scale;
            pelletColor.SetColor(Pigment,color);
            bead.SetPropertyBlock(pelletColor);
        }

        void Chimney(ActorSkin skin,Walker e)
        {
            if(stoker!=skin)
            {
                stoker=skin;
                var bones=skin.GetComponentInChildren<SkinnedMeshRenderer>().bones;
                chimney=System.Array.Find(bones,b=>b.name=="Chimney");
                if(!furnace)furnace=new GameObject("Firebox").AddComponent<Light>();
                furnace.transform.SetParent(root,false);
                furnace.color=new Color(1,.26f,.035f);
                furnace.range=2.7f;
            }
            furnace.enabled=true;
            furnace.transform.position=skin.transform.TransformPoint(0,1.66f,1.13f);
            furnace.intensity=e.Open?6:.75f;
            for(int j=0;j<10;j++)
            {
                float age=Mathf.Repeat(e.age*.67f+j*.1f,1);
                var p=chimney.position+new Vector3(.91f*age+.109f*Mathf.Sin(age*11+e.age*2),
                    .16f+2.55f*age,.29f*age);
                Bead(p,Quaternion.identity,Vector3.one*(.31f+.46f*age)*(1-Mathf.SmoothStep(0,1,(age-.68f)/.32f)),
                    new Color(.37f,.4f,.48f),signalPaint);
            }
        }

        void HideRoofEffects()
        {
            if(furnace)furnace.enabled=false;
            foreach(var r in beads)r.gameObject.SetActive(false);
            used=0;
        }

        void DrawRoofEffects(Battle round)
        {
            used=0;
            if(furnace)furnace.enabled=false;
            foreach(var patch in round.patches)
            {
                var pos=level.Ground(patch.lane,patch.z);
                var q=level.Tilt(patch.z);
                if(level.InPool(patch.lane,patch.z))pos.y+=.08f;
                if(patch.Resin)
                {
                    for(int j=0;j<7;j++)
                    {
                        float a=j*Mathf.PI/3;
                        var offset=j==0?Vector3.zero:new Vector3(.69f*Mathf.Cos(a),0,.72f*Mathf.Sin(a));
                        var size=j==0?new Vector3(1.95f,.081f,2.1f):new Vector3(.8f,.096f,.88f);
                        Bead(pos+q*(offset+Vector3.up*.034f),q,size*Mathf.Min(1,patch.time*3),
                            new Color(1.58f,.39f+.045f*j,.018f),signalPaint);
                    }
                }
                else
                {
                    float t=1-patch.time/patch.source.duration;
                    bool wide=patch.source.ability is Botany.Sparkcone or Botany.Pomegranate;
                    int count=wide?24:12;
                    for(int i=0;i<count;i++)
                    {
                        float a=i*Mathf.PI*(wide?.25f:.5f)+.08f*(i/(count/3)-1);
                        var v=new Vector3(level.laneWidth*Mathf.Sin(a),0,level.spacing*Mathf.Cos(a));
                        var p=pos+v*t*(.79f+.1f*(i/(count/3)));
                        p.y=level.Surface(p.z)+1.4f*(1-t)+.65f*Mathf.Sin(Mathf.PI*t);
                        Bead(p,Quaternion.Euler(0,0,i*30+420*t),new Vector3(.125f,.245f,.125f),
                            new Color(3,.51f,.049f),signalPaint);
                    }
                }
            }
        }
    }
}
