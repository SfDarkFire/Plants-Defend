using UnityEngine;
using UnityEngine.InputSystem;

namespace Daybreak
{
    // A standalone inspection scene. Never reads the campaign or the player's save.
    public sealed class DaylightReview : MonoBehaviour
    {
        public Camera lens;
        public ActorSkin[] cast;
        public const int Plants = 7, DayCount = 12, NightPlants = 5;
        public const float NightCenter = 6*Spacing;
        public ActorSkin lamplighter;
        public static bool IsPlant(int i) => i<Plants || (i>=DayCount && i<DayCount+NightPlants);
        public const float Spacing = 2.25f, Aisle = 4;
        public bool Paused { get; set; }
        public float Clock { get; private set; }
        int focus = -1, mode;
        float yaw, pitch;
        float[,] seconds;
        bool armour = true;
        static readonly int[] States = {0, ActorSkin.Idle, ActorSkin.Walk, ActorSkin.Attack, ActorSkin.Death, ActorSkin.Dash};
        static readonly Key[] Modes = {Key.Digit0,Key.Digit1,Key.Digit2,Key.Digit3,Key.Digit4,Key.Digit5};

        void Start()
        {
            seconds = new float[cast.Length,States.Length];
            for (int i=0; i<cast.Length; ++i)
            {
                var a = cast[i].animator;
                a.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                foreach (var clip in a.runtimeAnimatorController.animationClips)
                    for (int j=1; j<States.Length; ++j)
                        if (Animator.StringToHash("Base Layer."+clip.name)==States[j])
                            seconds[i,j] = clip.length;
            }
            if(cast.Length>DayCount)Night();
            else Home();
            if(lamplighter)lamplighter.Lamp(true);
            Select(0);
            Cursor.lockState = CursorLockMode.Locked;
        }

        public void Home()
        {
            focus = -1;
            Aim(new Vector3(0,1.42f,0),0,10);
        }

        public void Night()
        {
            focus=DayCount-1;
            Aim(new Vector3(NightCenter,1.34f,-.5f),0,8);
        }

        public void Inspect(int index)
        {
            focus = (index+cast.Length)%cast.Length;
            bool plant = IsPlant(focus);
            bool water = focus==DayCount+NightPlants-1;
            float height = water ? .79f : plant ? 1.06f : 1.54f;
            float distance = water ? 1.88f : plant ? 2.45f : 3.38f;
            Vector3 point = cast[focus].transform.position;
            Aim(point+Vector3.up*height+Vector3.forward*(plant ? -distance : distance),plant ? 0 : 180,water?13:6);
        }

        void Aim(Vector3 pos,float turn,float tilt)
        {
            yaw=turn;
            pitch=tilt;
            lens.transform.SetPositionAndRotation(pos, Quaternion.Euler(tilt,turn,0));
            lens.fieldOfView=49;
        }

        public void Select(int slot)
        {
            mode=Mathf.Clamp(slot,0,States.Length-1);
            Clock=0;
            Pose();
        }

        void Pose()
        {
            for (int i=0; i<cast.Length; ++i)
            {
                int state=mode;
                float t=Clock;
                if (state==0)
                {
                    float idle=seconds[i,1]*2;
                    float endWalk=idle+seconds[i,2]*3;
                    float endDash=endWalk+seconds[i,5]*3;
                    float endAttack=endDash+(seconds[i,3]+.44f)*2;
                    t=(Clock+(i*.71f)%idle)%(endAttack+seconds[i,4]+.33f);
                    if (t<idle) state=1;
                    else if (t<endWalk) { state=2; t-=idle; }
                    else if (t<endDash) { state=5; t-=endWalk; }
                    else if (t<endAttack) { state=3; t-=endDash; }
                    else { state=4; t-=endAttack; }
                }
                if (state==5 && seconds[i,5]==0) state=2;
                if (state==2 && IsPlant(i)) state=1;
                // The sleepwalker drops the pillow and opens his eyes before the dash.
                if (cast[i].plates)
                    cast[i].plates.enabled=armour && !(seconds[i,5]>0 && (state==5 || (mode==0 && state>=3)));
                float duration=seconds[i,state];
                float phase = state switch
                {
                    3 => Mathf.Min(1, t%(duration+.44f)/duration),
                    4 => Mathf.Min(1, (mode==0?t:t%(duration+1))/duration),
                    _ => Mathf.Repeat(t/duration,1)
                };
                cast[i].Sample(States[state],phase);
                if(cast[i].lantern)cast[i].Charge(state==3?Mathf.Sin(Mathf.PI*phase):i>=DayCount?.23f:0);
            }
        }

        public void Walk(Vector2 direction,float distance)
        {
            var step=Vector2.ClampMagnitude(direction,1)*distance;
            var p=lens.transform.position+Quaternion.Euler(0,yaw,0)*new Vector3(step.x,0,step.y);
            lens.transform.position=new Vector3(Mathf.Clamp(p.x,-12,NightCenter+10),p.y,Mathf.Clamp(p.z,-10,10));
        }

        void Update()
        {
            float dt=Time.unscaledDeltaTime;
            var k=Keyboard.current;
            var mouse=Mouse.current;
            if(mouse!=null && mouse.leftButton.wasPressedThisFrame)Cursor.lockState=CursorLockMode.Locked;
            if(k!=null)
            {
                if(k.escapeKey.wasPressedThisFrame)Cursor.lockState=CursorLockMode.None;
                if(k.spaceKey.wasPressedThisFrame)Paused=!Paused;
                if(k.rKey.wasPressedThisFrame)Home();
                if(k.nKey.wasPressedThisFrame)Night();
                if(k.tabKey.wasPressedThisFrame || k.rightArrowKey.wasPressedThisFrame)Inspect(focus+1);
                if(k.leftArrowKey.wasPressedThisFrame)Inspect(focus<0?cast.Length-1:focus-1);
                if(k.fKey.wasPressedThisFrame)
                {
                    armour=!armour;
                    if(lamplighter)lamplighter.Lamp(armour);
                    Pose();
                }
                for(int n=0;n<Modes.Length;n++)if(k[Modes[n]].wasPressedThisFrame)Select(n);
                if(mouse!=null && Cursor.lockState==CursorLockMode.Locked)
                {
                    Vector2 d=mouse.delta.ReadValue()*.109f;
                    yaw+=d.x;
                    pitch=Mathf.Clamp(pitch-d.y,-82,82);
                    lens.transform.rotation=Quaternion.Euler(pitch,yaw,0);
                    lens.fieldOfView=Mathf.Clamp(lens.fieldOfView-mouse.scroll.ReadValue().y*4,24,70);
                }
                Vector2 v=new Vector2((k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0),
                    (k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0));
                Walk(v,dt*(k.leftShiftKey.isPressed?6:2.55f));
                float lift=(k.eKey.isPressed?1:0)-(k.qKey.isPressed?1:0);
                if(lift!=0)
                {
                    var p=lens.transform.position;
                    p.y=Mathf.Clamp(p.y+dt*lift*1.6f,.19f,4);
                    lens.transform.position=p;
                }
            }
            if(Paused)return;
            Clock+=dt;
            Pose();
        }

        void OnDisable() => Cursor.lockState=CursorLockMode.None;
    }
}
