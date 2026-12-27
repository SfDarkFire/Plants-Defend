#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using static Daybreak.MistPairReview;

namespace Daybreak.Tests
{
    public sealed class MistPairPlay
    {
        MistPairReview review;
        Mesh baked;

        [UnitySetUp]
        public IEnumerator Open()
        {
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                "Assets/Scenes/MistPairReview.unity",new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            review=Object.FindAnyObjectByType<MistPairReview>();
            baked=new Mesh();
        }

        [TearDown]
        public void Close() => Object.Destroy(baked);

        [UnityTest]
        public IEnumerator AllTenClipsDeformAndBothActorsStandOnTheLawn()
        {
            review.Hold(0);
            foreach(var skin in new[]{review.flower,review.brewer})
            {
                var renderer=skin.GetComponentInChildren<SkinnedMeshRenderer>();
                foreach(var clip in skin.animator.runtimeAnimatorController.animationClips)
                {
                    var state=Animator.StringToHash("Base Layer."+clip.name);
                    Assert.IsTrue(skin.animator.HasState(0,state));
                    skin.Sample(state,0);
                    renderer.BakeMesh(baked);
                    var rest=baked.vertices;
                    if(clip.name=="Idle")
                    {
                        var y=rest.Select(v=>renderer.transform.TransformPoint(v).y).ToArray();
                        Assert.That(y.Min(),Is.InRange(-.01f,.025f));
                        float expected=skin==review.flower?1.53f:2.08f;
                        Assert.That(y.Max(),Is.EqualTo(expected).Within(.09f));
                    }
                    skin.Sample(state,.42f);
                    renderer.BakeMesh(baked);
                    Assert.True(baked.vertices.Where((v,i)=>(v-rest[i]).sqrMagnitude>.000025f).Any(),clip.name);
                }
            }
            review.Hold(13.99f);
            var fallen=review.brewer.GetComponentInChildren<SkinnedMeshRenderer>();
            fallen.BakeMesh(baked);
            Assert.That(baked.vertices.Min(v=>fallen.transform.TransformPoint(v).y),Is.InRange(-.015f,.04f));
            yield return null;
        }

        [UnityTest]
        public IEnumerator SteamAndDewStayAttachedAndReset()
        {
            float before=review.Seconds;
            yield return new WaitForSeconds(.14f);
            Assert.Greater(review.Seconds,before);
            review.Hold(4.6f);
            var spout=review.Spout.position;
            review.Hold(5.42f);
            Assert.Greater(Vector3.Distance(review.Spout.position,spout),.1f);
            review.Hold(Release);
            Assert.True(review.Drop.GetComponent<Renderer>().enabled);
            Assert.Less(Vector3.Distance(review.Dew.position,review.Drop.position),.005f);
            review.Hold(Release+.1f);
            Assert.Less(review.Dew.localScale.x,.06f);
            Assert.Greater(review.Drop.position.z,review.Launch.z);
            review.Hold(Hit+.1f);
            Assert.False(review.Drop.GetComponent<Renderer>().enabled);
            Assert.True(review.Mark.GetComponent<Renderer>().enabled);
            Assert.Greater(review.Mark.position.y,2.1f);
            review.Hold(Duration);
            Assert.False(review.Mark.GetComponent<Renderer>().enabled);
            Assert.Greater(review.Dew.localScale.x,.9f);
            yield return null;
        }

        [UnityTest]
        public IEnumerator BoilerClearsTheFenceAndBothRamps()
        {
            review.Hold(0);
            var actor=review.brewer.transform;
            var r=actor.GetComponentInChildren<SkinnedMeshRenderer>();
            // Use the deformed vertices, even with Read/Write disabled on the imported mesh.
            r.BakeMesh(baked);
            var initial=baked.vertices;
            var tank=r.bones.Single(b=>b.name=="Copper");
            var origin=tank.position;
            tank.position+=Vector3.up;
            r.BakeMesh(baked);
            tank.position=origin;
            var shifted=baked.vertices;
            var boiler=Enumerable.Range(0,initial.Length)
                .Where(i=>(shifted[i]-initial[i]).sqrMagnitude>.00001f).ToArray();
            Assert.Greater(boiler.Length,200);
            float clearance=float.PositiveInfinity;
            for(int frame=0;frame<=Mathf.CeilToInt(30*FenceRoute.Ground);frame++)
            {
                float t=frame/30f;
                review.Hold(Ladder+t);
                Assert.Less(Vector3.Distance(actor.position,FenceRoute.Position(X,t)),.001f);
                r.BakeMesh(baked);
                var vertices=baked.vertices;
                foreach(int i in boiler)
                {
                    var p=r.transform.TransformPoint(vertices[i]);
                    // Top of the platform plus the slope through the centres of the steps.
                    float dz=Mathf.Abs(p.z-FenceRoute.FenceZ);
                    float height=FenceRoute.Height-Mathf.Max(0,dz-.6f)*1.125f;
                    clearance=Mathf.Min(clearance,p.y-Mathf.Max(0,height));
                }
            }
            Assert.Greater(clearance,.13f);
            yield return null;
        }
    }
}
#endif
