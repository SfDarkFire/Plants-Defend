using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Daybreak
{
    // A standalone inspection stage. Nothing here opens a profile or advances campaign progress.
    public sealed class FlywheelReview : MonoBehaviour
    {
        public Camera eye;
        public Animator machine;
        public ActorSkin passenger;
        public Material effects;
        FlywheelEffects fx;
        float electric;
        public const float Interval=2f;
        public const float Ground=10.678f, Street=30.25f;
        public const float Deck=12.25f, Rise=3.616f;
        public const float Landing=8.575f, Impact=148f/30;
        public const float Grab=41f/30, Release=109f/30;
        public float Seconds { get; private set; }
        public float Period { get; private set; }
        public string Action { get; private set; }
        public float Phase { get; private set; }
        public float LocalTime { get; private set; }
        public float GapTime { get; private set; }
        public bool Paused { get; private set; }
        public int Damage { get; private set; }
        public IReadOnlyList<float> Starts=>starts;
        public IReadOnlyList<string> Sequence=>sequence;
        static readonly string[] sequence={"Wake","Idle","DeployL","Hurl","Recoil","BreakR",
            "DeployR","BreakL","Hurl","Breach","DeployL","Shutdown"};
        static readonly int[] keys={0,1,2,3,4,5,6,7,9,11};
        static readonly Vector3 station=new(0,0,.18f);
        readonly float[] starts=new float[sequence.Length];
        readonly float[] durations=new float[sequence.Length];
        readonly int[] states=new int[sequence.Length];
        readonly Dictionary<string,Transform> nodes=new();
        MaterialPropertyBlock block;
        static readonly int heat=Shader.PropertyToID("_Heat"),power=Shader.PropertyToID("_Power"),
            hit=Shader.PropertyToID("_Hit"),carVisibility=Shader.PropertyToID("_CarVisibility");
        SkinnedMeshRenderer shell;
        float yaw,pitch;
        bool looking;

        public Transform Joint(string id)=>nodes[id];
        public static float Surface(float z)=>Mathf.Min(0,z,Deck-z)*(Rise/Deck);
        public static Vector3 OnRoof(Vector3 p)
        {
            p.x=Mathf.Clamp(p.x,-6.76f,6.76f);
            p.z=Mathf.Clamp(p.z,-Deck+.16f,Deck-.16f);
            p.y=Surface(p.z)+1.82f;
            return p;
        }

        bool campaign;
        Battle round;
        public Vector3 Target {get; private set;}=new(-4.2f,.052f,Landing);
        public Quaternion GroundTilt {get; private set;}=Quaternion.identity;
        public float GroundHeight(float z)=>campaign?round.level.Surface(z):Surface(z);

        void Start()
        {
            if(campaign)return;
            block=new MaterialPropertyBlock();
            var clips=new Dictionary<string,float>();
            foreach(var clip in machine.runtimeAnimatorController.animationClips)
                clips.Add(clip.name,clip.length);
            for(int i=0;i<sequence.Length;i++)
            {
                starts[i]=Period;
                durations[i]=clips[sequence[i]];
                states[i]=Animator.StringToHash("Base Layer."+sequence[i]);
                Period+=durations[i]+Interval;
            }
            foreach(var node in machine.GetComponentsInChildren<Transform>())nodes[node.name]=node;
            shell=machine.GetComponentInChildren<SkinnedMeshRenderer>();
            machine.cullingMode=passenger.animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
            machine.speed=0;
            fx=new FlywheelEffects(this);
            Station();
            SetLook(true);
            Show(0);
        }

        public void Station()
        {
            yaw=0;pitch=-2.56f;
            eye.transform.SetPositionAndRotation(OnRoof(station),Quaternion.Euler(pitch,0,0));
            eye.fieldOfView=38;
        }

        void SetLook(bool value)
        {
            looking=value;
            Cursor.lockState=value?CursorLockMode.Locked:CursorLockMode.None;
            Cursor.visible=!value;
        }

        void OnDisable(){if(!campaign)SetLook(false);}
        void OnDestroy()=>fx?.Dispose();
        public void RefreshEffects()
        {
            if(!shell)return;
            // Do not trap a spectator inside the car when walking into the impact zone.
            float visibility=1;
            if(Action=="Hurl")
            {
                var car=Joint("Cargo");
                var v=Quaternion.Inverse(car.rotation)*(eye.transform.position-car.position);
                float edge=Mathf.Max(Mathf.Abs(v.x)-2.15f,Mathf.Abs(v.z)-3.36f);
                visibility=Ramp(.39f,1.91f,Mathf.Max(edge,Mathf.Abs(v.y-.3f)-1.95f));
            }
            block.SetFloat(carVisibility,visibility);
            shell.SetPropertyBlock(block);
            fx?.Draw(electric);
        }

        void Update()
        {
            if(campaign)return;
            var k=Keyboard.current;
            var m=Mouse.current;
            float dt=Time.deltaTime;
            if(k!=null)
            {
                if(k.escapeKey.wasPressedThisFrame || k.tabKey.wasPressedThisFrame)SetLook(!looking);
                else if(!looking && m!=null && m.leftButton.wasPressedThisFrame)SetLook(true);
                if(k.rKey.wasPressedThisFrame)Station();
                if(k.spaceKey.wasPressedThisFrame)Paused=!Paused;
                for(int i=0;i<keys.Length;i++)
                    if(k[i==9?Key.Digit0:(Key)((int)Key.Digit1+i)].wasPressedThisFrame)
                    {
                        Paused=false;
                        Show(starts[keys[i]]);
                    }
                Vector2 delta=looking && Application.isFocused && m!=null?m.delta.ReadValue():Vector2.zero;
                yaw+=delta.x*.119f;
                pitch=Mathf.Clamp(pitch-delta.y*.119f,-86,86);
                var move=new Vector3((k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0),0,
                    (k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0));
                var step=Quaternion.Euler(0,yaw,0)*move.normalized*((k.leftShiftKey.isPressed?9.5f:6.2f)*dt);
                eye.transform.SetPositionAndRotation(OnRoof(eye.transform.position+step),Quaternion.Euler(pitch,yaw,0));
                eye.fieldOfView=Mathf.MoveTowards(eye.fieldOfView,looking && m!=null && m.rightButton.isPressed?22:38,93*dt);
            }
            if(!Paused)Show(Seconds+dt);
        }

        // The animator also evaluates once after Update, even when its speed is zero.
        void LateUpdate()
        {
            if(machine && shell)
            {
                ApplyWear();
                if(campaign)AimCargo();
                RefreshEffects();
            }
        }

        readonly Dictionary<EnemyType,ActorSkin> riders=new();
        public void Bind(Camera camera,YardLevel level)
        {
            campaign=true;
            eye=camera;
            effects=level.finale.effects;
            var model=Instantiate(level.finale.prefab,transform);
            model.transform.SetPositionAndRotation(new Vector3(0,-Ground,Street+level.Run),Quaternion.Euler(0,180,0));
            machine=model.GetComponentInChildren<Animator>();
            machine.cullingMode=AnimatorCullingMode.AlwaysAnimate;
            machine.speed=0;
            shell=model.GetComponentInChildren<SkinnedMeshRenderer>();
            foreach(var node in machine.GetComponentsInChildren<Transform>())nodes[node.name]=node;
            block=new MaterialPropertyBlock();
            fx=new FlywheelEffects(this);
        }

        Vector3 cargoOrigin;
        Quaternion cargoRotation;
        public void RenderBattle(Battle battle)
        {
            round=battle;
            Action=round.Motion;
            LocalTime=round.MotionTime;
            Seconds=round.TimeInWave;
            Damage=round.DamageStage;
            var level=round.level;
            var plan=level.finale;
            float duration=Action switch
            {
                "Wake"=>plan.wake,"Idle"=>4,"Hurl"=>plan.hurl,"Shutdown"=>plan.shutdown,
                "DeployL" or "DeployR"=>plan.lift,"Breach"=>plan.breach,_=>plan.breakPanel
            };
            Phase=Action=="Idle"?Mathf.Repeat(LocalTime/duration,1):Mathf.Clamp01(LocalTime/duration);
            machine.Play(Animator.StringToHash("Base Layer."+Action),0,Phase);
            machine.Update(0);
            if(Action=="Hurl")
            {
                Target=level.Position(round.CargoLane,round.CargoRow+1)+new Vector3(level.laneWidth*.5f,.064f,0);
                GroundTilt=level.Tilt(Target.z);
                cargoOrigin=Joint("Cargo").position;
                cargoRotation=Joint("Cargo").rotation;
            }
            if(passenger)passenger.gameObject.SetActive(false);
            if(round.Passenger && LocalTime>=Grab)
            {
                var type=round.Passenger;
                if(!riders.TryGetValue(type,out passenger))
                {
                    passenger=Instantiate(type.prefab,transform).GetComponent<ActorSkin>();
                    passenger.animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
                    riders.Add(type,passenger);
                }
                passenger.gameObject.SetActive(true);
                float settle=Ramp(Release-.49f,Release,LocalTime);
                var angle=Quaternion.Euler(-9*Mathf.Sin(Phase*15),180,11*Mathf.Sin(Phase*19));
                var socket=Joint(Action=="DeployR"?"HookR":"HookL");
                var feet=socket.position-angle*Vector3.up*2.04f;
                passenger.transform.SetPositionAndRotation(Vector3.Lerp(feet,level.Ground(round.DropLane,plan.dropZ),settle),
                    Quaternion.Slerp(angle,level.Tilt(plan.dropZ)*Quaternion.Euler(0,180,0),settle));
                passenger.Sample(ActorSkin.Idle,Phase);
            }
            electric=Action=="Shutdown"?1-Ramp(.2f,.58f,Phase):Action=="Wake"?Ramp(.15f,.46f,Phase):1;
            block.SetFloat(heat,electric*(1+.09f*Mathf.Sin(Seconds*7))*(Damage>=3?1.26f:1));
            block.SetFloat(power,electric);
            block.SetFloat(hit,round.HitFlash*5);
        }

        void AimCargo()
        {
            if(Action!="Hurl")return;
            // Keep the grab unchanged. Adjust the airborne car to the selected pair of lanes.
            float bend=Ramp(Impact-1.42f,Impact,LocalTime);
            var offset=Target-new Vector3(-4.2f,.064f,Deck+Landing);
            Joint("Cargo").SetPositionAndRotation(cargoOrigin+offset*bend,
                Quaternion.Slerp(Quaternion.identity,GroundTilt,bend)*cargoRotation);
        }

        void ApplyWear()
        {
            if(Damage>=1)
            {
                Joint("FenderR").localScale=Vector3.one*.0001f;
                Joint("LatchR").localScale=Vector3.one*.0001f;
            }
            if(Damage>=2)
            {
                Joint("FenderL").localScale=Vector3.one*.0001f;
                Joint("LatchL").localScale=Vector3.one*.0001f;
            }
            if(Damage>=3)
            {
                Joint("Faceplate").localScale=Vector3.one*.0001f;
                Joint("Rupture").localScale=Vector3.one;
            }
        }

        // All poses, prop hand-offs and wear states are functions of one local clock.
        public void Hold(float seconds){Paused=true;Show(seconds);}
        public void Resume()=>Paused=false;
        static float Ramp(float a,float b,float t)=>Mathf.SmoothStep(0,1,(t-a)/(b-a));
        void Show(float t)
        {
            Seconds=Mathf.Repeat(t,Period);
            int i=0;
            while(i+1<starts.Length && starts[i+1]<=Seconds)i++;
            Action=sequence[i];
            LocalTime=Mathf.Min(Seconds-starts[i],durations[i]);
            GapTime=Mathf.Max(0,Seconds-starts[i]-durations[i]);
            Phase=LocalTime/durations[i];
            machine.Play(states[i],0,Phase);
            machine.Update(0);
            Damage=i>9?3:i>7?2:i>5?1:0;
            ApplyWear();

            bool placing=Action=="DeployL" || Action=="DeployR";
            passenger.gameObject.SetActive(placing && LocalTime>=Grab && LocalTime<5.55f);
            if(passenger.gameObject.activeSelf)
            {
                var socket=Joint(Action=="DeployR"?"HookR":"HookL");
                var planted=new Vector3(Action=="DeployR"?-2.8f:2.8f,0,16.1f);
                float walking=Mathf.Max(0,LocalTime-Release);
                planted.z-=walking*1.54f;
                planted.y=Surface(planted.z);
                float weight=Ramp(Release-.143f,Release,LocalTime);
                float swing=Ramp(Grab,Grab+.41f,LocalTime)*(1-Ramp(Release-.49f,Release,LocalTime));
                var angle=Quaternion.Euler(-11*swing*Mathf.Sin(Phase*15),180,13*swing*Mathf.Sin(Phase*19));
                var hanging=socket.position-angle*Vector3.up*2.04f;
                passenger.transform.SetPositionAndRotation(Vector3.Lerp(hanging,planted,weight),
                    Quaternion.Slerp(angle,Quaternion.Euler(Mathf.Atan(Rise/Deck)*Mathf.Rad2Deg,180,0),weight));
                passenger.Sample(walking>0?ActorSkin.Walk:ActorSkin.Idle,
                    walking>0?Mathf.Repeat(walking*30/28,1):Phase);
                passenger.Emerge(1-Ramp(5.07f,5.55f,LocalTime));
            }
            electric=Action=="Shutdown"?1-Ramp(.2f,.58f,Phase):Action=="Wake"?Ramp(.15f,.46f,Phase):1;
            if(Action=="Shutdown")
                electric*=1-.87f*Ramp(.25f,.31f,Phase)*(1-Ramp(.38f,.41f,Phase));
            float pulse=1+.088f*Mathf.Sin(LocalTime*7);
            float impact=Action is "Recoil" or "BreakR" or "BreakL" or "Breach"?
                Ramp(.054f,.188f,LocalTime)*(1-Ramp(.188f,.486f,LocalTime)):0;
            block.SetFloat(heat,electric*pulse*(Damage>=3?1.26f:1));
            block.SetFloat(power,electric);
            block.SetFloat(hit,impact);
        }
    }
}
