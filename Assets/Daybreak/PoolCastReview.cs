using UnityEngine;
using UnityEngine.InputSystem;
using static Daybreak.PoolPairReview;

namespace Daybreak
{
    // Independent art scene. The timeline samples imported clips without running a level.
    public sealed class PoolCastReview : MonoBehaviour
    {
        public ActorSkin[] flowers;
        public ActorSkin diver,skimmer,pad;
        public Camera eye;
        public Renderer water;
        public Transform[] bubbles;
        public float Seconds { get; private set; }
        public bool Paused { get; private set; }
        MaterialPropertyBlock pool;
        const float Loop=26;
        static readonly int Climb=Animator.StringToHash("Base Layer.Climb");
        static readonly int Descend=Animator.StringToHash("Base Layer.Descend");
        static readonly int Dive=Animator.StringToHash("Base Layer.Dive");
        static readonly int SwimStroke=Animator.StringToHash("Base Layer.Swim");
        static readonly int SurfaceClip=Animator.StringToHash("Base Layer.Surface");
        static readonly int Catch=Animator.StringToHash("Base Layer.Catch");

        void Start()
        {
            pool=new MaterialPropertyBlock();
            foreach(var actor in GetComponentsInChildren<ActorSkin>())
                actor.animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
            Show(0);
        }

        void Update()
        {
            var k=Keyboard.current;
            if(k!=null)
            {
                if(k.rKey.wasPressedThisFrame) {Paused=false; Show(0); return;}
                if(k.spaceKey.wasPressedThisFrame) Paused=!Paused;
                if(k.digit1Key.wasPressedThisFrame) Hold(.25f);
                if(k.digit2Key.wasPressedThisFrame) Hold(5.1f);
                if(k.digit3Key.wasPressedThisFrame) Hold(10.3f);
                if(k.digit4Key.wasPressedThisFrame) Hold(14.4f);
                if(k.digit5Key.wasPressedThisFrame) Hold(18.9f);
                if(k.digit6Key.wasPressedThisFrame) Hold(22.7f);
            }
            if(!Paused) Show(Seconds+Time.deltaTime);
        }

        public void Hold(float t)
        {
            Paused=true;
            Show(t);
        }

