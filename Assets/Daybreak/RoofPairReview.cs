using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using static Daybreak.ActorSkin;

namespace Daybreak
{
    // Standalone animation study. Seconds can be scrubbed in either direction.
    // The impact demonstrations use authored timings, not campaign damage rules.
    public sealed class RoofPairReview : MonoBehaviour
    {
        public ActorSkin rowan, roofer, pot;
        public Camera eye;
        public Material shade;
        Transform leafShadow,bootShadow;
        public Transform[] fruit;
        public const float Duration=20, Throw=9.4f, Flight=1.27f;
        public const float Pitch=16.445f;
        public const float PotZ=-2.45f;
        public float Seconds { get; private set; }
        public bool Paused { get; private set; }
        public readonly Vector3[] launch=new Vector3[3];
        static readonly int Brace=Animator.StringToHash("Base Layer.Brace");
        static readonly int Shatter=Animator.StringToHash("Base Layer.Shatter");

        // x=0 on the central lane. The first crest of the actual house mesh is z=0.
        public static float Surface(float z)=>Mathf.Min(0,z,12.25f-z)*(3.616f/12.25f);
        public static float Release(int i)=>Throw+(12+i*9)/30f;
        static float Ease(float a,float b,float t)=>Mathf.SmoothStep(0,1,(t-a)/(b-a));
        static Quaternion Incline=>Quaternion.Euler(-Pitch,0,0);
        static readonly float[] shots={.8f,3.8f,7.91f,10.55f,12.57f,14.18f,16.18f,17.92f,19.5f};

        void Start()
        {
            foreach(var skin in new[]{rowan,roofer,pot})
                skin.animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
            leafShadow=Shadow(transform,"Leaves",shade,1.58f,1.29f);
            bootShadow=Shadow(transform,"Boots",shade,1.06f,.76f);
            SetPot();
            var bones=rowan.GetComponentInChildren<SkinnedMeshRenderer>().bones;
            for(int i=0;i<3;i++)
            {
                rowan.Sample(Attack,(12+i*9)/42f);
                launch[i]=bones.Single(b=>b.name=="Berry"+i).position;
            }
            Show(0);
        }

        // Use the existing soft contact pass. Neither quad casts shadows or blocks input.
        internal static Transform Shadow(Transform parent, string id,Material shade,float width,float depth)
        {
            var obj=GameObject.CreatePrimitive(PrimitiveType.Quad);
            obj.name=id;
            Destroy(obj.GetComponent<Collider>());
            obj.transform.SetParent(parent,false);
            var r=obj.GetComponent<Renderer>();
            r.sharedMaterial=shade;
            r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows=false;
            var block=new MaterialPropertyBlock();
            block.SetVector("_Mist",new Vector4(.54f,0,0,4));
            r.SetPropertyBlock(block);
            obj.transform.localScale=new Vector3(width,depth,1);
            return obj.transform;
        }

        internal static void Contact(Transform shadow,ActorSkin actor,bool visible)
        {
            shadow.gameObject.SetActive(visible);
            if(!visible)return;
            var p=actor.transform.position;
            shadow.SetPositionAndRotation(p+Vector3.up*.034f,Quaternion.Euler(
                90-Pitch*(1-Ease(-.32f,.32f,p.z)),actor.transform.eulerAngles.y%180,0));
        }

        void SetPot()
        {
            var surface=new Vector3(0,Surface(PotZ),PotZ);
            pot.transform.SetPositionAndRotation(surface,Incline);
            rowan.transform.SetPositionAndRotation(surface+Incline*Vector3.up*.444f,Quaternion.identity);
        }

