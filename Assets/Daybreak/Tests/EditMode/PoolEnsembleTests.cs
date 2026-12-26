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
        public void BothSideFencesReturnToTheHouseWithoutOpenJoints()
        {
            var yard=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/PoolGarden.prefab").transform;
            var parts=yard.GetComponentsInChildren<MeshRenderer>();
            var panels=parts.Where(m=>m.name=="Picket").Select(m=>m.transform).ToArray();
            Vector3 End(Transform t,int sign) => t.TransformPoint(Vector3.right*(sign*1.4f));
            var ends=panels.SelectMany(t=>new[]{End(t,1),End(t,-1)}).ToArray();
            var posts=panels.Select(t=>End(t,1)).Concat(parts.Where(m=>m.name=="EndPost")
                .Select(m=>m.transform.position)).ToArray();
            bool Same(Vector3 a,Vector3 b) => (a-b).sqrMagnitude<.0001f;
            // The high fence at the ladders supplies the far two corner joints.
            foreach(var p in ends.Where(e=>e.z<FenceZ-.01f))
                Assert.AreEqual(1,posts.Count(v=>Same(p,v)),"Missing or doubled post at "+p);
            var house=parts.Single(m=>m.name=="Hearth").transform;
            var tips=ends.Where(p=>p.z<FenceZ-.01f && Mathf.Abs(p.x)<11.2f &&
                ends.Count(q=>Same(p,q))==1).ToArray();
            Assert.AreEqual(2,tips.Length);
            foreach(int k in new[]{-1,1})
            {
                var joint=house.InverseTransformPoint(tips.Single(p=>p.x*k>0));
                // Hearth is 13.43 m wide. Each terminal post covers at least 8 cm per side.
                Assert.AreEqual(13.43f/2,Mathf.Abs(joint.x),.08f);
                Assert.Less(joint.z,0);
            }
        }

        [Test]
        public void PerimeterPlantingsAndDividersClearTheNeighbourHouses()
        {
            var yard=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/PoolGarden.prefab").transform;
            var houses=yard.GetComponentsInChildren<MeshRenderer>().Where(m=>m.name is "Villa" or "Cottage")
                .Select(m=>m.bounds).ToArray();
            var border=yard.Find("Garden perimeter").GetComponentsInChildren<MeshFilter>();
            foreach(int k in new[]{-1,1})
                Assert.True(border.Any(m=>m.name=="Grove" && m.transform.position.x*k>30));
            foreach(var part in border)
                Assert.False(part.sharedMesh.vertices.Select(part.transform.TransformPoint)
                    .Any(p=>houses.Any(h=>h.Contains(p))),part.name+" at "+part.transform.position);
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
