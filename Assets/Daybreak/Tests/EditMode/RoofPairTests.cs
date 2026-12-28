using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Daybreak.Tests
{
    public sealed class RoofPairTests
    {
        [Test]
        public void FlightMeshIsTheFruitOnTheRig()
        {
            var berry=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/RowanShot.prefab");
            var mesh=berry.GetComponent<MeshFilter>().sharedMesh;
            Assert.That(mesh.bounds.size.y,Is.EqualTo(.292f).Within(.02f));
            Assert.Less(mesh.bounds.center.magnitude,.015f);
            var rowan=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/RowanActor.prefab");
            var skin=rowan.GetComponentInChildren<SkinnedMeshRenderer>();
            Assert.AreSame(skin.sharedMaterial,berry.GetComponent<MeshRenderer>().sharedMaterial);
            for(int i=0;i<3;i++)
            {
                int id=System.Array.FindIndex(skin.bones,b=>b.name=="Berry"+i);
                Assert.GreaterOrEqual(id,0);
                Assert.AreEqual(mesh.vertexCount,skin.sharedMesh.boneWeights.Count(w=>w.boneIndex0==id));
            }
        }

        [TestCase("Rowan",12,"")]
        [TestCase("Roofer",21,"Walk Brace Shatter")]
        public void CompleteRigHasSharedPaintAndCorrectPlayback(string name,int boneCount,string extra)
        {
            var obj=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/"+name+"Actor.prefab");
            var skin=obj.GetComponent<ActorSkin>();
            var part=obj.GetComponentsInChildren<SkinnedMeshRenderer>().Single();
            var mesh=part.sharedMesh;
            Assert.AreEqual(Vector3.zero,obj.transform.localPosition);
            Assert.AreEqual(Vector3.one,obj.transform.localScale);
            Assert.AreSame(AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Orchard.mat"),part.sharedMaterial);
            Assert.IsFalse(skin.animator.applyRootMotion);
            Assert.That(mesh.triangles.Length/3,Is.InRange(2000,6000));
            Assert.AreEqual(mesh.vertexCount,mesh.colors.Length);
            Assert.AreEqual(mesh.vertexCount,mesh.normals.Length);
            Assert.True(mesh.normals.All(n=>Mathf.Abs(n.sqrMagnitude-1)<.01f));
            Assert.AreEqual(boneCount,part.bones.Length);
            Assert.AreEqual(boneCount,mesh.bindposes.Length);
            Assert.True(part.bones.All(b=>b!=null));
            Assert.AreEqual(mesh.vertexCount,mesh.boneWeights.Length);
            Assert.True(mesh.boneWeights.All(w=>Mathf.Abs(w.weight0+w.weight1+w.weight2+w.weight3-1)<.001f));
            var clips=skin.animator.runtimeAnimatorController.animationClips;
            var expected=("Idle Attack Death "+extra).Trim().Split(' ');
            CollectionAssert.AreEquivalent(expected,clips.Select(c=>c.name));
            foreach(var c in clips)
            {
                Assert.AreEqual(c.name is "Idle" or "Walk",c.isLooping,c.name);
                Assert.That(c.frameRate,Is.EqualTo(30).Within(.01f));
            }
        }
    }
}
