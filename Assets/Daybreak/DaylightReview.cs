using UnityEngine;
using UnityEngine.InputSystem;

namespace Daybreak
{
    // A standalone inspection scene. Never reads the campaign or the player's save.
    public sealed class DaylightReview : MonoBehaviour
    {
        public Camera lens;
        public ActorSkin[] cast;
        public const int Plants = 7, DayCount = 12, NightPlants = 5, PoolStart = 20, PoolPlants = 5;
        public const int MistStart = 28, MistPlants = 5, RoofStart = 36, RoofPlants = 5;
        public const int StarStart = 44, StarPlants = 5;
        public const float StarCenter = 18*Spacing;
        public const float RoofCenter = -12*Spacing, RoofStep = 1.5f*Spacing;
        public const float NightCenter = 6*Spacing, PoolCenter = -6*Spacing, MistCenter = 12*Spacing;
        public ActorSkin lamplighter;
        public static bool IsPlant(int i) => i<Plants || (i>=DayCount && i<DayCount+NightPlants)
            || (i>=PoolStart && i<PoolStart+PoolPlants) || (i>=MistStart && i<MistStart+MistPlants)
            || (i>=RoofStart && i<RoofStart+RoofPlants) || (i>=StarStart && i<StarStart+StarPlants);
        public const float Spacing = 2.25f, Aisle = 4;
        public bool Paused { get; set; }
        public float Clock { get; private set; }
        int focus = -1, mode;
        float yaw, pitch;
        float[,] seconds;
        bool armour = true;
        static readonly int[] States = {0, ActorSkin.Idle, ActorSkin.Walk, ActorSkin.Attack, ActorSkin.Death, ActorSkin.Dash,
            Hash("Row"),Hash("Climb"),Hash("Descend"),Hash("Dive"),Hash("Swim"),Hash("Surface"),Hash("Catch"),
            Hash("Vent"),Hash("Prepare"),Hash("Heal"),Hash("Brace"),Hash("Shatter"),Hash("Slide"),Hash("Recover"),
            Hash("Burst"),Hash("Charge"),Hash("Open"),Hash("Whistle"),Hash("Rivet1"),Hash("Rivet2"),Hash("Rivet3")};
        static int Hash(string name) => Animator.StringToHash("Base Layer."+name);
        static readonly Key[] Modes = {Key.Digit0,Key.Digit1,Key.Digit2,Key.Digit3,Key.Digit4,Key.Digit5,Key.Digit6,Key.Digit7,Key.Digit8};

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
            if(cast.Length>StarStart)Stars();
            else if(cast.Length>RoofStart)Roof();
            else if(cast.Length>MistStart)Mist();
            else if(cast.Length>PoolStart)Pool();
            else if(cast.Length>DayCount)Night();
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

        public void Pool()
        {
            focus=PoolStart-1;
            Aim(new Vector3(PoolCenter,1.39f,-.55f),0,8);
        }

        public void Mist()
        {
            focus=MistStart-1;
            Aim(new Vector3(MistCenter,1.31f,-.58f),0,8);
        }

        public void Roof()
        {
            focus=RoofStart-1;
            Aim(new Vector3(RoofCenter,1.27f,-.55f),0,8);
        }

        public void Stars()
        {
            focus=StarStart-1;
            Aim(new Vector3(StarCenter,1.34f,-.58f),0,8);
        }

        public void Inspect(int index)
        {
            focus = (index+cast.Length)%cast.Length;
            bool plant = IsPlant(focus);
            bool giant = focus==RoofStart+RoofPlants+2;
            bool low = focus==RoofStart+2 || focus==DayCount+NightPlants-1 || focus==MistStart+MistPlants-1;
            bool launcher = focus==StarStart+1 || focus==StarStart+2;
            float height = giant ? 2.64f : launcher ? 1.52f : low ? .79f : plant ? 1.06f : 1.54f;
            float distance = giant ? 5.84f : launcher ? 3.43f : low ? 1.88f : plant ? 2.45f : 3.38f;
            Vector3 point = cast[focus].transform.position;
            Aim(point+Vector3.up*height+Vector3.forward*(plant ? -distance : distance),plant ? 0 : 180,low?13:6);
        }

        // Keep the landing spot in frame and the next actor outside the line of sight.
        public void InspectFall()
        {
            do focus=(focus+1)%cast.Length;
            while(IsPlant(focus));
            var actor=cast[focus];
            var offset = focus==RoofStart+RoofPlants+2 ? new Vector3(4.54f,2.95f,6.42f)
                : new Vector3(2.55f,1.58f,3.54f);
            Aim(actor.transform.position+offset,221,12);
            Select(4);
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
            mode=Mathf.Clamp(slot,0,Modes.Length-1);
            Clock=0;
            Pose();
        }

