using UnityEngine;
using UnityEngine.InputSystem;

namespace Daybreak
{
    // A seekable model review, independent of campaign saves, spawning and combat.
    public sealed class PoolPairReview : MonoBehaviour
    {
        public ActorSkin archer, boat;
        public Camera eye;
        public Renderer water;
        public Transform dart;
        public Transform[] drops;
        public float Seconds { get; private set; }
        public bool Paused { get; private set; }
        public const float Duration=24.6f, LaneWidth=2.8f, Pitch=2.45f, FenceZ=25.6f, Height=2.7f;
        public const float StartClimb=7.5f, Summit=11.5f, Down=12.41f, Ground=16.41f, Swim=18.41f;
        public const float Surface=.025f;
        public static float Lane(int index) => (index-2.5f)*LaneWidth;
        public static float Row(int index) => 2.6f+Pitch*index;
        static readonly int Climb=Animator.StringToHash("Base Layer.Climb");
        static readonly int Descend=Animator.StringToHash("Base Layer.Descend");
        static readonly int Stroke=Animator.StringToHash("Base Layer.Row");
        MaterialPropertyBlock pool;

        void Start()
        {
            pool=new MaterialPropertyBlock();
            foreach(var skin in new[]{archer,boat}) skin.animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
            Show(0);
        }

        void Update()
        {
            var k=Keyboard.current;
            if(k!=null)
            {
                if(k.spaceKey.wasPressedThisFrame) Paused=!Paused;
                if(k.rKey.wasPressedThisFrame) { Paused=false; Show(0); return; }
                if(k.digit1Key.wasPressedThisFrame) { Hold(0); return; }
                if(k.digit2Key.wasPressedThisFrame) { Hold(3.35f); return; }
                if(k.digit3Key.wasPressedThisFrame) { Hold(5.2f); return; }
                if(k.digit4Key.wasPressedThisFrame) { Hold(9.8f); return; }
                if(k.digit5Key.wasPressedThisFrame) { Hold(14.3f); return; }
                if(k.digit6Key.wasPressedThisFrame) { Hold(21.17f); return; }
            }
            if(!Paused) Show(Seconds+Time.deltaTime);
        }

        public void Hold(float t)
        {
            Paused=true;
            Show(t);
        }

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

        static float Ease(float a,float b,float t) => Mathf.SmoothStep(0,1,(t-a)/(b-a));
        static float Cycle(float t,float period) => Mathf.Repeat(t/period,1);

        public static Vector3 CrossingPosition(float x,float t)
        {
            float rise=Mathf.Clamp01((t-StartClimb)/4);
            float cross=Mathf.Clamp01((t-Summit)/(Down-Summit));
            float lower=Mathf.Clamp01((t-Down)/4);
            // The stance foot spends half a stride on its rung. Offset the hips by half
            // a step, easing back to level ground at either end of the ladder.
            float progress=rise+lower;
            float offset=.5f*Mathf.Min(1,20*Mathf.Min(progress,2-progress));
            float y=Height*(Mathf.Clamp01(rise+offset*.1f)-Mathf.Clamp01(lower+offset*.1f*(cross>=1?1:0)));
            float z=FenceZ+3-2.4f*progress-1.2f*cross-.24f*offset;
            return new Vector3(x,y,z);
        }

