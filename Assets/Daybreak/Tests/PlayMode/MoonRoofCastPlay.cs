#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using static Daybreak.MoonRoofCastReview;

namespace Daybreak.Tests
{
    public sealed class MoonRoofCastPlay
    {
        MoonRoofCastReview view;
        Mesh baked;

        [UnitySetUp]
        public IEnumerator Open()
        {
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                "Assets/Scenes/MoonRoofCastReview.unity",new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            view=Object.FindAnyObjectByType<MoonRoofCastReview>();
            baked=new Mesh();
        }

        [TearDown]
        public void Close()=>Object.Destroy(baked);

        static Transform Pin(ActorSkin skin,string name)=>
            skin.GetComponentInChildren<SkinnedMeshRenderer>().bones.Single(b=>b.name==name);

        [Test]
        public void AllTwentyMotionsDeformTheMeshAndLoopsMatch()
        {
            view.Hold(0);
            var skins=new[]{view.cone,view.star,view.guard,view.honey,view.conductor};
            float[] heights={1.44f,1.82f,1.584f,1.433f,2.19f};
            int total=0;
            for(int i=0;i<skins.Length;i++)
            {
                var actor=skins[i];
                var part=actor.GetComponentInChildren<SkinnedMeshRenderer>();
                foreach(var clip in actor.animator.runtimeAnimatorController.animationClips)
                {
                    int state=Animator.StringToHash("Base Layer."+clip.name);
                    string id=actor.name+" "+clip.name;
                    Assert.IsTrue(actor.animator.HasState(0,state),id);
                    actor.Sample(state,0);
                    part.BakeMesh(baked);
                    var rest=baked.vertices;
                    if(clip.name=="Idle")
                    {
                        var world=rest.Select(v=>part.transform.TransformPoint(v).y).ToArray();
                        Assert.AreEqual(0,world.Min(),.012f,id);
                        Assert.AreEqual(heights[i],world.Max(),.03f,id);
                    }
                    float Delta()=>baked.vertices.Zip(rest,(a,b)=>(a-b).magnitude).Max();
                    actor.Sample(state,.42f);
                    part.BakeMesh(baked);
                    Assert.Greater(Delta(),.01f,id);
                    if(clip.isLooping)
                    {
                        actor.Sample(state,.9999f);
                        part.BakeMesh(baked);
                        Assert.Less(Delta(),.005f,id);
                    }
                    total++;
                }
            }
            Assert.AreEqual(20,total);
        }

        [Test]
        public void BothReleasesMatchTheRigAndClearTheTiles()
        {
            view.Hold(Launch);
            var seed=Pin(view.star,"Shot");
            Assert.Less(Vector3.Distance(seed.position,view.seed.position),.002f);
            Assert.Greater(seed.localScale.x,.98f);
            for(int i=1;i<40;i++)
            {
                view.Hold(Launch+Flight*i/40);
                var pos=view.seed.position;
                Assert.Greater(pos.y-RoofPairReview.Surface(pos.z),.33f);
                if(i==1)Assert.Less(seed.localScale.x,.02f);
                if(i==20)Assert.Greater(pos.y,2.7f);
            }
            view.Hold(Launch+Flight+.01f);
            Assert.IsFalse(view.seed.gameObject.activeSelf);
            Assert.Greater(seed.localScale.x,.98f);
            view.Hold(Release);
            var nectar=Pin(view.honey,"Nectar");
            Assert.Less(Vector3.Distance(nectar.position,view.drop.position),.002f);
            Assert.AreEqual(nectar.localScale.x,view.drop.localScale.x,.005f);
            view.Hold(Release+.04f);
            Assert.Less(nectar.localScale.x,.02f);
            view.Hold(18.42f);
            var drop=view.drop.GetComponent<MeshRenderer>();
            Assert.IsTrue(drop.gameObject.activeSelf);
            Assert.That(drop.bounds.min.y,Is.InRange(.02f,.06f));
            Assert.Greater(nectar.localScale.x,.98f);
        }

        [Test]
        public void SignalKeepsTheDiskBesideTheCapAndTheHandOnTheWhistle()
        {
            view.Hold(22.11f);
            var beacon=Pin(view.conductor,"Beacon");
            var cap=Pin(view.conductor,"Cap");
            var whistle=Pin(view.conductor,"Whistle");
            var wrist=Pin(view.conductor,"Wrist_L");
            float rest=whistle.position.y;
            for(int f=0;f<=57;f++)
            {
                view.Hold(22.11f+f/30f);
                if(f>=28 && f<=36)
                {
                    Assert.Greater(whistle.position.y,rest+.3f);
                    Assert.Less(Vector3.Distance(whistle.position,wrist.position),.224f);
                    Assert.Greater(beacon.position.y,1.66f);
                }
                if(beacon.position.y>1.54f)
                    Assert.Greater(cap.position.x-beacon.position.x,.35f,"frame "+f);
            }
            Assert.AreEqual(rest,whistle.position.y,.002f);
        }

        [Test]
        public void SignalmanKeepsContactWhenFalling()
        {
            view.Hold(25.98f);
            var part=view.conductor.GetComponentInChildren<SkinnedMeshRenderer>();
            for(int f=0;f<=33;f++)
            {
                view.Hold(25.98f+f/30f);
                part.BakeMesh(baked);
                Assert.AreEqual(0,baked.vertices.Min(v=>part.transform.TransformPoint(v).y),.005f,"frame "+f);
            }
        }

        [UnityTest]
        public IEnumerator ReplayingRestoresTheWholeCastAfterTheBurstAndWilt()
        {
            float start=view.Seconds;
            yield return null;
            yield return null;
            Assert.Greater(view.Seconds,start);
            view.Hold(7.99f);
            Assert.Less(Pin(view.cone,"Root").localScale.x,.01f);
            view.Hold(14.61f);
            Assert.Greater(Pin(view.guard,"Canopy").localScale.x,1.42f);
            view.Hold(Period-.01f);
            foreach(var plant in new[]{view.cone,view.star,view.guard,view.honey})
                Assert.Less(Pin(plant,"Root").localScale.x,.01f);
            view.Resume();
            yield return new WaitForSeconds(.12f);
            Assert.Less(view.Seconds,2);
            foreach(var skin in new[]{view.cone,view.star,view.guard,view.honey,view.conductor})
            {
                Assert.True(skin.gameObject.activeSelf);
                Assert.AreEqual(1,Pin(skin,"Root").localScale.x,.001f);
            }
            Assert.False(view.seed.gameObject.activeSelf || view.drop.gameObject.activeSelf);
        }
    }
}
#endif
