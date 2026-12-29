using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using static Daybreak.ActorSkin;
using static Daybreak.RoofPairReview;

namespace Daybreak
{
    // Art review only. The show can be scrubbed in either direction without battle state.
    public sealed class MoonRoofCastReview : MonoBehaviour
    {
        public ActorSkin cone,star,guard,honey,conductor,pot;
        public Camera eye;
        public Transform seed,drop;
        public Material shade,glow;
        public float Seconds { get; private set; }
        public bool Paused { get; private set; }
        public Vector3 SeedOrigin { get; private set; }
        public Vector3 DropOrigin { get; private set; }

        public const float Period=30, Draw=10.72f, Launch=Draw+21f/30, Flight=1.36f;
        public const float Produce=16.48f, Release=Produce+25f/30;
        public static readonly float[] Poses={.82f,4.76f,7.36f,9.76f,12.05f,14.61f,17.62f,
            20.25f,23.12f,24.77f,26.88f,29.03f};
        static readonly int charge=Animator.StringToHash("Base Layer.Charge");
        static readonly int burst=Animator.StringToHash("Base Layer.Burst");
        static readonly int unfold=Animator.StringToHash("Base Layer.Open");
        static readonly int whistle=Animator.StringToHash("Base Layer.Whistle");
        static readonly Quaternion slope=Quaternion.Euler(-Pitch,0,0);
        ActorSkin[] cast;
        Transform[] shadows;
        Transform fuse,beacon,grain,nectar;
        Mesh flare;
        Transform[] lights;
        float idle;

        static float Ease(float a,float b,float t)=>Mathf.SmoothStep(0,1,(t-a)/(b-a));
        static Transform Pin(ActorSkin skin,string name)=>
            skin.GetComponentInChildren<SkinnedMeshRenderer>(true).bones.Single(b=>b.name==name);

        void Start()
        {
            cast=new[]{cone,star,guard,honey,conductor,pot};
            var widths=new[]{1.5f,1.58f,1.31f,1.53f,.91f,1.1f};
            shadows=new Transform[cast.Length];
            for(int i=0;i<cast.Length;i++)
            {
                cast[i].animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
                shadows[i]=Shadow(transform,cast[i].name+" shade",shade,widths[i],widths[i]*.78f);
            }
            fuse=Pin(cone,"Ember");
            beacon=Pin(conductor,"Beacon");
            grain=Pin(star,"Shot");
            nectar=Pin(honey,"Nectar");
            // Derive both joins from the animated rig at the last fully visible frame.
            PlaceStar();
            star.Sample(Attack,21f/42);
            SeedOrigin=grain.position;
            honey.transform.SetPositionAndRotation(new(0,0,3.8f),Quaternion.Euler(0,180,0));
            honey.Sample(Attack,25f/46);
            DropOrigin=nectar.position;
            CreateLights();
            Show(0);
        }

        void CreateLights()
        {
            // Reuse the additive falloff from the night boss, with no imported texture.
            flare=new Mesh {name="Firefly"};
            flare.vertices=new[]{new Vector3(-1,-1),new Vector3(-1,1),new Vector3(1,1),new Vector3(1,-1)};
            flare.triangles=new[]{0,1,2,2,3,0};
            flare.uv=new[]{new Vector2(-1,-1),new Vector2(-1,1),new Vector2(1,1),new Vector2(1,-1)};
            var amber=new Color(1.7f,.54f,.06f,.78f);
            flare.colors=new[]{amber,amber,amber,amber};
            lights=new Transform[26];
            for(int i=0;i<lights.Length;i++)
            {
                var go=new GameObject("Firefly",typeof(MeshFilter),typeof(MeshRenderer));
                go.GetComponent<MeshFilter>().sharedMesh=flare;
                var r=go.GetComponent<MeshRenderer>();
                r.sharedMaterial=glow;
                r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                r.receiveShadows=false;
                lights[i]=go.transform;
                lights[i].SetParent(transform,false);
            }
        }

