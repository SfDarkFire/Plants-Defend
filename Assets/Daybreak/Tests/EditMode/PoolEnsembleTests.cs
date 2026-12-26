using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using static Daybreak.PoolPairReview;

namespace Daybreak.Tests
{
    public sealed class PoolEnsembleTests
    {
        [TestCase("Bladderwort")]
        [TestCase("Pitcher")]
        [TestCase("Thunderpear")]
        [TestCase("Physalis")]
        [TestCase("Diver")]
        [TestCase("Skimmer")]
        public void DaylightActorsHavePaintWeightsAndClips(string name)
        {
            var a=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/"+name+"Actor.prefab").GetComponent<ActorSkin>();
            Assert.AreEqual(Vector3.zero,a.transform.localPosition);
            Assert.AreEqual(Vector3.one,a.transform.localScale);
            Assert.False(a.animator.applyRootMotion);
            var pieces=a.GetComponentsInChildren<SkinnedMeshRenderer>();
            var clips=a.animator.runtimeAnimatorController.animationClips;
            string[] names=name switch
            {
                "Diver"=>new[]{"Idle","Walk","Attack","Death","Climb","Descend","Dive","Swim","Surface"},
                "Skimmer"=>new[]{"Idle","Walk","Attack","Death","Climb","Descend","Catch"},
                _=>new[]{"Idle","Attack","Death"}
            };
            CollectionAssert.AreEquivalent(names,clips.Select(c=>c.name));
            foreach(var c in clips)
                Assert.AreEqual(c.name is "Idle" or "Walk" or "Swim" or "Climb" or "Descend",c.isLooping,c.name);
            Assert.AreEqual(name=="Skimmer",a.plates!=null);
            Assert.AreEqual(name is "Physalis" or "Thunderpear",a.lantern!=null);
            Assert.That(pieces.Sum(r=>r.sharedMesh.triangles.Length/3),Is.InRange(2000,6000));
            foreach(var r in pieces)
            {
                bool bubble=name=="Bladderwort" && r.name=="Highlight";
                Assert.AreEqual(bubble?"DewBubble":"Orchard",r.sharedMaterial.name);
                Assert.False(ShaderUtil.ShaderHasError(r.sharedMaterial.shader));
                var m=r.sharedMesh;
                Assert.AreEqual(m.vertexCount,m.colors.Length);
                Assert.AreEqual(m.vertexCount,m.normals.Length);
                Assert.AreEqual(m.bindposes.Length,r.bones.Length);
                Assert.True(r.bones.All(b=>b));
                Assert.True(m.normals.All(n=>n.sqrMagnitude>.9f));
                Assert.True(m.boneWeights.All(w=>Mathf.Abs(w.weight0+w.weight1+w.weight2+w.weight3-1)<.001f));
            }
        }

        [Test]
        public void PoolPropsLeaveAllBedsAndLadderApproachesFree()
        {
            var yard=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/PoolGarden.prefab").transform;
            var props=yard.Find("Pool furniture").GetComponentsInChildren<MeshFilter>();
            CollectionAssert.AreEquivalent(new[]{"CedarDeck","AppleTree","SwimSteps","HoseReel","PoolLamp","Hydrangea","RoseTrellis","SunLounger"},
                props.Select(p=>p.name).Distinct());
            Assert.AreEqual(12,yard.Find("Crossings").GetComponentsInChildren<MeshFilter>().Count(m=>m.name=="PoolLadder"));
            foreach(var p in props)
            {
                var m=p.sharedMesh;
                Assert.AreEqual(m.vertexCount,m.colors.Length);
                Assert.IsTrue(m.normals.All(n=>n.sqrMagnitude>.9f),p.name);
                var points=m.vertices.Select(p.transform.TransformPoint).Where(v=>v.y<2.45f && v.y>=0).ToArray();
                for(int lane=0;lane<6;lane++)
                {
                    float x=Lane(lane);
                    Assert.IsFalse(points.Any(v=>Mathf.Abs(v.x-x)<.86f && v.z>FenceZ-3.32f),p.name+" near ladder "+lane);
                    for(int row=0;row<8;row++)
                    {
                        float z=Row(row);
                        Assert.IsFalse(points.Any(v=>Mathf.Abs(v.x-x)<.89f && Mathf.Abs(v.z-z)<.91f),p.name+" inside "+lane+" / "+row);
                    }
                }
            }
        }
    }
}