        void Show(float time)
        {
            float t=Seconds=Mathf.Repeat(time,Duration);
            bool lineUp=t<5;
            float x=Lane(3), plantZ=Row(4);
            float idle=Cycle(t,2);
            var crossing=CrossingPosition(x,t);
            float cross=Mathf.Clamp01((t-Summit)/(Down-Summit));
            float land=Mathf.Clamp(t-Ground,0,2);
            float swim=Ease(17.51f,Swim,t);
            float row=Mathf.Clamp(t-Swim,0,3.6f);
            float w=row*Mathf.PI*2/1.2f;
            float y=crossing.y-swim*(.685f-.034f*Mathf.Sin(w));
            float z=crossing.z-land*1.32f;
            z-=1.61f*row+.115f*(1-Mathf.Cos(w));
            float shot=t-20.75f;
            float sink=Ease(23.54f,24.51f,t);
            if(lineUp)
            {
                float angle=Ease(1.48f,3.32f,t);
                archer.transform.SetPositionAndRotation(new Vector3(-1.04f,0,-.39f),
                    Quaternion.Euler(0,158-68*angle,0));
                boat.transform.SetPositionAndRotation(new Vector3(1.02f,0,-.39f),
                    Quaternion.Euler(0,199-109*angle,0));
                View(new Vector3(0,1.53f,-4.87f),new Vector3(0,1.094f,-.39f),35);
                Pose(archer,ActorSkin.Idle,idle);
                Pose(boat,ActorSkin.Idle,idle);
            }
            else
            {
                archer.transform.SetPositionAndRotation(new Vector3(x,Surface+.014f*Mathf.Sin(3*t),plantZ),Quaternion.identity);
                boat.transform.SetPositionAndRotation(new Vector3(x,y-1.98f*sink,z),
                    Quaternion.Euler(2*swim*Mathf.Sin(w),180,swim*3*Mathf.Cos(w)));
                if(t<StartClimb) Pose(boat,ActorSkin.Idle,idle);
                else if(t<Summit) Pose(boat,Climb,Cycle(t-StartClimb,.8f));
                else if(t<Down) Pose(boat,ActorSkin.Walk,cross);
                else if(t<Ground) Pose(boat,Descend,Cycle(t-Down,.8f));
                else if(t<Swim) Pose(boat,ActorSkin.Walk,Cycle(t-Ground,28f/30));
                else if(t<22.01f) Pose(boat,Stroke,Cycle(row,1.2f));
                else if(t<22.52f) Pose(boat,ActorSkin.Idle,Cycle(t-22.01f,2));
                else if(t<23.46f) Pose(boat,ActorSkin.Attack,(t-22.52f)*30/28);
                else Pose(boat,ActorSkin.Death,(t-23.46f)/1.1f);
                if(shot>=0 && shot<.7f) Pose(archer,ActorSkin.Attack,shot/.7f);
                else if(t>=23.46f) Pose(archer,ActorSkin.Death,t-23.46f);
                else Pose(archer,ActorSkin.Idle,idle);
                if(t<StartClimb)
                    View(new Vector3(0,16.75f-1.6f*(t-5),-6.61f+.42f*(t-5)),new Vector3(0,0,10.82f),48);
                else if(t<10.7f)
                    View(new Vector3(x+3.33f,3.56f,31.54f),new Vector3(x,1.2f+y*.78f,z-.55f),42);
                else if(t<16.45f)
                    View(new Vector3(x-3.85f,3.62f,19.65f),new Vector3(x,y*.7f+1.39f,z),39);
                else if(t<19.94f)
                    View(new Vector3(x-3.51f,1.66f,16.75f),new Vector3(x,1.1f+y*.62f,z),38);
                else
                {
                    float d=Mathf.Max(4.16f,1.12f*(z-plantZ)+1.04f);
                    float mid=.5f*(plantZ+z);
                    View(new Vector3(x-d,1.61f,mid-.36f),new Vector3(x,.768f,mid),35);
                }
            }

            float flight=shot-.318f;
            dart.gameObject.SetActive(flight>=0 && flight<.441f);
            dart.position=new Vector3(x-.347f,.615f+flight*.566f,plantZ+1.14f+flight*7.62f);
            dart.rotation=Quaternion.Euler(-4.25f,0,0);
            for(int i=0;i<drops.Length;i++)
            {
                float trail=flight-.034f*i;
                var drop=drops[i];
                drop.gameObject.SetActive(trail>0 && flight<.45f);
                drop.position=dart.position-new Vector3(0,.026f*i+.04f*Mathf.Sin(i+flight*14),i*.238f+.62f);
                drop.localScale=Vector3.one*(.071f-i*.004f);
            }
            pool.SetFloat("_PoolTime",t);
            pool.SetVector("_Boat",new Vector4(x,z,swim*(1-sink),0));
            pool.SetVector("_Plant",new Vector4(x,plantZ,lineUp?0:1,0));
            water.SetPropertyBlock(pool);
        }
    }
}
