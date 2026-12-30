#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Daybreak.Tests
{
    public sealed class DaylightPlay
    {
        DaylightReview review;

        [UnitySetUp]
        public IEnumerator Open()
        {
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                "Assets/Scenes/DaylightReview.unity",new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            review=Object.FindAnyObjectByType<DaylightReview>();
        }

        [UnityTest]
        public IEnumerator InspectBothRowsWhilePosesAreFrozen()
        {
            float t=review.Clock;
            yield return null;
            yield return null;
            Assert.Greater(review.Clock,t);
            review.Paused=true;
            review.Select(2);
            review.Home();
            var camera=review.lens;
            var p=camera.transform.position;
            review.Walk(Vector2.up,1);
            Assert.AreEqual(p+Vector3.forward,camera.transform.position);
            Assert.AreEqual(51,review.cast.Length);
            for(int i=0;i<review.cast.Length;i++)
            {
                review.Inspect(i);
                var actor=review.cast[i];
                Assert.Greater(Vector3.Dot(actor.transform.forward,-camera.transform.forward),.96f);
                var center=camera.WorldToViewportPoint(actor.transform.position+Vector3.up);
                Assert.That(center.x,Is.InRange(.47f,.53f));
                Assert.Greater(center.z,0);
                Assert.AreEqual(DaylightReview.IsPlant(i)?ActorSkin.Idle:ActorSkin.Walk,
                    actor.animator.GetCurrentAnimatorStateInfo(0).fullPathHash);
            }
            yield return null;
            Assert.AreEqual(0,review.Clock);
            review.Home();
            review.Select(0);
            review.Paused=false;
        }

        [UnityTest]
        public IEnumerator GalleryRetainsDayPositionsAndShowsTheDash()
        {
            review.Paused=true;
            review.Night();
            Assert.AreEqual(DaylightReview.NightCenter,review.lens.transform.position.x);
            for(int i=0;i<review.cast.Length;i++)
            {
                bool flower=DaylightReview.IsPlant(i);
                float mid=i<12?(flower?3:9):i<20?(flower?14:18):i<28?(flower?22:26):i<36?(flower?30:34):i<44?(flower?38:42):(flower?46:49.5f);
                float shift=i<12?0:i<20?DaylightReview.NightCenter:i<28?DaylightReview.PoolCenter:i<36?DaylightReview.MistCenter:i<44?DaylightReview.RoofCenter:DaylightReview.StarCenter;
                float spacing=i>=41 && !flower?3.375f:2.25f;
                Assert.AreEqual(new Vector3(shift+(i-mid)*spacing,0,flower?4:-4),review.cast[i].transform.position);
            }
            var sleeper=review.cast.Single(c=>c.name=="SleepwalkerActor");
            review.Select(5);
            yield return null;
            Assert.IsFalse(sleeper.plates.enabled);
            Assert.AreEqual(ActorSkin.Dash,sleeper.animator.GetCurrentAnimatorStateInfo(0).fullPathHash);
            review.Select(1);
            Assert.IsTrue(sleeper.plates.enabled);
            Assert.IsTrue(review.lamplighter.GetComponentInChildren<Light>().enabled);
            review.lamplighter.Lamp(false);
            Assert.IsFalse(review.lamplighter.GetComponentInChildren<Light>().enabled);
        }

        [UnityTest]
        public IEnumerator PoolCrewPerformsSpecialsAndCrossesTheFence()
        {
            review.Paused=true;
            review.Pool();
            Assert.AreEqual(DaylightReview.PoolCenter,review.lens.transform.position.x);
            foreach(var slot in new[]{6,7,8})
            {
                review.Select(slot);
                yield return null;
                for(int i=25;i<=27;i++)
                {
                    string clip=slot==7?"Climb":slot==8?"Descend":i==25?"Row":i==26?"Dive":"Catch";
                    Assert.True(review.cast[i].animator.GetCurrentAnimatorStateInfo(0).IsName("Base Layer."+clip),clip);
                }
            }
        }

        [UnityTest]
        public IEnumerator NightPoolHasItsOwnSpecials()
        {
            review.Paused=true;
            review.Mist();
            Assert.AreEqual(DaylightReview.MistCenter,review.lens.transform.position.x);
            review.Walk(Vector2.right,4.5f);
            Assert.AreEqual(DaylightReview.MistCenter+4.5f,review.lens.transform.position.x);
            foreach(var slot in new[]{6,7,8})
            {
                review.Select(slot);
                yield return null;
                for(int i=33;i<36;i++)
                {
                    var clip=slot==7?"Climb":slot==8?"Descend":i==33?"Vent":i==34?"Swim":"Heal";
                    Assert.True(review.cast[i].animator.GetCurrentAnimatorStateInfo(0).IsName("Base Layer."+clip),clip);
                }
            }
            review.Select(5);
            Assert.IsTrue(review.cast[34].animator.GetCurrentAnimatorStateInfo(0).IsName("Base Layer.Dash"));
        }

        [UnityTest]
        public IEnumerator RoofSpecialsAndStovemakerFraming()
        {
            review.Roof();
            Assert.AreEqual(DaylightReview.RoofCenter,review.lens.transform.position.x);
            review.Select(6);
            bool Plays(int i,string clip)=>review.cast[i].animator.GetCurrentAnimatorStateInfo(0).IsName("Base Layer."+clip);
            Assert.True(Plays(38,"Recover") && Plays(41,"Brace") && Plays(42,"Slide"));
            yield return new WaitForSecondsRealtime(.88f);
            Assert.True(Plays(41,"Shatter"));
            review.Inspect(43);
            foreach(float y in new[]{0f,4.35f})
            {
                var uv=review.lens.WorldToViewportPoint(review.cast[43].transform.position+Vector3.up*y);
                Assert.That(uv.y,Is.InRange(.02f,.98f));
            }
        }

        [UnityTest]
        public IEnumerator StarlightPlaysThreeConsecutivePressStrokes()
        {
            review.Stars();
            Assert.AreEqual(DaylightReview.StarCenter,review.lens.transform.position.x);
            review.Select(6);
            bool Plays(int i,string clip)=>review.cast[i].animator.GetCurrentAnimatorStateInfo(0).IsName("Base Layer."+clip);
            Assert.True(Plays(44,"Burst") && Plays(46,"Charge") && Plays(47,"Open") && Plays(50,"Whistle"));
            Assert.True(Plays(49,"Rivet1"));
            var plates=review.cast[49].GetComponentsInChildren<Transform>().Where(t=>t.name.StartsWith("Plate")).ToArray();
            Assert.AreEqual(3,plates.Length);
            for(int i=1;i<=3;i++)
            {
                yield return new WaitUntil(()=>review.Clock>=i*1.5f+.18f);
                Assert.True(Plays(49,"Rivet"+(i%3+1)));
                Assert.AreEqual(i%3,plates.Count(p=>p.localScale.x<.01f));
            }
            review.InspectFall();
            Assert.True(Plays(49,"Death"));
            Assert.True(plates.All(p=>p.localScale.x>.9f));
        }

        [UnityTest]
        public IEnumerator BothKneesLandBeforeTheTorso()
        {
            review.Paused=true;
            review.Pool();
            review.InspectFall();
            var camera=review.lens;
            var boat=review.cast[25];
            foreach(var p in new[]{Vector3.up*2.35f,Vector3.forward*2.1f,Vector3.back*.72f})
            {
                var uv=camera.WorldToViewportPoint(boat.transform.position+p);
                Assert.That(uv.x,Is.InRange(.02f,.98f));
                Assert.That(uv.y,Is.InRange(.02f,.98f));
            }
            var enemies=review.cast.Where(a=>a.animator.HasState(0,ActorSkin.Walk)).ToArray();
            Assert.AreEqual(19,enemies.Length);
            foreach(var actor in enemies)
            {
                var bones=actor.GetComponentsInChildren<Transform>();
                Vector3 Joint(string id) => actor.transform.InverseTransformPoint(bones.Single(b=>b.name==id).position);
                actor.Sample(ActorSkin.Death,0);
                float from=Joint("Knee_L").z;
                foreach(int frame in new[]{18,23,43,54})
                {
                    actor.Sample(ActorSkin.Death,frame/54f);
                    var left=Joint("Knee_L");
                    var right=Joint("Knee_R");
                    var head=Joint("Head");
                    string label=actor.name+" "+frame;
                    Assert.That(left.z-from,Is.InRange(.28f,.36f),label);
                    Assert.AreEqual(left.y,right.y,.008f,label);
                    Assert.AreEqual(left.z,right.z,.008f,label);
                    bool giant=actor.name=="StovemakerActor";
                    bool shield=actor.name=="RooferActor";
                    if(frame<24)
                    {
                        bool wide=actor.name is "MistBrewerActor" or "OrganistActor" or "RiveterActor";
                        Assert.That(left.y,Is.InRange(.03f,giant?.31f:wide || shield?.16f:.12f),label);
                        Assert.Greater(head.y,giant?1.9f:.78f,label);
                    }
                    else
                    {
                        Assert.Less(head.y,giant?1.1f:shield?.69f:.65f,label);
                        Assert.Greater(head.z,left.z+.48f,label);
                    }
                }
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator AllClipsDeformAndFeetStayOnFloor()
        {
            review.Paused=true;
            var mesh=new Mesh();
            try
            {
                foreach(var actor in review.cast)
                {
                    var all=actor.GetComponentsInChildren<SkinnedMeshRenderer>();
                    var body=all.Single(r=>r!=actor.plates && r.name!="Glass" && r.name!="Dew" && r.name!="Highlight");
                    foreach(var clip in actor.animator.runtimeAnimatorController.animationClips)
                    {
                        string info=actor.name+" "+clip.name;
                        int state=Animator.StringToHash("Base Layer."+clip.name);
                        actor.Sample(state,0);
                        body.BakeMesh(mesh);
                        var first=mesh.vertices;
                        actor.Sample(state,.42f);
                        body.BakeMesh(mesh);
                        Assert.Greater(mesh.vertices.Select((v,i)=>(v-first[i]).magnitude).Max(),.009f,info);
                        bool enemy=actor.animator.HasState(0,ActorSkin.Walk);
                        int frames=Mathf.RoundToInt(clip.length*clip.frameRate);
                        for(int f=0;f<=frames;f++)
                        {
                            actor.Sample(state,(float)f/frames);
                            float min=float.MaxValue,max=float.MinValue;
                            foreach(var part in all)
                            {
                                part.BakeMesh(mesh);
                                var matrix=part.transform.localToWorldMatrix;
                                if(clip.name=="Death" && f==18 && part==body
                                   && (actor.name is "MistBrewerActor" or "BobberActor" or "OrganistActor"
                                       or "RooferActor" or "SweepActor" or "StovemakerActor"
                                       or "RiveterActor" or "SignalmanActor"))
                                {
                                    var weights=part.sharedMesh.boneWeights;
                                    var points=mesh.vertices;
                                    var joints=part.bones;
                                    foreach(var id in new[]{"Knee_L","Knee_R"})
                                    {
                                        int index=System.Array.FindIndex(joints,b=>b.name==id);
                                        float gap=float.MaxValue;
                                        for(int j=0;j<points.Length;j++)
                                            if(weights[j].boneIndex0==index)
                                                gap=Mathf.Min(gap,matrix.MultiplyPoint3x4(points[j]).y);
                                        Assert.That(gap,Is.InRange(-.006f,.006f),info+" "+id);
                                    }
                                }
                                foreach(var v in mesh.vertices)
                                {
                                    float y=matrix.MultiplyPoint3x4(v).y;
                                    min=Mathf.Min(min,y);
                                    max=Mathf.Max(max,y);
                                }
                            }
                            Assert.That(min,Is.InRange(-.006f,.006f),info+" frame "+f);
                            if(clip.name=="Idle")
                            {
                                bool giant=actor.name=="StovemakerActor";
                                float low=giant?3.8f:enemy?2f:actor.name=="RootpotActor"?.47f:
                                    actor.name is "FloatbudActor" or "HouseleekActor"?.65f:.89f;
                                Assert.That(max,Is.InRange(low,giant?4.8f:enemy?2.8f:2.08f),info);
                            }
                        }
                    }
                    yield return null;
                }
            }
            finally { Object.Destroy(mesh); }
        }
    }
}
#endif
