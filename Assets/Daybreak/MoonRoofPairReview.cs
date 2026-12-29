using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using static Daybreak.ActorSkin;
using static Daybreak.RoofPairReview;

namespace Daybreak
{
    // Animation study only. Scrubbing samples the same pose and prop position in either direction.
    public sealed class MoonRoofPairReview : MonoBehaviour
    {
        public ActorSkin plant, worker, pot, recipient;
        public Camera eye;
        public Material shade;
        public Transform fruit, plate;
        public float Seconds { get; private set; }
        public bool Paused { get; private set; }
        public const float Period=20, Windup=8.3f, Launch=Windup+22f/30, AirTime=1.28f, Forge=11;
        public Vector3 Origin { get; private set; }
        Transform leafShadow,bootShadow,coatShadow;
        public static readonly float[] Poses={.77f,3.8f,6.39f,8.75f,9.55f,11.91f,13.66f,16.86f,18.55f};
        static readonly int[] rivets={Animator.StringToHash("Base Layer.Rivet1"),
            Animator.StringToHash("Base Layer.Rivet2"),Animator.StringToHash("Base Layer.Rivet3")};
        static float Ease(float a,float b,float t)=>Mathf.SmoothStep(0,1,(t-a)/(b-a));

        void Start()
        {
            foreach(var skin in new[]{plant,worker,pot,recipient})
                skin.animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
            leafShadow=Shadow(transform,"Leaves",shade,1.58f,1.29f);
            bootShadow=Shadow(transform,"Boots",shade,1.06f,.76f);
            coatShadow=Shadow(transform,"Coat",shade,.88f,.7f);
            var slope=Quaternion.Euler(-Pitch,0,0);
            pot.transform.SetPositionAndRotation(new Vector3(0,Surface(PotZ),PotZ),slope);
            plant.transform.SetPositionAndRotation(pot.transform.position+slope*Vector3.up*.444f,Quaternion.identity);
            plant.Sample(Attack,22f/48);
            Origin=plant.GetComponentInChildren<SkinnedMeshRenderer>().bones.Single(b=>b.name=="Shot").position;
            Show(0);
        }

        void Update()
        {
            var keys=Keyboard.current;
            if(keys!=null)
            {
                if(keys.spaceKey.wasPressedThisFrame)Paused=!Paused;
                if(keys.rKey.wasPressedThisFrame){Paused=false;Show(0);return;}
                for(int i=0;i<Poses.Length;i++)
                    if(keys[(Key)((int)Key.Digit1+i)].wasPressedThisFrame)Hold(Poses[i]);
            }
            if(!Paused)Show(Seconds+Time.deltaTime);
        }

        public void Hold(float t)
        {
            Paused=true;
            Show(t);
        }

        public void Resume()=>Paused=false;

        void View(Vector3 from,Vector3 to,float fov)
        {
            eye.transform.SetPositionAndRotation(from,Quaternion.LookRotation(to-from));
            eye.fieldOfView=fov;
        }

        void Show(float t)
        {
            t=Seconds=Mathf.Repeat(t,Period);
            float idle=Mathf.Repeat(t/2,1);
            bool firing=t>=8 && t<Forge;
            bool fitting=t>=Forge && t<15.5f;
            pot.gameObject.SetActive(firing);
            fruit.gameObject.SetActive(t>=Launch && t<Launch+AirTime);
            plant.gameObject.SetActive(t<5 || firing || t>=15.5f);
            recipient.gameObject.SetActive(fitting);
            plate.gameObject.SetActive(false);

            if(t<5 || t>=18)
            {
                float turn=t<5?Ease(2,3.37f,t):.61f;
                plant.transform.SetPositionAndRotation(new(-1.04f,0,3.2f),Quaternion.Euler(0,169-79*turn,0));
                worker.transform.SetPositionAndRotation(new(1.02f,0,3.2f),Quaternion.Euler(0,191+79*turn,0));
                View(new(.08f,1.26f,-1.62f),new(0,1.04f,3.2f),30);
                if(t>=18)
                    View(new(3.41f,2.65f,-1.23f),new(.53f,.91f,3.38f),35);
                plant.Sample(t<5?Idle:Death,t<5?idle:t-18);
                worker.Sample(t<5?Idle:Death,t<5?idle:(t-18)/1.1f);
            }
            else if(t<8)
            {
                float z=1.9f-(t-5)*1.32f;
                var p=new Vector3(0,Surface(z),z);
                worker.transform.SetPositionAndRotation(p,Quaternion.Euler(-Pitch*(1-Ease(-.32f,.32f,z)),0,0)*Quaternion.Euler(0,180,0));
                worker.Sample(Walk,Mathf.Repeat((t-5)*30/28,1));
                View(p+new Vector3(3.43f,1.68f,-2.16f),p+Vector3.up*1.03f,36);
            }
            else if(firing)
            {
                pot.Sample(Idle,idle);
                plant.transform.SetPositionAndRotation(pot.transform.position+pot.transform.up*.444f,Quaternion.identity);
                plant.Sample(Attack,(t-Windup)/1.6f);
                worker.transform.SetPositionAndRotation(new(0,0,2.38f),Quaternion.Euler(0,180,0));
                worker.Sample(Idle,idle);
                float age=t-Launch, u=age/AirTime;
                var at=Vector3.Lerp(Origin,worker.transform.position+new Vector3(0,2.09f,-.2f),u);
                at.y+=.5f*9.81f*age*(AirTime-age);
                fruit.SetPositionAndRotation(at,Quaternion.Euler(340*u,0,93*u));
                View(new(8.7f,1.69f,-.45f),new(0,1.56f,0),37.4f);
            }
            else if(fitting)
            {
                // Three successive recipients. The armour follows the press until the jaw closes.
                float cycle=(t-Forge)/1.5f;
                int index=Mathf.FloorToInt(cycle);
                float phase=cycle-index;
                worker.transform.SetPositionAndRotation(new(0,0,3.65f),Quaternion.Euler(0,180,0));
                worker.Sample(rivets[index],phase);
                float leave=Ease(.74f,1,phase);
                recipient.transform.SetPositionAndRotation(new(0,0,2.58f-.81f*leave),Quaternion.Euler(0,180,0));
                recipient.Sample(leave>0?Walk:Idle,leave>0?leave*.5f:idle);
                plate.gameObject.SetActive(phase>=.66f);
                plate.SetPositionAndRotation(recipient.transform.position+new Vector3(0,1.09f,.226f),recipient.transform.rotation);
                View(new(3.9f,1.6f,3.95f),new(0,1.09f,3.02f),35.2f);
            }
            else
            {
                plant.transform.SetPositionAndRotation(new(0,0,2.3f),Quaternion.identity);
                worker.transform.SetPositionAndRotation(new(0,0,3.56f),Quaternion.Euler(0,180,0));
                plant.Sample(Idle,idle);
                worker.Sample(Attack,Mathf.Repeat((t-15.5f)*30/28,1));
                View(new(3.84f,1.49f,2.72f),new(0,1.04f,3.06f),37);
            }
            Contact(leafShadow,firing?pot:plant,plant.gameObject.activeSelf && t<18.78f);
            Contact(bootShadow,worker,t<18.77f);
            Contact(coatShadow,recipient,fitting);
        }
    }
}
