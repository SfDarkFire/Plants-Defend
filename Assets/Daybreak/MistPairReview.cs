using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using static Daybreak.ActorSkin;

namespace Daybreak
{
    // A standalone, seekable animation study. No level, damage or visibility state.
    public sealed class MistPairReview : MonoBehaviour
    {
        public ActorSkin flower, brewer;
        public Camera eye;
        public Material vapour;
        public Renderer water;
        public bool Paused {get; private set;}
        public float Seconds {get; private set;}
        public const float Ladder=14, Release=7+10f/30, Hit=7.91f;
        public const float Duration=Ladder+FenceRoute.Ground+1;
        public const float X=-4.2f;
        public Transform Dew {get; private set;}
        public Transform Spout {get; private set;}
        public Transform Drop => sprites[0].transform;
        public Transform Mark => sprites[1].transform;
        public Vector3 Launch {get; private set;}

        static readonly int Climb=Animator.StringToHash("Base Layer.Climb");
        static readonly int Descend=Animator.StringToHash("Base Layer.Descend");
        static readonly int Vent=Animator.StringToHash("Base Layer.Vent");
        static readonly int Mist=Shader.PropertyToID("_Mist");
        readonly Renderer[] sprites=new Renderer[58];
        MaterialPropertyBlock block;
        Light gleam;
        Transform chest;

        void Start()
        {
            block=new MaterialPropertyBlock();
            foreach(var skin in new[]{flower,brewer})skin.animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
            Dew=flower.GetComponentsInChildren<Transform>().Single(b=>b.name=="Dew");
            Spout=brewer.GetComponentsInChildren<Transform>().Single(b=>b.name=="Spout");
            chest=brewer.GetComponentsInChildren<Transform>().Single(b=>b.name=="Back");
            for(int i=0;i<sprites.Length;i++)
            {
                var go=GameObject.CreatePrimitive(PrimitiveType.Quad);
                Destroy(go.GetComponent<Collider>());
                go.name=i==0?"Flying bead":i==1?"Dew mark":"Mist "+i;
                go.transform.SetParent(transform,false);
                var r=sprites[i]=go.GetComponent<Renderer>();
                r.sharedMaterial=vapour;
                r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                r.receiveShadows=false;
            }
            gleam=new GameObject("Reflected dew").AddComponent<Light>();
            gleam.transform.SetParent(transform,false);
            gleam.color=new Color(.14f,1,.9f);
            gleam.range=1.48f;
            gleam.intensity=.43f;
            flower.transform.SetPositionAndRotation(new Vector3(X,0,7.05f),Quaternion.Euler(0,27,0));
            flower.Sample(Attack,10f/21);
            Launch=Dew.position;
            // Cool the background without changing the pool or the campaign materials.
            foreach(var r in FindObjectsByType<MeshRenderer>())
            {
                if(!r.sharedMaterial)continue;
                string material=r.sharedMaterial.name;
                if(material is not ("MoonTown" or "LitWindows" or "MoonTurf"))continue;
                block.SetColor("_BaseColor",material=="MoonTurf"?
                    new Color(.49f,.65f,.82f):new Color(.44f,.53f,.78f));
                r.SetPropertyBlock(block);
            }
            Show(0);
        }

