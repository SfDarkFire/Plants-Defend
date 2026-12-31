using UnityEngine;

namespace Daybreak
{
    // One instance per pooled character. The actor owns its timing and world movement.
    public sealed class ActorSkin : MonoBehaviour
    {
        public Animator animator;
        public SkinnedMeshRenderer plates;
        public SkinnedMeshRenderer lantern;
        MaterialPropertyBlock paint;
        SkinnedMeshRenderer[] pieces;
        SkinnedMeshRenderer glass;
        Light flame;
        LineRenderer signal;
        float visibility = 1;
        int tint;
        static readonly int Pigment=Shader.PropertyToID("_BaseColor");
        static readonly int Arrival = Shader.PropertyToID("_Arrival");
        public void Emerge(float progress,int effect=0)
        {
            progress = Mathf.Clamp01(progress);
            if (progress == visibility && tint==effect) return;
            tint=effect;
            visibility = progress;
            pieces ??= GetComponentsInChildren<SkinnedMeshRenderer>(true);
            paint ??= new MaterialPropertyBlock();
            paint.Clear();
            paint.SetFloat(Arrival, progress);
            paint.SetColor(Pigment,tint==1 ? new Color(.32f,1.52f,2.4f) :
                tint==2 ? new Color(1.7f,1.24f,.56f) :
                tint==3 ? new Color(1.25f,.68f,1.55f) :
                tint==4 ? new Color(.52f,.42f,.5f) :
                tint==5 ? new Color(1.5f,1.4f,.55f) :
                tint==6 ? new Color(.22f,2.3f,2.65f) :
                tint==7 ? new Color(1.8f,1.15f,.78f) : Color.white);
            foreach (var piece in pieces)
            {
                piece.SetPropertyBlock(progress == 1 && effect==0 ? null : paint);
                piece.shadowCastingMode = progress < .5f ? UnityEngine.Rendering.ShadowCastingMode.Off :
                    UnityEngine.Rendering.ShadowCastingMode.On;
            }
        }
        static readonly int Glow = Shader.PropertyToID("_Harvest");
        static readonly int Wick = Shader.PropertyToID("_Glow");

        public void Lamp(bool burning)
        {
            if(!glass)
            {
                pieces ??= GetComponentsInChildren<SkinnedMeshRenderer>(true);
                glass=System.Array.Find(pieces,p=>p.name=="Glass");
                glass.updateWhenOffscreen=true;
                flame=new GameObject("Jade flame").AddComponent<Light>();
                flame.transform.SetParent(transform,false);
                flame.color=new Color(.12f,1,.91f);
                flame.range=2.15f;
                flame.intensity=.59f;
            }
            paint ??= new MaterialPropertyBlock();
            glass.GetPropertyBlock(paint);
            paint.SetFloat(Wick,burning ? 1 : 0);
            glass.SetPropertyBlock(paint);
            flame.enabled=burning && visibility>=.9f;
        }

        Transform[] payload;
        int released;

        public void Throw(Plant plant)
        {
            // In the studio the fruit travels with its joint until it shrinks away.
            // In combat the separate projectile takes over on the actual release tick.
            if(payload==null)
            {
                var bones=GetComponentInChildren<SkinnedMeshRenderer>().bones;
                string[] names=plant.type.ability switch
                {
                    Botany.Rowan => new[]{"Berry0","Berry1","Berry2"},
                    Botany.Hazel => new[]{"Nut"},
                    Botany.Sundew => new[]{"Dew"},
                    Botany.Lungwort => new[]{"Nectar"},
                    _ => new[]{"Shot"}
                };
                payload=System.Array.ConvertAll(names,name=>System.Array.Find(bones,b=>b.name==name));
            }
            float elapsed=plant.type.interval-plant.timer;
            float phase=plant.type.AttackPhase(elapsed,AttackDuration);
            Sample(Attack,phase);
            released=phase<plant.type.ReloadPhase ? payload.Length-plant.remaining : 0;
        }

        void LateUpdate()
        {
            // The animation writes a fresh pose every frame, including after a bite.
            for(int i=0;i<released;i++)payload[i].localScale=Vector3.one*.001f;
            for(int i=0;i<usedPlates;i++)stock[i].localScale=Vector3.one*.001f;
            for(int i=0;i<missing;i++)tiles[i].localScale=Vector3.one*.002f;
            if(flame && flame.enabled) flame.transform.position=glass.bounds.center;
        }

        // A violet diamond follows marked targets. The bell pulse and the
        // smaller halo over an interrupted attacker share the same pooled line.
        public void Signal(Material material,float height=0,float radius=0,bool mark=false,bool aqua=false)
        {
            if(radius<=0)
            {
                if(signal) signal.enabled=false;
                return;
            }
            if(!signal)
            {
                signal=new GameObject("Status").AddComponent<LineRenderer>();
                signal.transform.SetParent(transform,false);
                signal.sharedMaterial=material;
                signal.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                signal.receiveShadows=false;
                signal.useWorldSpace=false;
                signal.loop=true;
                signal.numCornerVertices=3;
            }
            if(signal.positionCount!=(mark ? 4 : 28))
            {
                signal.positionCount=mark ? 4 : 28;
                for(int i=0;i<signal.positionCount;i++)
                {
                    float a=2*Mathf.PI*i/signal.positionCount;
                    signal.SetPosition(i,new Vector3(Mathf.Sin(a),0,Mathf.Cos(a)));
                }
            }
            signal.enabled=true;
            signal.transform.localPosition=Vector3.up*height;
            signal.transform.localScale=Vector3.one*radius;
            signal.transform.localRotation=mark ? Quaternion.Euler(90,0,0) : Quaternion.identity;
            signal.widthMultiplier=.036f;
            paint ??= new MaterialPropertyBlock();
            paint.Clear();
            paint.SetColor(Pigment,aqua ? new Color(.04f,3,2.55f) : mark ? new Color(1.48f,.29f,2) : new Color(3f,1.1f,.12f));
            signal.SetPropertyBlock(paint);
        }

