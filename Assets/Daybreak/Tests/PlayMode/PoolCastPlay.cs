#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Daybreak.Tests
{
    public sealed class PoolCastPlay
    {
        PoolCastReview review;

        [UnitySetUp]
        public IEnumerator Open()
        {
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                "Assets/Scenes/PoolCastReview.unity",new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            review=Object.FindAnyObjectByType<PoolCastReview>();
        }

        [UnityTest]
        public IEnumerator SixActorsAreGroundedAndEveryClipDeforms()
        {
            review.Hold(5);
            var mesh=new Mesh();
            try
            {
                foreach(var actor in review.flowers.Concat(new[]{review.diver,review.skimmer}))
                {
                    var r=actor.GetComponentsInChildren<SkinnedMeshRenderer>().OrderByDescending(m=>m.sharedMesh.vertexCount).First();
                    var a=actor.animator;
                    foreach(var c in a.runtimeAnimatorController.animationClips)
                    {
                        a.Play("Base Layer."+c.name,0,0);
                        a.Update(0);
                        r.BakeMesh(mesh);
                        var first=mesh.vertices;
                        if(c.name=="Idle")
                        {
                            var heights=first.Select(v=>r.transform.TransformPoint(v).y-actor.transform.position.y).ToArray();
                            Assert.That(heights.Min(),Is.InRange(-.04f,.04f),actor.name);
                            Assert.That(heights.Max(),Is.InRange(.9f,2.4f),actor.name);
                        }
                        a.Play("Base Layer."+c.name,0,.4f);
                        a.Update(0);
                        r.BakeMesh(mesh);
                        Assert.True(mesh.vertices.Where((v,i)=>(v-first[i]).sqrMagnitude>.0001f).Any(),actor.name+" "+c.name);
                    }
                }
            }
            finally {Object.Destroy(mesh);}
            yield return null;
        }

        [UnityTest]
        public IEnumerator BothZombiesStayOnTheirLaddersAndOnlyDiverSubmerges()
        {
            float before=review.Seconds;
            yield return new WaitForSeconds(.16f);
            Assert.Greater(review.Seconds,before);
            var mesh=new Mesh();
            try
            {
                foreach(var actor in new[]{review.diver,review.skimmer})
                {
                    // Include tank, helmet, handle and mesh when checking the silhouette
                    // against the envelope used by the fence sightline tests.
                    foreach(float t in new[]{5f,5.25f,5.5f,5.65f})
                    {
                        review.Hold(t);
                        foreach(var piece in actor.GetComponentsInChildren<SkinnedMeshRenderer>())
                        {
                            piece.BakeMesh(mesh);
                            var vertices=mesh.vertices.Select(p=>piece.transform.TransformPoint(p)-actor.transform.position).ToArray();
                            Assert.Less(vertices.Max(p=>p.y),2.4f,actor.name);
                            Assert.Less(vertices.Max(p=>Mathf.Abs(p.x)),.86f,actor.name);
                        }
                    }
                    var feet=actor.GetComponentsInChildren<Transform>().Where(b=>b.name.StartsWith("Shoe_")).ToArray();
                    Assert.AreEqual(2,feet.Length);
                    for(int step=1;step<10;step++)
                    foreach(bool down in new[]{false,true})
                    {
                        review.Hold((down?PoolPairReview.Down:PoolPairReview.StartClimb)+.4f*(step-.5f));
                        var p=actor.transform.position;
                        Assert.AreEqual(PoolPairReview.Lane(actor==review.diver?3:4),p.x,.001f);
                        Assert.AreEqual(.27f*(down?10-step:step),p.y,.005f);
                        Assert.True(feet.Any(b=>Mathf.Abs(b.position.y-.159f-p.y)<.019f));
                    }
                }
                review.Hold(19.72f);
                var part=review.diver.GetComponentInChildren<SkinnedMeshRenderer>();
                part.BakeMesh(mesh);
                Assert.Less(mesh.vertices.Max(p=>part.transform.TransformPoint(p).y),PoolPairReview.Surface);
                Assert.True(review.bubbles.All(b=>b.gameObject.activeSelf));
                Assert.AreEqual(0,review.skimmer.transform.position.y,.001f);
                review.Hold(21.79f);
                part.BakeMesh(mesh);
                Assert.Greater(mesh.vertices.Max(p=>part.transform.TransformPoint(p).y),1);
                Assert.False(review.bubbles.Any(b=>b.gameObject.activeSelf));
                review.Hold(22.58f);
                Assert.True(review.skimmer.plates.enabled);
                review.Hold(23.05f);
                Assert.False(review.skimmer.plates.enabled);
                review.Hold(0);
                Assert.True(review.skimmer.plates.enabled);
            }
            finally {Object.Destroy(mesh);}
        }
    }
}
#endif
