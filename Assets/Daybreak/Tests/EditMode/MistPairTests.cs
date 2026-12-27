using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Daybreak.Tests
{
    public sealed class MistPairTests
    {
        [TestCase("Sundew",8,"")]
        [TestCase("MistBrewer",21,"Walk Climb Descend Vent")]
        [TestCase("Cattail",5,"")]
        [TestCase("Windflower",4,"")]
        [TestCase("Hazel",6,"")]
        [TestCase("Rootpot",7,"")]
        [TestCase("Bobber",20,"Walk Climb Descend Swim Prepare Dash")]
        [TestCase("Organist",20,"Walk Climb Descend Heal")]
        public void CompleteRigHasSharedPaintAndCorrectPlayback(string name,int boneCount,string extra)
        {
            var obj=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/"+name+"Actor.prefab");
            var skin=obj.GetComponent<ActorSkin>();
            var part=obj.GetComponentsInChildren<SkinnedMeshRenderer>().Single();
            var mesh=part.sharedMesh;
            Assert.AreEqual(Vector3.zero,obj.transform.localPosition);
            Assert.AreEqual(Vector3.one,obj.transform.localScale);
            Assert.AreSame(AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/MoonGarden.mat"),part.sharedMaterial);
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
                Assert.AreEqual(c.name is "Idle" or "Walk" or "Climb" or "Descend" or "Dash" or "Swim" or "Heal",c.isLooping,c.name);
                Assert.That(c.frameRate,Is.EqualTo(30).Within(.01f));
            }
        }
    }
}