        void Update()
        {
            var keys=Keyboard.current;
            if(keys!=null)
            {
                if(keys.spaceKey.wasPressedThisFrame)Paused=!Paused;
                if(keys.rKey.wasPressedThisFrame){Paused=false;Show(0);return;}
                for(int i=0;i<shots.Length;i++)
                    if(keys[(Key)((int)Key.Digit1+i)].wasPressedThisFrame)Hold(shots[i]);
            }
            if(!Paused)Show(Seconds+Time.deltaTime);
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

        void Show(float t)
        {
            t=Seconds=Mathf.Repeat(t,Duration);
            float idle=Mathf.Repeat(t/2,1);
            foreach(var berry in fruit)berry.gameObject.SetActive(false);
            pot.gameObject.SetActive(t>=9 && t<12);
            rowan.gameObject.SetActive(t<5 || t>=9 && t<12 || t>=15 && t<19);
            roofer.gameObject.SetActive(t<19);

            if(t<5 || t>=17 && t<19)
            {
                float turn=t<5?Ease(2,3.35f,t):.25f;
                rowan.transform.SetPositionAndRotation(new(-1.04f,0,3.2f),Quaternion.Euler(0,171-81*turn,0));
                roofer.transform.SetPositionAndRotation(new(1.02f,0,3.2f),Quaternion.Euler(0,189+81*turn,0));
                View(new(.14f,1.34f,-1.65f),new(0,1.04f,3.2f),30.5f);
                if(t<5)
                {
                    rowan.Sample(Idle,idle);
                    roofer.Sample(Idle,idle);
                }
                else
                {
                    rowan.Sample(Death,t-17);
                    roofer.Sample(Death,(t-17)/1.1f);
                }
            }
            else if(t<9)
            {
                float z=2.88f-(t-5)*1.32f;
                float angle=-Pitch*(1-Ease(-.32f,.32f,z));
                var p=new Vector3(0,Surface(z),z);
                roofer.transform.SetPositionAndRotation(p,Quaternion.Euler(angle,0,0)*Quaternion.Euler(0,180,0));
                roofer.Sample(Walk,Mathf.Repeat((t-5)*30/28,1));
                View(p+new Vector3(3.43f,1.68f,-2.16f),p+Vector3.up*1.03f,36);
            }
            else if(t<12)
            {
                SetPot();
                pot.Sample(Idle,idle);
                rowan.Sample(Attack,(t-Throw)/1.4f);
                roofer.transform.SetPositionAndRotation(new(0,0,2.38f),Quaternion.Euler(0,180,0));
                roofer.Sample(Idle,idle);
                for(int i=0;i<3;i++)
                {
                    float age=t-Release(i);
                    if(age<0 || age>=Flight)continue;
                    var berry=fruit[i];
                    berry.gameObject.SetActive(true);
                    float u=age/Flight;
                    var target=roofer.transform.position+new Vector3(0,1.97f,-.2f);
                    var at=Vector3.Lerp(launch[i],target,u);
                    at.y+=.5f*9.81f*age*(Flight-age);
                    berry.SetPositionAndRotation(at,Quaternion.Euler(340*u,0,93*u));
                }
                View(new(8.06f,1.56f,-.79f),new(0,1.28f,0),38.3f);
            }
            else if(t<15)
            {
                roofer.transform.SetPositionAndRotation(new(0,0,3),Quaternion.Euler(0,192,0));
                if(t<12.5f)roofer.Sample(Idle,idle);
                else if(t<13)roofer.Sample(Brace,(t-12.5f)*2);
                else roofer.Sample(Shatter,(t-13)/1.5f);
                View(new(1.12f,1.12f,-.36f),new(0,1.03f,3),37.2f);
            }
            else if(t<17)
            {
                rowan.transform.SetPositionAndRotation(new(0,0,2.3f),Quaternion.identity);
                roofer.transform.SetPositionAndRotation(new(0,0,3.76f),Quaternion.Euler(0,180,0));
                rowan.Sample(Idle,idle);
                roofer.Sample(Attack,Mathf.Repeat((t-15)*30/28,1));
                View(new(3.63f,1.4f,2.6f),new(0,1,3.06f),38);
            }
            else
                View(new(30,18,-7),new(0,-1.7f,6.12f),46);
            Contact(leafShadow,pot.gameObject.activeSelf?pot:rowan,rowan.gameObject.activeSelf && t<17.78f);
            Contact(bootShadow,roofer,roofer.gameObject.activeSelf && t<17.75f);
        }
    }
}
