using UnityEngine;
using UnityEngine.InputSystem;

namespace Daybreak
{
    // Standalone art review. Seeking through this loop never touches a campaign save.
    public sealed class NightPairReview : MonoBehaviour
    {
        public ActorSkin shooter, keeper;
        public SkinnedMeshRenderer glass;
        public Light flame;
        public Transform[] pearls;
        public Camera eye;
        public float Seconds { get; private set; }
        public bool Paused { get; private set; }
        public const float Duration = 15f;
        MaterialPropertyBlock bulb;
        static readonly int Glow = Shader.PropertyToID("_Glow");

        void Start() => Show(0);
        void Update()
        {
            var k=Keyboard.current;
            if(k!=null)
            {
                if(k.spaceKey.wasPressedThisFrame) Paused=!Paused;
                if(k.rKey.wasPressedThisFrame) { Paused=false; Show(0); return; }
                if(k.digit1Key.wasPressedThisFrame) { Hold(0); return; }
                if(k.digit2Key.wasPressedThisFrame) { Hold(3f); return; }
                if(k.digit3Key.wasPressedThisFrame) { Hold(9.49f); return; }
                if(k.digit4Key.wasPressedThisFrame) { Hold(9.72f); return; }
            }
            if(!Paused) Show(Seconds+Time.deltaTime);
        }

        public void Hold(float time)
        {
            Paused=true;
            Show(time);
        }

        static void Pose(ActorSkin skin, int clip, float phase)
        {
            var animator=skin.animator;
            animator.speed=0;
            animator.Play(clip,0,Mathf.Clamp01(phase));
            animator.Update(0);
        }

        void Show(float time)
        {
            float t=Seconds=Mathf.Repeat(time,Duration);
            float step=Mathf.SmoothStep(0,1,(t-5.7f)/.8f);
            float orbit=Mathf.SmoothStep(0,1,(t-2)/3.1f)*360;
            float walk=Mathf.Clamp(t-6.5f,0,2.4f);
            float lunge=Mathf.Clamp01((t-10.75f)/1.4f);
            float approach=step*(2.4f-walk)*1.32f-lunge*2.56f;
            float spread=1.02f+step*1.14f;
            float rest=Mathf.Repeat(t,2)/2;
            // Track the midpoint of the two actors and allow space for the swinging hook.
            float fall=Mathf.SmoothStep(0,1,(t-13.53f)/.8f);
            float distance=10.65f-step*1.25f-Mathf.Max(0,approach)*.89f+lunge*1.54f-1.42f*fall;
            eye.transform.position=new Vector3(.5f*approach+.9f*fall,1.39f-.185f*step,distance);
            eye.transform.rotation=Quaternion.Euler(3.2f-2.4f*step+6*fall,0,0);
            shooter.transform.SetPositionAndRotation(new Vector3(-spread,0,15),
                Quaternion.Euler(0,Mathf.Lerp(158,113-23*lunge,step)+orbit,0));
            keeper.transform.SetPositionAndRotation(new Vector3(spread+approach,0,15),
                Quaternion.Euler(0,Mathf.Lerp(196,270,step)-14*Mathf.SmoothStep(0,1,(t-8.5f)/.46f)*(1-lunge)+orbit,0));
            float shot=t-9;
            if(t>=13.65f)
            {
                Pose(shooter,ActorSkin.Death,t-13.65f);
                Pose(keeper,ActorSkin.Death,(t-13.65f)/1.1f);
            }
            else
            {
                if(shot>=0 && shot<.7f) Pose(shooter,ActorSkin.Attack,shot/.7f);
                else Pose(shooter,ActorSkin.Idle,rest);
                if(t>=12.15f && t<13.09f) Pose(keeper,ActorSkin.Attack,(t-12.15f)*30/28);
                else if((t>=6.5f && t<8.9f) || (t>=10.75f && t<12.15f))
                    Pose(keeper,ActorSkin.Walk,Mathf.Repeat((walk+lunge*2.56f/1.32f)*30/28,1));
                else Pose(keeper,ActorSkin.Idle,rest);
            }

            // The first pearl meets the lantern. The two following ones travel on to the torso.
            float charge=1-Mathf.SmoothStep(0,1,(shot-.61f)/.075f);
            bulb??=new MaterialPropertyBlock();
            bulb.SetFloat(Glow,charge);
            glass.SetPropertyBlock(bulb);
            flame.intensity=.59f*charge;
            var target=glass.bounds.center;
            flame.transform.position=target;
            for(int i=0;i<pearls.Length;i++)
            {
                float u=(shot-.14f-i*.147f)/(i==0?.47f:.57f);
                pearls[i].gameObject.SetActive(u>=0 && u<1);
                if(u<0 || u>=1) continue;
                var start=shooter.transform.TransformPoint(new Vector3(0,.56f,.54f));
                var end=i==0 ? target : keeper.transform.position+new Vector3(-.25f,1.02f,0);
                pearls[i].position=Vector3.Lerp(start,end,u)+Vector3.up*(.19f*4*u*(1-u));
            }
        }
    }
}
