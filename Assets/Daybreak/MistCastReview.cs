using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using static Daybreak.ActorSkin;

namespace Daybreak
{
    // Review only. All positions, effects and poses can be reconstructed at an arbitrary time.
    public sealed class MistCastReview : MonoBehaviour
    {
        public ActorSkin cattail, windflower, hazel, rootpot, bobber, organist;
        public Camera eye;
        public Renderer water;
        public float Seconds {get; private set;}
        public bool Paused {get; private set;}
        public const float Ladder=17, Pool=27, Duration=35;
        public const float Lawn=-4.2f, Canal=-1.4f, Soil=.444f;
        public Transform Nut {get; private set;}
        public Transform Signal {get; private set;}
        public Transform Socket {get; private set;}
        public Light Beacon {get; private set;}
        public ActorSkin[] Cast {get; private set;}
        static readonly int Climb=Animator.StringToHash("Base Layer.Climb");
        static readonly int Descend=Animator.StringToHash("Base Layer.Descend");
        static readonly int Swim=Animator.StringToHash("Base Layer.Swim");
        static readonly int Prepare=Animator.StringToHash("Base Layer.Prepare");
        static readonly int Heal=Animator.StringToHash("Base Layer.Heal");
        MaterialPropertyBlock block;
        Vector3 launch;

        static Transform Joint(ActorSkin skin,string id) =>
            skin.GetComponentInChildren<SkinnedMeshRenderer>().bones.Single(b=>b.name==id);

        void Start()
        {
            block=new MaterialPropertyBlock();
            Cast=new[]{cattail,windflower,hazel,rootpot,bobber,organist};
            foreach(var skin in Cast) skin.animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
            Nut=Joint(hazel,"Nut");
            Socket=Joint(rootpot,"Soil");
            Signal=Joint(bobber,"Signal");
            Beacon=new GameObject("Bobber flash").AddComponent<Light>();
            Beacon.transform.SetParent(transform,false);
            Beacon.color=new Color(1,.32f,.06f);
            Beacon.range=1.28f;
            foreach(var r in water.transform.root.GetComponentsInChildren<MeshRenderer>())
            {
                if(!r.sharedMaterial)continue;
                string material=r.sharedMaterial.name;
                if(material is not ("MoonTown" or "LitWindows" or "MoonTurf"))continue;
                block.SetColor("_BaseColor",material=="MoonTurf"?
                    new Color(.49f,.65f,.82f):new Color(.44f,.53f,.78f));
                r.SetPropertyBlock(block);
            }
            Place(hazel,Lawn,6.47f,48);
            hazel.Sample(Attack,9f/21);
            launch=Nut.position;
            Show(0);
        }

        void Update()
        {
            var k=Keyboard.current;
            if(k!=null)
            {
                if(k.spaceKey.wasPressedThisFrame) Paused=!Paused;
                if(k.rKey.wasPressedThisFrame){Paused=false;Show(0);return;}
                if(k.digit1Key.wasPressedThisFrame) Hold(.34f);
                if(k.digit2Key.wasPressedThisFrame) Hold(2.84f);
                if(k.digit3Key.wasPressedThisFrame) Hold(5.5f);
                if(k.digit4Key.wasPressedThisFrame) Hold(8.48f);
                if(k.digit5Key.wasPressedThisFrame) Hold(12.74f);
                if(k.digit6Key.wasPressedThisFrame) Hold(14.98f);
                if(k.digit7Key.wasPressedThisFrame) Hold(Ladder+6.78f);
                if(k.digit8Key.wasPressedThisFrame) Hold(Pool+2.19f);
                if(k.digit9Key.wasPressedThisFrame) Hold(Pool+2.81f);
            }
            if(!Paused) Show(Seconds+Time.deltaTime);
        }

        public void Hold(float t)
        {
            Paused=true;
            Show(t);
        }

        void View(Vector3 from,Vector3 to,float fov)
        {
            eye.transform.SetPositionAndRotation(from,Quaternion.LookRotation(to-from));
            eye.fieldOfView=fov;
        }
        static void Place(ActorSkin actor,float x,float z,float yaw,float y=0) =>
            actor.transform.SetPositionAndRotation(new Vector3(x,y,z),Quaternion.Euler(0,yaw,0));
        static float Ease(float a,float b,float t)=>Mathf.SmoothStep(0,1,(t-a)/(b-a));
        static float Cycle(float t,float period)=>Mathf.Repeat(t/period,1);