        void OnDestroy(){if(flare)Destroy(flare);}
        void Glow(int i,Vector3 position,float r)
        {
            if(r<=.002f)return;
            lights[i].gameObject.SetActive(true);
            lights[i].SetPositionAndRotation(position,eye.transform.rotation);
            lights[i].localScale=Vector3.one*r;
        }

        public void Hold(float t){Paused=true;Show(t);}
        public void Resume()=>Paused=false;
        void Update()
        {
            var k=Keyboard.current;
            if(k!=null)
            {
                if(k.rKey.wasPressedThisFrame){Paused=false;Show(0);return;}
                if(k.spaceKey.wasPressedThisFrame)Paused=!Paused;
                for(int i=0;i<9;i++)
                    if(k[(Key)((int)Key.Digit1+i)].wasPressedThisFrame)Hold(Poses[i]);
                if(k.digit0Key.wasPressedThisFrame)Hold(Poses[10]);
            }
            if(!Paused)Show(Seconds+Time.deltaTime);
        }

        void View(Vector3 from,Vector3 to,float angle)
        {
            eye.transform.SetPositionAndRotation(from,Quaternion.LookRotation(to-from));
            eye.fieldOfView=angle;
        }
        void Pose(ActorSkin actor,int animation,float phase,float x=0,float yaw=180)
        {
            actor.transform.SetPositionAndRotation(new(x,0,3.8f),Quaternion.Euler(0,yaw,0));
            actor.Sample(animation,phase);
        }
        void PlaceStar()
        {
            pot.transform.SetPositionAndRotation(new(0,Surface(PotZ),PotZ),slope);
            star.transform.SetPositionAndRotation(pot.transform.position+slope*Vector3.up*.444f,Quaternion.identity);
        }

        void Show(float t)
        {
            Seconds=t=Mathf.Repeat(t,Period);
            idle=Mathf.Repeat(t*.5f,1);
            bool line=t<6 || t>=28;
            bool plant=t>=8.56f && t<13.36f;
            cone.gameObject.SetActive(line || t<8.56f);
            star.gameObject.SetActive(line || plant);
            guard.gameObject.SetActive(line || t>=13.36f && t<16);
            honey.gameObject.SetActive(line || t>=16 && t<19);
            conductor.gameObject.SetActive(t<6 || t>=19 && t<28);
            pot.gameObject.SetActive(plant);
            seed.gameObject.SetActive(t>=Launch && t<Launch+Flight);
            drop.gameObject.SetActive(t>=Release && t<18.88f);
            foreach(var light in lights)light.gameObject.SetActive(false);

            if(line)
            {
                bool wilt=t>=28.54f;
                float turn=t<6?Ease(2.4f,4.37f,t):0;
                for(int i=0;i<(t<6?5:4);i++)
                {
                    float x=(i-(t<6?2f:1.5f))*1.89f;
                    Pose(cast[i],wilt?Death:Idle,wilt?t-28.54f:idle,x,
                         Mathf.Lerp(180,270,turn)+x*5.7f);
                }
                View(new(.08f,1.64f,-3.69f),new(0,1.01f,3.8f),t<6?42:36);
                if(!wilt)Glow(0,fuse.position,.142f);
            }
            else if(t<8.56f)
            {
                float phase=(t-6.61f)/1.2f;
                Pose(cone,phase<0?Idle:burst,phase<0?idle:phase);
                View(new(.34f,1.19f,.32f),new(0,.762f,3.8f),33);
                if(phase<.745f)Glow(0,fuse.position,.142f+.257f*Ease(0,.64f,phase));
                float a=Mathf.Clamp01((t-7.391f)/.956f);
                if(a>0)
                {
                    Vector3 p=new(0,.646f,3.8f);
                    Glow(0,p-Vector3.forward*.46f,2.67f*(1-Ease(.06f,.451f,a)));
                    for(int i=1;i<lights.Length;i++)
                    {
                        float b=i*2.39996f;
                        var v=new Vector3(Mathf.Sin(b)*2.65f,.461f+i%7*.49f,Mathf.Cos(b)*2.65f);
                        Glow(i,p+v*a-Vector3.up*(3.25f*a*a),(.142f+.14f*(i%2))*(1-a));
                    }
                }
            }
            else if(plant)LaunchStar(t);
            else if(t<16)
            {
                float phase=(t-13.84f)/1.5f;
                Pose(guard,phase<0?Idle:unfold,phase<0?idle:phase);
                View(new(1.24f,1.36f,.12f),new(0,.838f,3.8f),35);
            }
            else if(t<19)
            {
                float phase=(t-Produce)*30/46;
                Pose(honey,phase<0?Idle:Attack,phase<0?idle:phase);
                View(new(-.584f,1.31f,.374f),new(.048f,.791f,3.8f),34);
                if(drop.gameObject.activeSelf)
                {
                    float u=Mathf.Clamp01((t-Release)/.715f);
                    drop.SetPositionAndRotation(DropOrigin+new Vector3(.273f*u,
                        .195f*4*u*(1-u)+(.185f-DropOrigin.y)*u,-.344f*u),Quaternion.Euler(0,180,0));
                    drop.localScale=Vector3.one*(1.254f*(1-Ease(18.6f,18.88f,t)));
                    Glow(0,drop.position-Vector3.forward*.071f,.223f*drop.localScale.x);
                }
            }
            else Signal(t);
            for(int i=0;i<cast.Length;i++)
            {
                var actor=cast[i];
                bool visible=actor.gameObject.activeSelf && t<29.54f && (actor!=star || !plant)
                    && (actor!=cone || t<7.67f || t>=28);
                Contact(shadows[i],actor,visible);
            }
        }

