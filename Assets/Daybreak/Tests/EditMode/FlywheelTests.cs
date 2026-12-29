using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Daybreak.Tests
{
    public sealed class FlywheelTests
    {
        const string Model="Assets/Art/Models/Flywheel.fbx";
        const string Prefab="Assets/Art/FlywheelActor.prefab";

        [Test]
        public void RigidPartsHaveNormalsPaintAndOneInfluencePerVertex()
        {
            var asset=AssetDatabase.LoadAssetAtPath<GameObject>(Prefab);
            var anim=asset.GetComponentInChildren<Animator>();
            Assert.True(anim.avatar && anim.avatar.isValid && !anim.avatar.isHuman);
            Assert.False(anim.applyRootMotion);
            var r=asset.GetComponentsInChildren<SkinnedMeshRenderer>().Single();
            Assert.AreEqual("Daybreak/Flywheel",r.sharedMaterials.Single().shader.name);
            Assert.False(ShaderUtil.ShaderHasError(r.sharedMaterial.shader));
            var m=r.sharedMesh;
            Assert.AreEqual(1,m.subMeshCount);
            Assert.AreEqual(m.vertexCount,m.colors32.Length);
            Assert.AreEqual(m.vertexCount,m.uv.Length);
            Assert.AreEqual(m.vertexCount,m.uv2.Length);
            Assert.AreEqual(r.bones.Length,m.bindposes.Length);
            Assert.AreEqual(m.vertexCount,m.normals.Length);
            Assert.True(m.normals.All(n=>Mathf.Abs(n.sqrMagnitude-1)<.01f));
            Assert.True(m.boneWeights.All(w=>w.weight0>.999f && w.boneIndex0<r.bones.Length));
            // The FBX mesh is Z-up. Its imported armature provides the conversion to Unity Y-up.
            Assert.That(m.bounds.min.z,Is.EqualTo(0).Within(.02f));
            Assert.That(m.bounds.max.z,Is.InRange(20f,23f));
            var nodes=anim.GetComponentsInChildren<Transform>().Select(t=>t.name).ToArray();
            CollectionAssert.IsSubsetOf(new[]{"Root","Body","Rotor","Head","Jaw","Rupture",
                "Faceplate","FenderL","FenderR","Cargo","HookL","HookR","CoreLight","Beacon","LatchL","LatchR","Visor","LeadL","LeadR","Governor"},nodes);
        }

        [Test]
        public void ActionTakesMatchTheControllerAndOnlyIdleRepeats()
        {
            var animator=AssetDatabase.LoadAssetAtPath<GameObject>(Prefab).GetComponentInChildren<Animator>();
            var clips=animator.runtimeAnimatorController.animationClips;
            var importer=(ModelImporter)AssetImporter.GetAtPath(Model);
            Assert.AreEqual(ModelImporterAnimationType.Generic,importer.animationType);
            CollectionAssert.AreEquivalent(new[]{"Idle","Wake","Recoil","DeployL","DeployR","Hurl",
                "BreakL","BreakR","Breach","Shutdown"},clips.Select(c=>c.name));
            foreach(var c in clips)
            {
                Assert.That(c.frameRate,Is.EqualTo(30).Within(.01f),c.name);
                Assert.That(c.isLooping,Is.EqualTo(c.name=="Idle"),c.name);
                Assert.False(c.empty);
            }
            Assert.False(ShaderUtil.ShaderHasError(Shader.Find("Daybreak/ForgeLight")));
            Assert.False(ShaderUtil.ShaderHasError(Shader.Find("Daybreak/FlywheelSky")));
        }
    }
}