        void Show(float time)
        {
            float t=Seconds=Mathf.Repeat(time,Duration);
            float idle=Cycle(t,2);
            Beacon.enabled=false;
            block.Clear();
            block.SetFloat("_PoolTime",t);
            for(int i=0;i<Cast.Length;i++)
            {
                var actor=Cast[i];
                Place(actor,Lawn,12+1.9f*i,90);
                actor.Sample(Idle,idle);
            }
            if(t<4)
            {
                float turn=Ease(1.34f,2.77f,t);
                for(int i=0;i<4;i++)
                    Place(Cast[i],Lawn,3.55f+1.91f*i,Mathf.Lerp(90+(i-1.5f)*14,0,turn));
                View(new Vector3(1.02f,1.58f,6.42f),new Vector3(Lawn,.71f,6.42f),47.3f);
            }
            else if(t<8)
            {
                float turn=Ease(5.8f,6.95f,t);
                Place(bobber,Lawn,4.44f,78*(1-turn));
                Place(organist,Lawn,6.48f,Mathf.Lerp(106,180,turn));
                View(new Vector3(.1f,1.77f,5.45f),new Vector3(Lawn,1.08f,5.45f),34.6f);
            }
            else if(t<12)
            {
                Place(rootpot,Lawn,4.36f,75);
                rootpot.Sample(Attack,Cycle(t,2)*2.85f);
                windflower.transform.SetPositionAndRotation(Socket.position,Quaternion.Euler(0,58,0));
                windflower.Sample(Attack,Cycle(t-.47f,1.55f)*2.21f);
                Place(hazel,Lawn,6.47f,48);
                float elapsed=(t-8)%2;
                hazel.Sample(Attack,elapsed/.7f);
                ShowNut(elapsed);
                View(new Vector3(.31f,1.67f,5.89f),new Vector3(Lawn,1.06f,5.89f),37.6f);
            }
            else if(t<Ladder)
            {
                Place(organist,Lawn,5.36f,115+35*Ease(13.13f,14.61f,t));
                organist.Sample(t<15.2f?Heal:t<16?Attack:Death,
                    t<15.2f?Cycle(t-12,1.2f):t<16?(t-15.2f)/.8f:(t-16)/1f);
                View(new Vector3(-.34f,1.47f,5.42f),new Vector3(Lawn,1.053f,5.42f),37);
            }
            else if(t<Pool)
            {
                float step=t-Ladder;
                Cross(organist,Lawn,step);
                Cross(bobber,Canal,step);
                var center=FenceRoute.Position(-2.8f,step);
                var side=step<FenceRoute.Summit?1:-1;
                View(center+new Vector3(1.15f,1.87f,side*4.89f),center+Vector3.up*.927f,36);
            }
            else if(t<33)
            {
                float u=t-Pool;
                float z=9.37f-.56f*Mathf.Min(u,1.5f)-2.04f*Ease(2.4f,3.18f,u);
                Place(cattail,Canal,5.27f,44,.025f);
                Place(bobber,Canal,z,158,-.74f);
                if(u>.84f && u<1.54f)cattail.Sample(Attack,(u-.84f)/.7f);
                if(u<1.5f)bobber.Sample(Swim,Cycle(u,1.2f));
                else if(u<2.4f)
                {
                    float p=(u-1.5f)/.9f;
                    bobber.Sample(Prepare,p);
                    Beacon.enabled=true;
                    Beacon.transform.position=Signal.position+new Vector3(.18f,.035f,-.08f);
                    Beacon.intensity=2.3f*p*(1-Mathf.Cos(p*6*Mathf.PI));
                }
                else if(u<3.18f)bobber.Sample(Dash,Cycle(u-2.4f,.39f));
                else if(u<4.2f)bobber.Sample(Attack,(u-3.18f)/1.02f);
                else bobber.Sample(Death,(u-4.2f)/1.1f);
                block.SetVector("_Plant",new Vector4(Canal,5.27f,1,0));
                block.SetVector("_Boat",new Vector4(Canal,z,1,0));
                float slide=Ease(2.4f,3.5f,u);
                float middle=7.17f-1.28f*slide;
                View(new Vector3(3.21f,1.81f,middle),new Vector3(Canal,.67f,middle),39.9f-7.4f*slide);
            }
            else
            {
                for(int i=0;i<4;i++)
                {
                    Place(Cast[i],Lawn,3.55f+1.91f*i,90);
                    Cast[i].Sample(Death,t-33.12f-.19f*i);
                }
                View(new Vector3(1.02f,1.58f,6.42f),new Vector3(Lawn,.71f,6.42f),47.3f);
            }
            water.SetPropertyBlock(block);
        }

        // Reapply after the Animator writes its curves, including when paused.
        void LateUpdate()
        {
            if(Seconds>=8 && Seconds<12)ShowNut((Seconds-8)%2);
        }

        void ShowNut(float elapsed)
        {
            if(elapsed<.3f || elapsed>=.66f)return;
            float f=(elapsed-.3f)/.36f;
            Nut.position=launch+Vector3.forward*(1.24f*f)+Vector3.up*(3.28f*f*(1-f)-.69f*f);
            Nut.localScale=Vector3.one;
        }

        static void Cross(ActorSkin actor,float x,float t)
        {
            var p=FenceRoute.Position(x,t);
            actor.transform.SetPositionAndRotation(p,Quaternion.Euler(0,180,0));
            if(t<FenceRoute.Summit)actor.Sample(Climb,Cycle(t,.8f));
            else if(t<FenceRoute.Down) actor.Sample(Walk,(t-FenceRoute.Summit)/.91f);
            else if(t<FenceRoute.Ground)actor.Sample(Descend,Cycle(t-FenceRoute.Down,.8f));
            else actor.Sample(Idle,Cycle(t,2));
        }
    }
}
