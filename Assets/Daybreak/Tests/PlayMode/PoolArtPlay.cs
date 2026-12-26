#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Daybreak.Tests
{
    public sealed class PoolArtPlay
    {
        PoolPairReview review;

        [UnitySetUp]
        public IEnumerator Open()
        {
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                "Assets/Scenes/PoolPairReview.unity",new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            review=Object.FindAnyObjectByType<PoolPairReview>();
        }

        [UnityTest]
        public IEnumerator CrossingTracksTheRungsAndDoesNotChangeLanes()
        {
            float before=review.Seconds;
            yield return new WaitForSeconds(.14f);
            Assert.Greater(review.Seconds,before);
            var boat=review.boat;
            var bones=boat.GetComponentInChildren<SkinnedMeshRenderer>().bones;
            var boots=bones.Where(b=>b.name.StartsWith("Shoe_")).ToArray();
            Assert.AreEqual(2,boots.Length);
            foreach(bool down in new[]{false,true})
            for(int step=1;step<10;step++)
            {
                float start=down?PoolPairReview.Down:PoolPairReview.StartClimb;
                review.Hold(start+.4f*(step-.5f));
                var p=boat.transform.position;
                Assert.AreEqual(PoolPairReview.Lane(3),p.x,.001f);
                Assert.AreEqual(.27f*(down?10-step:step),p.y,.005f);
                Assert.AreEqual(PoolPairReview.FenceZ+(down?-.6f:3)-step*.24f,p.z,.005f);
                Assert.IsTrue(boots.Any(b=>Mathf.Abs(b.position.y-.159f-p.y)<.019f),$"Step {step} descending {down}");
            }
            review.Hold(12);
            Assert.AreEqual(PoolPairReview.Height,boat.transform.position.y,.01f);
            review.Hold(17);
            Assert.AreEqual(0,boat.transform.position.y,.01f);
            review.Hold(19);
            Assert.Less(boat.transform.position.y,-.6f);
            Assert.IsTrue(boat.animator.GetCurrentAnimatorStateInfo(0).IsName("Base Layer.Row"));
            review.Hold(21.16f);
            Assert.IsTrue(review.dart.gameObject.activeSelf);
            Assert.Greater(review.dart.position.z,review.archer.transform.position.z);
            Assert.Less(review.dart.position.z,boat.transform.position.z);
            review.Hold(0);
            Assert.IsFalse(review.dart.gameObject.activeSelf);
            Assert.IsFalse(review.drops.Any(d=>d.gameObject.activeSelf));
        }

        [UnityTest]
        public IEnumerator PivotsAreGroundedAndEveryClipDeformsTheMesh()
        {
            review.Hold(0);
            var mesh=new Mesh();
            try
            {
                foreach(var actor in new[]{review.boat,review.archer})
                {
                    var r=actor.GetComponentInChildren<SkinnedMeshRenderer>();
                    var a=actor.animator;
                    foreach(var c in a.runtimeAnimatorController.animationClips)
                    {
                        a.Play("Base Layer."+c.name,0,0);
                        a.Update(0);
                        r.BakeMesh(mesh);
                        var first=mesh.vertices;
                        if(c.name=="Idle")
                        {
                            var h=first.Select(v=>r.transform.TransformPoint(v).y).ToArray();
                            Assert.That(h.Min(),Is.InRange(-.04f,.04f),actor.name);
                            Assert.That(h.Max(),actor==review.boat?Is.InRange(2.1f,2.4f):Is.InRange(1.6f,1.8f));
                        }
                        a.Play("Base Layer."+c.name,0,.32f);
                        a.Update(0);
                        r.BakeMesh(mesh);
                        Assert.True(mesh.vertices.Where((v,i)=>(v-first[i]).sqrMagnitude>.0001f).Any(),actor.name+" "+c.name);
                    }
                }
            }
            finally { Object.Destroy(mesh); }
            yield return null;
        }
    }
}
#endif
