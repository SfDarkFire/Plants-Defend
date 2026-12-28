using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using static Daybreak.ActorSkin;
using static Daybreak.RoofPairReview;

namespace Daybreak
{
    // Independent turntable and motion studies. Time can be scrubbed in either direction.
    public sealed class RoofCastReview : MonoBehaviour
    {
        public ActorSkin[] launchers, pots;
        public Transform[] shots;
        public ActorSkin guard, sweep, boss;
        public Camera eye;
        public Material shade;
        public float Seconds { get; private set; }
        public bool Paused { get; private set; }
        public const float Period=28, Volley=10.3f, Glide=14, Hammer=22;
        static readonly float[] marks={.85f,4,5.75f,9,11.38f,14.95f,17.4f,23.28f,23.87f};
        static readonly int Slide=Animator.StringToHash("Base Layer.Slide");
        static readonly int Recover=Animator.StringToHash("Base Layer.Recover");
        static readonly Quaternion Incline=Quaternion.Euler(-Pitch,0,0);
        static readonly Quaternion Facing=Quaternion.Euler(0,180,0);
        readonly Vector3[] launch=new Vector3[3];
        readonly Transform[] smoke=new Transform[9];
        Transform chimney;
        Light glow;
        ActorSkin[] actors;
        Transform[] shadows;

        static Transform Joint(ActorSkin skin,string name) =>
            skin.GetComponentInChildren<SkinnedMeshRenderer>(true).bones.Single(b=>b.name==name);

        void Start()
        {
            actors=launchers.Concat(new[]{guard,sweep,boss}).Concat(pots).ToArray();
            shadows=new Transform[actors.Length];
            for(int i=0;i<actors.Length;i++)
            {
                var actor=actors[i];
                actor.animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
                var quad=Primitive(PrimitiveType.Quad,"Contact",shade);
                var paint=new MaterialPropertyBlock();
                paint.SetVector("_Mist",new Vector4(.57f,0,0,4));
                quad.SetPropertyBlock(paint);
                shadows[i]=quad.transform;
                shadows[i].localScale=actor==boss ? new(2.98f,1.8f,1) :
                    actor==sweep ? new(.92f,.73f,1) : new(1.7f,1.55f,1);
            }
            chimney=Joint(boss,"Chimney");
            var ceramic=boss.GetComponentInChildren<SkinnedMeshRenderer>(true).sharedMaterial;
            var tint=new MaterialPropertyBlock();
            tint.SetColor("_BaseColor",new Color(.65f,.7f,.78f));
            for(int i=0;i<smoke.Length;i++)
            {
                var puff=Primitive(PrimitiveType.Sphere,"Smoke",ceramic);
                puff.SetPropertyBlock(tint);
                smoke[i]=puff.transform;
            }
            glow=new GameObject("Fire").AddComponent<Light>();
            glow.transform.SetParent(Joint(boss,"Embers"),false);
            glow.type=LightType.Point;
            glow.color=new Color(1,.28f,.027f);
            glow.range=2.3f;
            for(int i=0;i<3;i++)
            {
                Seat(i);
                launchers[i].Sample(Attack,.5f);
                launch[i]=Joint(launchers[i],"Shot").position;
            }
            Show(0);
        }

        Renderer Primitive(PrimitiveType shape,string id,Material material)
        {
            var obj=GameObject.CreatePrimitive(shape);
            obj.name=id;
            Destroy(obj.GetComponent<Collider>());
            obj.transform.SetParent(transform,false);
            var r=obj.GetComponent<Renderer>();
            r.sharedMaterial=material;
            r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows=false;
            return r;
        }

        static float Ease(float a,float b,float t)=>Mathf.SmoothStep(0,1,(t-a)/(b-a));
        static Vector3 Point(float x,float z)=>new(x,Surface(z),z);
        static void Pose(ActorSkin skin,Vector3 position,Quaternion orientation,int state,float phase)
        {
            skin.transform.SetPositionAndRotation(position,orientation);
            skin.Sample(state,phase);
        }

        void Seat(int i)
        {
            var p=Point(2.8f*(i-1),PotZ);
            pots[i].transform.SetPositionAndRotation(p,Incline);
            launchers[i].transform.SetPositionAndRotation(p+Incline*Vector3.up*.444f,Quaternion.identity);
        }

