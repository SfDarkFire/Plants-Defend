#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using static Daybreak.RoofPairReview;

namespace Daybreak.Tests
{
    public sealed class RoofPairPlay
    {
        RoofPairReview review;
        Mesh baked;

        [UnitySetUp]
        public IEnumerator Open()
        {
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                "Assets/Scenes/RoofPairReview.unity",new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            review=Object.FindAnyObjectByType<RoofPairReview>();
            baked=new Mesh();
        }

        [TearDown]
        public void Close() => Object.Destroy(baked);

        [UnityTest]
        public IEnumerator TheActorsAreGroundedAndEveryClipDeformsTheMesh()
        {
            review.Hold(.7f);
            foreach(var skin in new[]{review.rowan,review.roofer})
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
                        Assert.AreEqual(skin==review.rowan?1.71f:2.11f,heights.Max(),.055f);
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
            review.Hold(18.3f);
            var fallen=review.roofer.GetComponentInChildren<SkinnedMeshRenderer>();
            fallen.BakeMesh(baked);
            Assert.That(baked.vertices.Min(p=>fallen.transform.TransformPoint(p).y),Is.InRange(-.025f,.03f));
            yield return null;
        }

        [UnityTest]
        public IEnumerator VolleyTravelsFromThreeSocketsAboveTheShieldAndResets()
        {
            float t=review.Seconds;
            yield return null;
            Assert.Greater(review.Seconds,t);
            var bones=review.rowan.GetComponentInChildren<SkinnedMeshRenderer>().bones;
            for(int i=0;i<3;i++)
            {
                var socket=bones.Single(b=>b.name=="Berry"+i);
                var berry=review.fruit[i];
                review.Hold(Release(i)-.05f);
                Assert.False(berry.gameObject.activeSelf);
                Assert.Greater(socket.localScale.x,.9f);
                review.Hold(Release(i));
                Assert.True(berry.gameObject.activeSelf);
                Assert.Less(socket.localScale.x,.01f);
                Assert.Less(Vector3.Distance(berry.position,socket.position),.005f);
                Assert.Less(berry.position.z,0);
                review.Hold(Release(i)+Flight*.5f);
                Assert.Greater(berry.position.y,3);
                review.Hold(Release(i)+Flight*.91f);
                Assert.Greater(berry.position.z,1.58f);
                Assert.Greater(berry.position.y,2);
                review.Hold(Release(i)+Flight+.01f);
                Assert.False(berry.gameObject.activeSelf);
            }
            review.Hold(10.55f);
            Assert.True(review.fruit.All(b=>b.gameObject.activeSelf));
            Assert.Greater(Vector3.Dot(review.pot.transform.up,Vector3.up),.94f);
            Assert.AreEqual(.444f,Vector3.Distance(review.pot.transform.position,review.rowan.transform.position),.001f);
            review.Hold(Duration+.4f);
            Assert.True(review.fruit.All(f=>!f.gameObject.activeSelf));
            Assert.True(bones.Where(b=>b.name.StartsWith("Berry")).All(b=>b.localScale.x>.99f));
            Assert.False(review.pot.gameObject.activeSelf);
        }

        [UnityTest]
        public IEnumerator ShoesFollowTheSlopeAndShieldLosesOneTileAtATime()
        {
            var r=review.roofer.GetComponentInChildren<SkinnedMeshRenderer>();
            for(int i=0;i<120;i++)
            {
                review.Hold(5+i/30f);
                r.BakeMesh(baked);
                float above=baked.vertices.Select(p=>r.transform.TransformPoint(p)).Min(p=>p.y-Surface(p.z));
                Assert.That(above,Is.InRange(-.045f,.115f),"Frame "+i);
            }
            var tiles=r.bones.Where(b=>b.name.StartsWith("Tile")).ToArray();
            Assert.AreEqual(3,tiles.Length);
            for(int k=0;k<=3;k++)
            {
                review.Hold(13+.5f*k);
                Assert.AreEqual(k,tiles.Count(b=>b.localScale.x<.01f));
            }
            review.Hold(.82f);
            Assert.True(tiles.All(b=>b.localScale.x>.99f));
            yield return null;
        }
    }
}
#endif
