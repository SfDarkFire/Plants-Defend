using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Daybreak
{
    // One dynamic batch for the inspection scene. Shapes are evaluated at a given
    // instant so pausing or jumping between shots never leaves a stray particle.
    sealed class FlywheelEffects
    {
        readonly FlywheelReview stage;
        readonly Mesh mesh;
        readonly List<Vector3> pos=new(1024);
        readonly List<Vector4> uv=new(1024);
        readonly List<Color> tint=new(1024);
        readonly List<int> index=new(1536);
        static readonly Vector3 X=Vector3.right,Y=Vector3.up,Z=Vector3.forward;
        Vector3 right,up;
        static readonly Color ash=new(.053f,.045f,.063f,1);
        static readonly Color flare=new(1.7f,.41f,.033f,1);
        static readonly Color yellow=new(2.5f,1.14f,.155f,1);

        public FlywheelEffects(FlywheelReview review)
        {
            stage=review;
            var go=new GameObject("Flywheel · Smoke and sparks",typeof(MeshFilter),typeof(MeshRenderer));
            go.transform.SetParent(stage.transform,false);
            mesh=new Mesh {name="Furnace"};
            mesh.MarkDynamic();
            go.GetComponent<MeshFilter>().sharedMesh=mesh;
            var r=go.GetComponent<MeshRenderer>();
            r.sharedMaterial=stage.effects;
            r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows=false;
        }

        public void Dispose()=>Object.Destroy(mesh);

        void Quad(Vector3 p,Vector3 a,Vector3 b,Color c,float strength,int mode=0,float noise=0)
        {
            if(strength<=.001f)return;
            int k=pos.Count;
            pos.Add(p-a-b);pos.Add(p+a-b);pos.Add(p+a+b);pos.Add(p-a+b);
            uv.Add(new(-1,-1,mode,noise));uv.Add(new(1,-1,mode,noise));
            uv.Add(new(1,1,mode,noise));uv.Add(new(-1,1,mode,noise));
            c.a=strength;
            tint.Add(c);tint.Add(c);tint.Add(c);tint.Add(c);
            index.Add(k);index.Add(k+1);index.Add(k+2);
            index.Add(k);index.Add(k+2);index.Add(k+3);
        }

        void Glow(Vector3 p,float size,Color c,float strength)
            =>Quad(p,right*size,up*size,c,strength);

        static float Ramp(float a,float b,float t)=>SmoothStep(0,1,(t-a)/(b-a));
        static float Noise(int i)=>Repeat(Sin(31.3f*i+4.267f)*742.45f,1);
        Vector3 At(string id)=>stage.Joint(id).position;

        void Flue(Vector3 source,float clock,float heat,bool broken=false)
        {
            for(int j=0;j<12;j++)
            {
                float age=Repeat(clock*.435f+j/12f,1);
                float r=Noise(82+j);
                float x=(broken?.7f:-1.6f)*Sqrt(age)+(.34f-r)*age;
                float y=age*(3.46f+1.78f*r);
                float w=.48f+age*(1.9f+Noise(j));
                var p=source+new Vector3(x,y,.4f*age+.21f*Sin(9*age+j));
                float a=heat*(broken?.71f:.39f)*Ramp(0,.15f,age)*(1-Ramp(.4f,1,age));
                Quad(p,w*right,w*up,broken?ash:new Color(.103f,.15f,.23f),a,1,j*2.7f+age*.65f);
            }
        }

        void Scatter(Vector3 p,float t,int n,int seed,float force=1)
        {
            if(t<0 || t>1.49f)return;
            for(int j=0;j<n;j++)
            {
                int i=j+seed;
                float age=t-.102f*Noise(i*2);
                float life=.29f+1.08f*Noise(i+52);
                if(age<0 || age>life)continue;
                float a=6.283f*Noise(i);
                float speed=force*(1.5f+6.6f*Noise(i+24));
                var v=new Vector3(Cos(a),.83f+Sin(a),-Noise(i+7))*speed;
                var point=p+age*(v-Y*(age*8));
                float alpha=1-Ramp(.31f,1,age/life);
                var axis=(v-Y*(age*16))*.018f;
                var across=Vector3.Cross(axis,stage.eye.transform.forward).normalized*.022f;
                Quad(point,axis,across,Color.Lerp(flare,yellow,Noise(i+3)),alpha,2);
                Glow(point,.173f,flare,alpha*.59f);
            }
        }

        void Landing(float t)
        {
            const float impact=FlywheelReview.Impact;
            float strength=Ramp(impact-3.1f,impact-2.85f,t)*(1-Ramp(impact,impact+.3f,t));
            Vector3 center=stage.Target;
            var along=stage.GroundTilt*Z;
            if(strength>0)
            {
                float pulse=.57f+.43f*Square(Cos((impact-t)*6.24f));
                for(int i=0;i<2;i++)
                    for(int j=0;j<3;j++)
                    {
                        var p=center+X*(2.8f*i-1.4f)+Z*(2.45f*(j-1));
                    p.y=stage.GroundHeight(p.z)+.065f;
                        Quad(p,X*1.35f,along*1.177f,new Color(1,.052f,.006f),strength*pulse*.21f,4);
                    }
                for(int j=0;j<3;j++)
                    Quad(center+X*((j-1)*2.8f),along*3.667f,X*.049f,yellow,pulse*strength,2);
                for(int j=0;j<4;j++)
                    Quad(center+along*((j-1.5f)*2.45f),X*2.8f,Z*.079f,flare,pulse*strength,2);
                foreach(int dir in signs)
                {
                    Quad(center+X*(dir*2.78f),along*3.68f,X*.182f,flare,.47f*strength,2);
                    Quad(center+along*(dir*3.64f),X*2.8f,Z*.176f,yellow,.66f*strength,2);
                    foreach(int edge in signs)Glow(center+X*(dir*2.78f)+Z*(edge*3.64f),.51f,yellow,strength);
                }
            }
            float elapsed=t-impact;
            if(elapsed<-.78f || elapsed>1.48f)return;
            var car=At("Cargo");
            var floor=new Vector3(car.x,.045f+stage.GroundHeight(car.z),car.z);
            Quad(floor,X*3.05f,Z*4.1f,Color.black,.91f*Ramp(-.78f,0,elapsed),3);
            if(elapsed<0)return;
            Scatter(center+X*1.73f-Z*1.94f,elapsed,28,57,.56f);
            Scatter(center-X*1.73f-Z*1.94f,elapsed,28,101,.46f);
            for(int i=0;i<24;i++)
            {
                float a=i*PI/12;
                float life=elapsed/(.65f+.76f*Noise(i+7));
                if(life>1)continue;
                var p=center+new Vector3(Cos(a)*(1.79f+2.96f*life),life*.68f,Sin(a)*(2.91f+1.71f*life));
                float r=.44f+life*1.58f;
                Quad(p,r*right,r*up,new Color(.33f,.146f,.066f),.79f*(1-life),1,i+life);
            }
        }
        static readonly int[] signs={-1,1};
        static float Square(float f)=>f*f;

        public void Draw(float power)
        {
            right=stage.eye.transform.right;
            up=stage.eye.transform.up;
            pos.Clear();uv.Clear();tint.Clear();index.Clear();
            float t=stage.LocalTime;
            float clock=stage.Seconds;
            string action=stage.Action;
            var center=At("CoreLight");
            if(stage.passenger && stage.passenger.gameObject.activeSelf && t>=FlywheelReview.Release)
            {
                var feet=stage.passenger.transform.position+Vector3.up*.053f;
                Quad(feet,X*1.08f,(Z-.2952f*Y)*.738f,Color.black,.72f*(1-Ramp(5.07f,5.55f,t)),3);
            }
            if(action=="Hurl")Landing(t);
            Flue(At("ExhaustHi"),clock,power);
            Flue(At("ExhaustLo"),clock+.456f,power*.76f);
            float open=action=="Breach"?Ramp(.5f,1.22f,t):stage.Damage>=3?1:0;
            if(open>0)
            {
                Flue(center+new Vector3(2.36f,1.62f,.34f),clock,open,true);
                Scatter(center+new Vector3(-2,1.52f,0),Repeat(clock,1.32f),12,143,.62f);
                Scatter(center+new Vector3(1.87f,-.89f,0),Repeat(clock+.63f,1.67f),12,2,.56f);
                Glow(center,4.27f,flare,open*power*(.35f+.16f*Sin(t*12)));
            }
            if(action is "BreakR" or "BreakL")
            {
                var shoulder=center+X*(action=="BreakR"?-4.83f:4.83f)+Y*2.35f+Z*1.67f;
                Scatter(shoulder,t-.304f,53,43);
                Glow(shoulder,3.8f,yellow,Exp(-12*Abs(t-.367f)));
            }
            if(action is "Recoil" or "Breach" or "Shutdown")
            {
                float start=action=="Recoil"?.163f:action=="Shutdown"?.94f:.513f;
                Scatter(center,t-start,63,76);
                Glow(center,4.41f,flare,Exp(-12*Abs(t-start)));
            }
            float pulse=power*(.91f+.08f*Sin(clock*5.42f));
            var main=At("LampBig");
            Glow(main,1.36f,flare,pulse*.42f);
            Glow(At("LampSmall"),.804f,flare,pulse*.416f);
            Quad(main,right*1.83f,up*.036f,yellow,pulse*.17f);
            Glow(At("Beacon")-.245f*stage.eye.transform.forward,.642f,
                new Color(1,.057f,.015f),pulse*(.25f+.49f*Cos(clock*4.74f)));
            if(open<1)Glow(center-Z*.39f,3.84f,flare,pulse*.069f);
            mesh.Clear();
            mesh.SetVertices(pos);
            mesh.SetUVs(0,uv);
            mesh.SetColors(tint);
            mesh.SetTriangles(index,0);
        }
    }
}