        void Update()
        {
            var keys=Keyboard.current;
            if(keys!=null)
            {
                if(keys.spaceKey.wasPressedThisFrame)Paused=!Paused;
                if(keys.rKey.wasPressedThisFrame){Paused=false;Show(0);return;}
                for(int i=0;i<marks.Length;i++)
                    if(keys[(Key)((int)Key.Digit1+i)].wasPressedThisFrame)Hold(marks[i]);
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
            t=Seconds=Mathf.Repeat(t,Period);
            float idle=Mathf.Repeat(t*.5f,1);
            bool herbs=t<5 || t>=25 && t<26.25f;
            bool crew=t>=5 && t<10 || t>=26.25f;
            bool fire=t>=10 && t<13;
            bool ride=t>=13 && t<16.6f;
            bool heal=t>=16.6f && t<18.5f;
            bool heavy=t>=18.5f && t<25;
            for(int i=0;i<3;i++)
            {
                pots[i].gameObject.SetActive(fire);
                launchers[i].gameObject.SetActive(herbs || fire);
                shots[i].gameObject.SetActive(false);
            }
            guard.gameObject.SetActive(herbs || ride || heal || heavy);
            sweep.gameObject.SetActive(crew || ride);
            boss.gameObject.SetActive(crew || heavy);
            if(herbs)
            {
                float turn=Ease(2,3.54f,t);
                for(int i=0;i<4;i++)
                    Pose(actors[i],Point((i-1.5f)*1.94f,3.2f),
                        Quaternion.Euler(0,180+Mathf.Lerp((i-1.5f)*18,i<2?-89:89,turn),0),
                        t<5?Idle:Death,t<5?idle:t-25);
                View(new(0,1.45f,-3.47f),new(0,.84f,3.2f),38);
            }
            else if(crew)
            {
                float turn=t<10 ? Ease(7,8.5f,t) : .22f;
                Pose(sweep,Point(-1.69f,3.2f),Quaternion.Euler(0,166-72*turn,0),
                     t<10?Idle:Death,t<10?idle:(t-26.25f)/1.1f);
                Pose(boss,Point(1.03f,3.2f),Quaternion.Euler(0,191+72*turn,0),
                     t<10?Idle:Death,t<10?idle:(t-26.25f)/1.8f);
                if(t<10)View(new(-.05f,2.13f,-4.49f),new(0,2.05f,3.2f),35.2f);
                else View(new(1,4.2f,-4.9f),new(0,1.45f,4.4f),36);
            }
            else if(fire)
            {
                for(int i=0;i<3;i++)
                {
                    Seat(i);
                    pots[i].Sample(Idle,idle);
                    float u=t-Volley-.125f*i;
                    launchers[i].Sample(Attack,u/1.2f);
                    float age=u-.6f;
                    if(age<0 || age>=Flight)continue;
                    shots[i].gameObject.SetActive(true);
                    var p=Vector3.Lerp(launch[i],Point((i-1)*2.8f,2.94f),age/Flight);
                    p.y+=.5f*9.81f*age*(Flight-age);
                    shots[i].SetPositionAndRotation(p,Quaternion.Euler(290*age,0,65*age));
                }
                View(new(5.65f,3.98f,5.85f),new(0,1.12f,-1.03f),36);
            }
            else if(ride)
            {
                float age=t-Glide;
                float z=age<0?-1.32f*age:-4.6f*Ease(-.14f,1.68f,age);
                var p=Point(0,z);
                var angle=Quaternion.Euler(-Pitch*(1-Ease(-.32f,.32f,z)),0,0)*Facing;
                int state=age<0?Walk:age<1.68f?Slide:Attack;
                float phase=age<0?(age+1)*30/28:age<1.68f?age:(age-1.68f)*30/28;
                Pose(sweep,p,angle,state,Mathf.Repeat(phase,1));
                Pose(guard,Point(0,-5.75f),Incline,Attack,(age-2)*30/21);
                float bite=Ease(1,1.69f,age);
                View(p+new Vector3(3.6f+.63f*bite,1.55f,-2.34f),
                    p+new Vector3(0,1.03f-.38f*bite,-.69f*bite),38);
            }
            else if(heal)
            {
                Pose(guard,Point(0,-2.6f),Incline,Recover,(t-16.6f)/1.6f);
                View(new(1.19f,.86f,-.28f),new(0,-.394f,-2.6f),30);
            }
            else
            {
                float u=t-Hammer;
                var p=Point(0,4.78f-.557f*Mathf.Min(0,u));
                Pose(boss,p,Facing,u<0?Walk:Attack,u<0?Mathf.Repeat(u*.5f,1):u/2.6f);
                Pose(guard,Point(0,3.34f),Quaternion.identity,Attack,(u-1.8f)*30/21);
                float swing=Ease(.8f,1.98f,u);
                View(new(.37f+6.32f*swing,2.69f,-2.96f+4.31f*swing),new(0,1.91f,4.56f),43);
            }
            Effects(t,fire);
        }

        void Effects(float t,bool fire)
        {
            for(int i=0;i<actors.Length;i++)
            {
                var skin=actors[i];
                bool show=skin.gameObject.activeSelf && !(fire && i<3) && (t<25.72f || t>=26.25f && t<27.25f);
                shadows[i].gameObject.SetActive(show);
                if(!show)continue;
                var p=skin.transform.position;
                shadows[i].SetPositionAndRotation(p+Vector3.up*.034f,
                    Quaternion.Euler(90-Pitch*(1-Ease(-.32f,.32f,p.z)),0,0));
            }
            glow.intensity=.7f+5*(Ease(22.39f,23,t)-Ease(23.49f,23.77f,t));
            for(int i=0;i<smoke.Length;i++)
            {
                var puff=smoke[i];
                bool active=boss.gameObject.activeSelf && t<26.35f;
                puff.gameObject.SetActive(active);
                if(!active)continue;
                float age=Mathf.Repeat(t*.79f+i/(float)smoke.Length,1);
                puff.position=chimney.position+new Vector3(.105f*Mathf.Sin(11*age+t*4)+.48f*age,
                    .04f+1.03f*age,.09f*Mathf.Sin(i+t*2));
                puff.localScale=Vector3.one*(.19f+.24f*age)*(1-Ease(.59f,1,age));
            }
        }
    }
}