        const int Vent=13, Prepare=14, Heal=15, Brace=16, Shatter=17, Slide=18, Recover=19;
        const int Burst=20, Charge=21, Open=22, Whistle=23, Rivet1=24, Rivet2=25, Rivet3=26;
        float SpecialLength(int i) => 2*seconds[i,6]+seconds[i,9]+2*seconds[i,10]+seconds[i,11]
            +2*seconds[i,12]+seconds[i,Vent]+seconds[i,Prepare]+2*seconds[i,Heal]
            +seconds[i,Brace]+seconds[i,Shatter]+2*seconds[i,Slide]+seconds[i,Recover]
            +seconds[i,Burst]+seconds[i,Charge]+seconds[i,Open]+seconds[i,Whistle]
            +seconds[i,Rivet1]+seconds[i,Rivet2]+seconds[i,Rivet3]
            +(seconds[i,Prepare]>0?2*seconds[i,5]:0);

        // Use one key for the location-specific actions, including multi-clip sequences.
        int Special(int i,ref float t)
        {
            if(seconds[i,Rivet1]>0)
            {
                // Reach for the next plate only after the previous press stroke ends.
                t%=SpecialLength(i);
                if(t<seconds[i,Rivet1])return Rivet1;
                t-=seconds[i,Rivet1];
                if(t<seconds[i,Rivet2])return Rivet2;
                t-=seconds[i,Rivet2];
                return Rivet3;
            }
            if(seconds[i,Burst]>0)return Burst;
            if(seconds[i,Charge]>0)return Charge;
            if(seconds[i,Open]>0)return Open;
            if(seconds[i,Whistle]>0)return Whistle;
            if(seconds[i,Recover]>0)return Recover;
            if(seconds[i,Slide]>0)return Slide;
            if(seconds[i,Brace]>0)
            {
                t%=SpecialLength(i);
                if(t<seconds[i,Brace])return Brace;
                t-=seconds[i,Brace];
                return Shatter;
            }
            if(seconds[i,6]>0)return 6;
            if(seconds[i,12]>0)return 12;
            if(seconds[i,Vent]>0)return Vent;
            if(seconds[i,Heal]>0)return Heal;
            if(seconds[i,Prepare]>0)
            {
                t%=SpecialLength(i);
                if(t<seconds[i,10]*2)return 10;
                t-=2*seconds[i,10];
                if(t<seconds[i,Prepare])return Prepare;
                t-=seconds[i,Prepare];
                return 5;
            }
            if(seconds[i,9]==0)return 1;
            t%=SpecialLength(i);
            if(t<seconds[i,9])return 9;
            t-=seconds[i,9];
            if(t<2*seconds[i,10])return 10;
            t-=2*seconds[i,10];
            return 11;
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
                    float endDash=endWalk+(seconds[i,Prepare]>0?0:seconds[i,5]*3);
                    float endSpecial=endDash+SpecialLength(i);
                    float endClimb=endSpecial+seconds[i,7]*2;
                    float endDown=endClimb+seconds[i,8]*2;
                    float endAttack=endDown+(seconds[i,3]+.44f)*2;
                    t=(Clock+(i*.71f)%idle)%(endAttack+seconds[i,4]+.33f);
                    if (t<idle) state=1;
                    else if (t<endWalk) { state=2; t-=idle; }
                    else if (t<endDash) { state=5; t-=endWalk; }
                    else if (t<endSpecial) { state=6; t-=endDash; }
                    else if (t<endClimb) { state=7; t-=endSpecial; }
                    else if (t<endDown) { state=8; t-=endClimb; }
                    else if (t<endAttack) { state=3; t-=endDown; }
                    else { state=4; t-=endAttack; }
                }
                if (state==6) state=Special(i,ref t);
                if (state>=7 && seconds[i,state]==0) state=1;
                if (state==5 && seconds[i,5]==0) state=2;
                if (state==2 && IsPlant(i)) state=1;
                // The sleepwalker drops the pillow and opens his eyes before the dash.
                if (cast[i].plates)
                    cast[i].plates.enabled=armour && !(seconds[i,5]>0 && (state==5 || state==4 || (mode==0 && state>=3)));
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
            lens.transform.position=new Vector3(Mathf.Clamp(p.x,RoofCenter-10,StarCenter+10),p.y,Mathf.Clamp(p.z,-10,10));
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
                if(k.pKey.wasPressedThisFrame && cast.Length>PoolStart)Pool();
                if(k.mKey.wasPressedThisFrame && cast.Length>MistStart)Mist();
                if(k.tKey.wasPressedThisFrame && cast.Length>RoofStart)Roof();
                if(k.yKey.wasPressedThisFrame && cast.Length>StarStart)Stars();
                if(k.tabKey.wasPressedThisFrame || k.rightArrowKey.wasPressedThisFrame)Inspect(focus+1);
                if(k.leftArrowKey.wasPressedThisFrame)Inspect(focus<0?cast.Length-1:focus-1);
                if(k.kKey.wasPressedThisFrame)InspectFall();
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
