#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Daybreak.Tests
{
    public sealed class NightArtPlay
    {
        [UnitySetUp]
        public IEnumerator Open()
        {
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                "Assets/Scenes/NightPairReview.unity",new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
        }

        [UnityTest]
        public IEnumerator NightActorsAnimateOnTheGround()
        {
            var review=Object.FindAnyObjectByType<NightPairReview>();
            float start=review.Seconds;
            yield return new WaitForSeconds(.14f);
            Assert.Greater(review.Seconds,start);
            review.Hold(0);
            var mesh=new Mesh();
            try
            {
                foreach(var actor in new[]{review.keeper,review.shooter})
                {
                    var r=actor.GetComponentsInChildren<SkinnedMeshRenderer>().Single(p=>p!=review.glass);
                    var a=actor.animator;
                    foreach(var c in a.runtimeAnimatorController.animationClips)
                    {
                        a.Play("Base Layer."+c.name,0,0);
                        a.Update(0);
                        r.BakeMesh(mesh);
                        var before=mesh.vertices;
                        if(c.name=="Idle")
                        {
                            var h=before.Select(v=>r.transform.TransformPoint(v).y).ToArray();
                            Assert.That(h.Min(),Is.InRange(-.03f,.03f),actor.name);
                            Assert.That(h.Max(),actor==review.keeper ? Is.InRange(2.1f,2.5f) :
                                Is.InRange(1.15f,1.6f),actor.name);
                            if(actor==review.keeper)
                            {
                                var weights=r.sharedMesh.boneWeights;
                                var bones=r.bones;
                                for(int i=0;i<h.Length;i++)
                                    if(h[i]>1.7f)
                                        Assert.AreEqual("Head",bones[weights[i].boneIndex0].name,"Loose head ornament "+i);
                            }
                        }
                        a.Play("Base Layer."+c.name,0,c.name=="Death"?.75f:.31f);
                        a.Update(0);
                        r.BakeMesh(mesh);
                        var after=mesh.vertices;
                        Assert.Greater(before.Select((v,i)=>(v-after[i]).sqrMagnitude).Max(),.00003f,actor.name+" "+c.name);
                        Assert.AreEqual(Vector3.zero,a.transform.localPosition);
                    }
                }
            }
            finally { Object.Destroy(mesh); }
        }

        [UnityTest]
        public IEnumerator ThreeSporesExtinguishLampOnFirstImpact()
        {
            var review=Object.FindAnyObjectByType<NightPairReview>();
            review.Hold(9.49f);
            yield return null;
            Assert.AreEqual(3,review.pearls.Count(p=>p.gameObject.activeSelf));
            Assert.Greater(review.flame.intensity,0);
            review.Hold(9.72f);
            yield return null;
            Assert.AreEqual(2,review.pearls.Count(p=>p.gameObject.activeSelf));
            Assert.AreEqual(0,review.flame.intensity);
            var block=new MaterialPropertyBlock();
            review.glass.GetPropertyBlock(block);
            Assert.AreEqual(0,block.GetFloat("_Glow"));
            review.Hold(0);
            yield return null;
            Assert.Greater(review.flame.intensity,0);
            Assert.False(review.pearls.Any(p=>p.gameObject.activeSelf));
        }
    }
}
#endif