        void Update()
        {
            var k=Keyboard.current;
            if(k!=null)
            {
                if(k.spaceKey.wasPressedThisFrame) Paused=!Paused;
                if(k.rKey.wasPressedThisFrame) {Paused=false; Show(0); return;}
                if(k.digit1Key.wasPressedThisFrame) Hold(.3f);
                if(k.digit2Key.wasPressedThisFrame) Hold(3.1f);
                if(k.digit3Key.wasPressedThisFrame) Hold(5.42f);
                if(k.digit4Key.wasPressedThisFrame) Hold(7.57f);
                if(k.digit5Key.wasPressedThisFrame) Hold(8.22f);
                if(k.digit6Key.wasPressedThisFrame) Hold(11.45f);
                if(k.digit7Key.wasPressedThisFrame) Hold(Ladder+6.85f);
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

        static float Ease(float a,float b,float x) => Mathf.SmoothStep(0,1,(x-a)/(b-a));
        static float Loop(float t,float length)=>Mathf.Repeat(t/length,1);

        void Show(float t)
        {
            t=Seconds=Mathf.Repeat(t,Duration);
            float idle=Loop(t,2);
            float z=10.9f-Mathf.Clamp(t-6,0,5)*.564f;
            float yaw=151;
            Vector3 body=new Vector3(X,0,z);
            bool line=t<4;
            if(line)
            {
                body.z=6.76f;
                float turn=Ease(1.95f,2.95f,t);
                yaw=Mathf.Lerp(100,180,turn);
                View(new Vector3(.1f,1.92f,5.52f),new Vector3(X,1.02f,5.52f),35.9f);
                brewer.Sample(Idle,idle);
            }
            else if(t<Ladder)
            {
                float approach=Ease(8.1f,11,t);
                float mid=8.92f-1.27f*approach;
                View(new Vector3(.42f,2.4f,mid+1.24f),new Vector3(X,1.04f,mid+.08f),37.8f-5.3f*approach);
                if(t<6)
                    View(body+new Vector3(3.96f,1.43f,-.79f),body+new Vector3(0,1.37f,.09f),39.6f);
                if(t<4.6f)brewer.Sample(Idle,idle);
                else if(t<6)brewer.Sample(Vent,(t-4.6f)/1.4f);
                else if(t<11)brewer.Sample(Walk,Loop(t-6,28f/30));
                else if(t<12.87f)brewer.Sample(Attack,Loop(t-11,28f/30));
                else brewer.Sample(Death,(t-12.87f)/1.1f);
            }
            else
            {
                float climb=t-Ladder;
                body=FenceRoute.Position(X,climb);
                yaw=180;
                if(climb<FenceRoute.Summit)brewer.Sample(Climb,Loop(climb,.8f));
                else if(climb<FenceRoute.Down)brewer.Sample(Walk,(climb-FenceRoute.Summit)/.91f);
                else if(climb<FenceRoute.Ground)brewer.Sample(Descend,Loop(climb-FenceRoute.Down,.8f));
                else brewer.Sample(Idle,idle);
                View(body+new Vector3(4.6f,1.71f,-.27f),body+Vector3.up*.99f,37);
            }
            brewer.transform.SetPositionAndRotation(body,Quaternion.Euler(0,yaw,0));
            flower.transform.SetPositionAndRotation(new Vector3(X,0,line?4.46f:7.05f),
                Quaternion.Euler(0,line?80*(1-Ease(1.95f,2.95f,t)):27,0));
            if(t>=7 && t<7.7f)flower.Sample(Attack,(t-7)/.7f);
            else if(t>=12.4f && t<Ladder) flower.Sample(Death,t-12.4f);
            else flower.Sample(Idle,idle);
            block.Clear();
            block.SetFloat("_PoolTime",t);
            water.SetPropertyBlock(block);
            block.Clear();
            foreach(var r in sprites)r.enabled=false;
            gleam.enabled=t<Ladder && t<12.55f;
            gleam.transform.position=Dew.position+Vector3.up*.16f;
            if(t<Ladder)
            {
                Effects(t);
                Contact(56,flower.transform.position,1.96f,1.51f,.72f*(1-Ease(12.9f,13.4f,t)));
                Contact(57,body+Vector3.forward*Ease(13,13.79f,t)*.56f,1.4f,1.15f,.7f);
            }
        }

        void Contact(int i,Vector3 position,float w,float h,float opacity)
        {
            Sprite(i,position+Vector3.up*.016f,w,h,opacity,4);
            sprites[i].transform.rotation=Quaternion.Euler(90,0,0);
        }

        void Sprite(int i,Vector3 p,float w,float h,float opacity,int kind=0)
        {
            if(opacity<=.001f)return;
            var r=sprites[i];
            r.enabled=true;
            r.transform.SetPositionAndRotation(p,eye.transform.rotation);
            r.transform.localScale=new Vector3(w,h,1);
            block.SetVector(Mist,new Vector4(opacity,i*.374f,Seconds,kind));
            r.SetPropertyBlock(block);
        }

        Vector3 Bead(float u) => Vector3.Lerp(Launch,Target,u)+Vector3.up*(.37f*4*u*(1-u));
        Vector3 Target => chest.position+new Vector3(.13f,.26f,-.23f);

        void Effects(float t)
        {
            float u=(t-Release)/(Hit-Release);
            float glow=1-Ease(7.3f,7.36f,t)+Ease(7.58f,7.71f,t)-Ease(12.4f,12.69f,t);
            Sprite(2,Dew.position+Vector3.right*.19f,.99f,.99f,.47f*glow,1);
            if(u>=0 && u<1)
            {
                Sprite(0,Bead(u),.81f,.81f,1,2);
                for(int i=1;i<=7;i++)
                {
                    if(u<.038f*i)break;
                    float d=.36f-i*.042f;
                    Sprite(2+i,Bead(u-.038f*i),d,d,.91f-.07f*i,2);
                }
                gleam.transform.position=Drop.position+Vector3.up*.13f;
            }
            if(t>=Hit && t<11)
            {
                Vector3 p=brewer.transform.position+Vector3.up*(2.29f+.044f*Mathf.Sin(7*t));
                Sprite(1,p,.55f,.71f,1,3);
                Sprite(10,p,1.1f,1.1f,.57f,1);
                gleam.transform.position=Target+Vector3.right*.44f;
                for(int j=0;j<7;j++)
                {
                    float a=2*Mathf.PI*j/7;
                    float v=Mathf.Clamp01((t-Hit)*2.1f);
                    Vector3 splash=new Vector3(.33f,Mathf.Sin(a)-v*.7f,Mathf.Cos(a));
                    Sprite(11+j,Target+v*.63f*splash,.18f,.18f,1-v,2);
                }
            }

            // Puffs are camera-facing and deterministic when seeking through a clip.
            float jet=Ease(4.99f,5.25f,t)-Ease(5.61f,6.32f,t);
            for(int i=0;i<12;i++)
            {
                float v=Mathf.Repeat(i/12f+t*.96f,1);
                float d=(.134f+.496f*v)*(1+jet*1.35f);
                var p=Spout.position+new Vector3(.08f*v,(.5f+.24f*jet)*v,
                    (.235f+jet*.49f)*v+.049f*Mathf.Sin(9*v+t*6));
                Sprite(18+i,p,d,d,(1-v)*(.94f+.06f*jet));
            }
            float cloud=Ease(5.1f,5.8f,t)-Ease(8.4f,10,t);
            for(int i=0;i<13;i++)
            {
                float z=(t<4?8.23f:t<6?13.85f:11.2f)+.62f*(i%4)+.15f*Mathf.Sin(t+i);
                Sprite(30+i,new Vector3(-5.4f-i*.22f,.28f+.47f*(i%5),z),4.8f,3.8f,.65f);
                float y=.29f+Mathf.Sin(i+t)*.227f;
                Sprite(43+i,new Vector3(-4.91f+(i%3)*.74f,y,brewer.transform.position.z+.38f+i*.096f),
                       2.25f,1.89f,(.47f+.25f*(i%2))*cloud);
            }
        }
    }
}