        static float Cycle(float t,float period) => Mathf.Repeat(t/period,1);
        static void Pose(ActorSkin skin,int state,float phase)
        {
            var a=skin.animator;
            a.speed=0;
            a.Play(state,0,Mathf.Clamp01(phase));
            a.Update(0);
        }
        public void View(Vector3 from,Vector3 at,float fov)
        {
            eye.transform.SetPositionAndRotation(from,Quaternion.LookRotation(at-from));
            eye.fieldOfView=fov;
        }
        void Show(float time)
        {
            float t=Seconds=Mathf.Repeat(time,Loop);
            float idle=Cycle(t,2);
            float angle=180-90*Mathf.SmoothStep(0,1,(t-1.42f)/1.58f)+90*Mathf.SmoothStep(0,1,t-4);
            for(int i=0;i<flowers.Length;i++)
            {
                var plant=flowers[i];
                plant.transform.rotation=Quaternion.Euler(0,angle,0);
                float fire=(t-3.18f-.19f*i)/.7f;
                if(t>=24.88f) Pose(plant,ActorSkin.Death,t-24.88f);
                else if(fire>=0 && fire<1) Pose(plant,ActorSkin.Attack,fire);
                else Pose(plant,ActorSkin.Idle,Cycle(t+i*.2f,2));
                plant.Charge(.57f+.38f*Mathf.Sin(3*t));
            }
            Pose(pad,ActorSkin.Idle,idle);
            float diveTime=t-18.44f;
            float under=Mathf.SmoothStep(0,1,diveTime/.7f)-Mathf.SmoothStep(0,1,(diveTime-2.41f)/.7f);
            float z=FenceZ-3-Mathf.Clamp(t-Ground,0,6.1f)*1.32f;
            float depth=.77f*Mathf.SmoothStep(0,1,(t-17.63f)/.78f)+under*1.03f;
            float spin=90*Mathf.SmoothStep(0,1,(t-5.67f)/1.27f);
            skimmer.plates.enabled=t<22.994f;
            for(int i=0;i<2;i++)
            {
                var actor=i==0?diver:skimmer;
                float x=Lane(i+3);
                var p=CrossingPosition(x,t);
                if(t<StartClimb)
                    p=new Vector3(i==0?-1.04f:1.04f,.021f,-.313f);
                else if(t>=Ground)
                    p=new Vector3(x,i==0?-depth:0,z);
                actor.transform.SetPositionAndRotation(p,Quaternion.Euler(0,t<StartClimb?180+spin:180,0));
                if(t<StartClimb) Pose(actor,ActorSkin.Idle,idle);
                else if(t<Summit) Pose(actor,Climb,Cycle(t-StartClimb,.8f));
                else if(t<Down) Pose(actor,ActorSkin.Walk,(t-Summit)/(Down-Summit));
                else if(t<Ground) Pose(actor,Descend,Cycle(t-Down,.8f));
                else if(t>=23.84f) Pose(actor,ActorSkin.Death,(t-23.84f)/1.1f);
                else if(t>=22.996f) Pose(actor,ActorSkin.Attack,(t-22.996f)*30/28);
                else if(i==1 && t>=22.19f) Pose(actor,Catch,(t-22.19f)/.8f);
                else if(i==1 || diveTime<0) Pose(actor,ActorSkin.Walk,Cycle(t-Ground,28f/30));
                else if(diveTime<.7f) Pose(actor,Dive,diveTime/.7f);
                else if(diveTime<2.41f) Pose(actor,SwimStroke,Cycle(diveTime-.7f,1.2f));
                else if(diveTime<3.11f) Pose(actor,SurfaceClip,(diveTime-2.41f)/.7f);
                else Pose(actor,ActorSkin.Idle,idle);
            }
            for(int i=0;i<bubbles.Length;i++)
            {
                float life=Cycle(diveTime+i*.14f,1.32f);
                var bubble=bubbles[i];
                bubble.gameObject.SetActive(under>.02f);
                bubble.position=new Vector3(Lane(3)+.19f*Mathf.Sin(i*9+t*6),Surface+life*.35f,z-.67f+life*1.59f);
                bubble.localScale=Vector3.one*(.18f*Mathf.Sin(life*Mathf.PI)*under);
            }
            pool.SetFloat("_PoolTime",t);
            pool.SetVector("_Plant",new Vector4(Lane(2),Row(2),1,0));
            pool.SetVector("_Boat",new Vector4(Lane(3),z,Mathf.Clamp01(depth*1.5f)*(1-under*.71f),0));
            water.SetPropertyBlock(pool);
            if(t<5 || t>=24.88f)
                View(new Vector3(2.8f,1.73f,-.21f),new Vector3(2.8f,.892f,Row(2)),44);
            else if(t<StartClimb)
                View(new Vector3(0,1.42f,-4.87f),new Vector3(0,1.157f,-.313f),37);
            else if(t<10.85f)
                View(new Vector3(6,4.7f,32.11f),new Vector3(2.8f,1.25f+.78f*diver.transform.position.y,diver.transform.position.z),48);
            else if(t<Ground)
                View(new Vector3(-.69f,4.2f,18.86f),new Vector3(2.8f,1.36f+.71f*diver.transform.position.y,diver.transform.position.z),41);
            else if(t<22.1f)
                View(new Vector3(-1.33f,1.88f,z-3.18f),new Vector3(1.47f,1.13f-.65f*Mathf.Clamp01(depth),z),41);
            else View(new Vector3(4.14f,1.45f,z-4.34f),new Vector3(4.17f,1.156f,z),39);
        }
    }
}