        Light flash;
        public void Flash(float phase)
        {
            if(phase<0)
            {
                if(flash)flash.enabled=false;
                return;
            }
            if(!flash)
            {
                var joint=System.Array.Find(GetComponentInChildren<SkinnedMeshRenderer>().bones,b=>b.name=="Signal");
                flash=new GameObject("Bobber beacon").AddComponent<Light>();
                flash.transform.SetParent(joint,false);
                flash.range=1.35f;
                flash.color=new Color(1,.26f,.06f);
            }
            flash.enabled=true;
            flash.intensity=phase*(2.5f-2*Mathf.Cos(phase*6*Mathf.PI));
        }

        public void Charge(float value)
        {
            if (!lantern) return;
            paint ??= new MaterialPropertyBlock();
            paint.Clear();
            paint.SetFloat(Glow, Mathf.Clamp01(value));
            lantern.SetPropertyBlock(paint);
        }
        Transform[] stock;
        int usedPlates;
        GameObject extra;
        public void WearPlate(Walker w)
        {
            if(w.addedArmor>0 && !extra)
            {
                // Use the rest pose so the initial stride or bite cannot shift the mounting point.
                const string spine="Rig/Root/Pelvis/Back";
                var rest=w.type.prefab.GetComponent<ActorSkin>().animator.transform.Find(spine);
                extra=Instantiate(w.plating.plate,animator.transform.Find(spine));
                extra.transform.localPosition=rest.InverseTransformPoint(new Vector3(0,1.09f,-.243f));
                extra.transform.localRotation=Quaternion.Inverse(rest.rotation);
            }
            if(extra)extra.SetActive(w.addedArmor>0);
        }
        public void Stock(int count)
        {
            if(stock==null)
            {
                var bones=GetComponentInChildren<SkinnedMeshRenderer>().bones;
                stock=new Transform[3];
                for(int i=0;i<3;i++)stock[i]=System.Array.Find(bones,b=>b.name=="Plate"+(2-i));
            }
            usedPlates=count;
        }

        Transform[] tiles;
        int missing;
        public void LostTiles(int count)
        {
            if(tiles==null)
            {
                var bones=GetComponentInChildren<SkinnedMeshRenderer>().bones;
                tiles=new Transform[3];
                for(int i=0;i<3;i++)tiles[i]=System.Array.Find(bones,t=>t.name=="Tile"+i);
            }
            missing=count;
        }

        public float deathDuration;
        public float AttackDuration { get; private set; }
        float walkLength, dashLength;

        // Both gaits cover the same distance per cycle, including on the shorter courier clip.
        public void Stride(float metresPerSecond,bool dash)
        {
            animator.speed=metresPerSecond*(dash ? dashLength : walkLength)/1.232f;
            Play(dash ? Dash : Walk);
        }

        public void Bite(float remaining,float interval)
        {
            // Some attack clips last longer than the interval. Each new bite starts at zero
            // even when there was no idle frame between the two hits.
            float duration=Mathf.Min(interval,AttackDuration);
            float elapsed=interval-remaining;
            if(elapsed<duration) Sample(Attack,elapsed/duration);
            else
            {
                animator.speed=1;
                Play(Idle);
            }
        }
        int current;
        public static readonly int Idle = Animator.StringToHash("Base Layer.Idle");
        public static readonly int Attack = Animator.StringToHash("Base Layer.Attack");
        public static readonly int Walk = Animator.StringToHash("Base Layer.Walk");
        public static readonly int Dash = Animator.StringToHash("Base Layer.Dash");
        public static readonly int Death = Animator.StringToHash("Base Layer.Death");

        void Awake()
        {
            foreach (var clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Attack") AttackDuration = clip.length;
                if (clip.name == "Walk") walkLength = clip.length;
                if (clip.name == "Dash") dashLength = clip.length;
            }
        }

        void OnEnable()
        {
            missing=usedPlates=released=0;
            if(extra)extra.SetActive(false);
            if(payload!=null)foreach(var joint in payload)joint.localScale=Vector3.one;
            if(stock!=null)foreach(var plate in stock)plate.localScale=Vector3.one;
            if(tiles!=null)foreach(var tile in tiles)tile.localScale=Vector3.one;
            current = 0;
            animator.speed = 1;
            if (plates) plates.enabled = true;
            if(flame) flame.enabled=false;
            if(signal) signal.enabled=false;
            Emerge(1);
            Charge(0);
            Flash(-1);
        }

        public void Sample(int state,float phase)
        {
            released=0;
            current=state;
            animator.speed=0;
            animator.Play(state,0,Mathf.Clamp01(phase));
            animator.Update(0);
        }

        public void Play(int state, bool restart = false)
        {
            released=0;
            if (state == current && !restart) return;
            current = state;
            animator.Play(state, 0, 0);
        }

        public void Guard(float remaining,float duration)
        {
            current=Attack;
            float phase=Mathf.Clamp01((duration-remaining)/AttackDuration);
            if(remaining<AttackDuration*.28f) phase=1-remaining/AttackDuration;
            else phase=Mathf.Min(.5f,phase);
            animator.speed=0;
            animator.Play(Attack,0,phase);
        }
    }
}
