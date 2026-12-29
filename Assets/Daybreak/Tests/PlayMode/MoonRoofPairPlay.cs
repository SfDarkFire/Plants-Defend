#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using static Daybreak.MoonRoofPairReview;

namespace Daybreak.Tests
{
    public sealed class MoonRoofPairPlay
    {
        MoonRoofPairReview review;
        Mesh baked;

        [UnitySetUp]
        public IEnumerator Open()
        {
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                "Assets/Scenes/MoonRoofPairReview.unity",new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            review=Object.FindAnyObjectByType<MoonRoofPairReview>();
            baked=new Mesh();
        }

        [TearDown]
        public void Close() => Object.Destroy(baked);

        [UnityTest]
        public IEnumerator TheActorsAreGroundedAndEveryClipDeformsTheMesh()
        {
            review.Hold(.7f);
            foreach(var skin in new[]{review.plant,review.worker})
            {
                var r=skin.GetComponentInChildren<SkinnedMeshRenderer>();
                foreach(var clip in skin.animator.runtimeAnimatorController.animationClips)
                {
                    var state=Animator.StringToHash("Base Layer."+clip.name);
                    Assert.True(skin.animator.HasState(0,state));
                    skin.Sample(state,0);
                    r.BakeMesh(baked);
                    var rest=baked.vertices;
                    if(clip.name=="Idle")
                    {
                        var heights=rest.Select(v=>r.transform.TransformPoint(v).y).ToArray();
                        Assert.AreEqual(0,heights.Min(),.016f);
                        Assert.AreEqual(skin==review.plant?1.85f:2.11f,heights.Max(),.055f);
                    }
                    skin.Sample(state,.42f);
                    r.BakeMesh(baked);
                    float Delta()=>baked.vertices.Zip(rest,(a,b)=>(a-b).magnitude).Max();
                    Assert.Greater(Delta(),.01f,skin.name+" "+clip.name);
                    if(!clip.isLooping)continue;
                    skin.Sample(state,.9999f);
                    r.BakeMesh(baked);
                    Assert.Less(Delta(),.005f,clip.name);
                }
            }
            var fallen=review.worker.GetComponentInChildren<SkinnedMeshRenderer>();
            for(int i=0;i<=33;i++)
            {
                review.Hold(18+i/30f);
                fallen.BakeMesh(baked);
                Assert.That(baked.vertices.Min(p=>fallen.transform.TransformPoint(p).y),Is.InRange(-.025f,.03f),"Fall frame "+i);
            }
            yield return null;
        }

        [UnityTest]
        public IEnumerator FruitLeavesTheSlingTravelsOverTheCrestAndResets()
        {
            float t=review.Seconds;
            yield return null;
            Assert.Greater(review.Seconds,t);
            var shot=review.plant.GetComponentInChildren<SkinnedMeshRenderer>().bones.Single(b=>b.name=="Shot");
            review.Hold(Launch-.05f);
            Assert.False(review.fruit.gameObject.activeSelf);
            Assert.Greater(shot.localScale.x,.9f);
            review.Hold(Launch);
            Assert.True(review.fruit.gameObject.activeSelf);
            Assert.Less(shot.localScale.x,.01f);
            Assert.Less(Vector3.Distance(review.fruit.position,shot.position),.005f);
            Assert.Less(review.Origin.z,0);
            Assert.True(review.pot.gameObject.activeSelf);
            Assert.AreEqual(.444f,Vector3.Distance(review.pot.transform.position,review.plant.transform.position),.001f);
            review.Hold(Launch+AirTime*.5f);
            Assert.Greater(review.fruit.position.y,3.2f);
            review.Hold(Launch+AirTime+.02f);
            Assert.False(review.fruit.gameObject.activeSelf);
            Assert.Greater(shot.localScale.x,.99f);
            review.Hold(Period+.2f);
            Assert.False(review.pot.gameObject.activeSelf);
            Assert.True(review.plant.gameObject.activeSelf);
        }

        [UnityTest]
        public IEnumerator StrideAndThreeIndependentPlates()
        {
            var r=review.worker.GetComponentInChildren<SkinnedMeshRenderer>();
            for(int i=0;i<90;i++)
            {
                review.Hold(5+i/30f);
                r.BakeMesh(baked);
                float above=baked.vertices.Select(p=>r.transform.TransformPoint(p)).Min(p=>p.y-RoofPairReview.Surface(p.z));
                Assert.That(above,Is.InRange(-.045f,.115f),"Frame "+i);
            }
            var plates=r.bones.Where(b=>b.name.StartsWith("Plate")).OrderBy(b=>b.name).ToArray();
            Assert.AreEqual(3,plates.Length);
            for(int i=0;i<3;i++)
            {
                float start=Forge+i*1.5f;
                review.Hold(start+.95f);
                Assert.False(review.plate.gameObject.activeSelf);
                Assert.AreEqual(i,plates.Count(b=>b.localScale.x<.01f));
                var before=plates[2-i].position;
                review.Hold(start+1.05f);
                Assert.True(review.plate.gameObject.activeSelf);
                Assert.Less(Vector3.Distance(before,review.plate.position),.14f);
                Assert.AreEqual(i+1,plates.Count(b=>b.localScale.x<.01f));
            }
            review.Hold(.85f);
            Assert.False(review.plate.gameObject.activeSelf);
            Assert.True(plates.All(b=>b.localScale.x>.99f));
            yield return null;
        }
    }
}
#endif