        void LaunchStar(float t)
        {
            PlaceStar();
            pot.Sample(Idle,idle);
            float chargeTime=(t-8.76f)/1.6f;
            if(t<Draw)
            {
                star.Sample(chargeTime is >=0 and <1?charge:Idle,chargeTime is >=0 and <1?chargeTime:idle);
                Glow(0,grain.position+Vector3.forward*.161f,.631f*Ease(0,.71f,chargeTime));
                View(new(-2.01f,1.136f,1.354f),star.transform.position+Vector3.up*.759f,39);
                return;
            }
            star.Sample(Attack,(t-Draw)*30/42);
            View(new(6.75f,2.351f,-1.62f),new(0,1.042f,.194f),42);
            if(!seed.gameObject.activeSelf)return;
            float u=(t-Launch)/Flight;
            var target=new Vector3(0,.46f,3.35f);
            var position=Vector3.Lerp(SeedOrigin,target,u)+Vector3.up*(2.036f*4*u*(1-u));
            var spin=Quaternion.Euler(0,182*u,594*u);
            seed.SetPositionAndRotation(position,spin);
            Glow(0,position+Vector3.right*.202f,.394f);
        }

        void Signal(float t)
        {
            if(t<22)
            {
                float z=1.98f-1.32f*(t-19);
                var p=new Vector3(0,Surface(z),z);
                var r=Quaternion.Euler(-Pitch*(1-Ease(-.321f,.321f,z)),0,0);
                conductor.transform.SetPositionAndRotation(p,r*Quaternion.Euler(0,180,0));
                conductor.Sample(Walk,Mathf.Repeat((t-19)*30/28,1));
                View(p+new Vector3(2.91f,1.43f,-3.3f),p+Vector3.up*1.066f,35);
                return;
            }
            if(t<24.26f)
            {
                float phase=(t-22.11f)/1.9f;
                Pose(conductor,whistle,phase);
                View(new(-1.986f,1.629f,.052f),new(-.184f,1.154f,3.8f),37);
                var point=beacon.position-Vector3.forward*.124f;
                float strength=Ease(.26f,.491f,phase)*(1-Ease(.57f,.785f,phase));
                Glow(0,point,.346f*strength);
            }
            else if(t<25.86f)
            {
                Pose(conductor,Attack,(t-24.324f)*30/28);
                View(new(1.668f,1.378f,-.161f),new(0,1.085f,3.59f),35);
            }
            else
            {
                Pose(conductor,Death,(t-25.98f)*30/33);
                View(new(-3.519f,2.131f,1.556f),new(0,.802f,4.35f),36);
            }
        }
    }
}
