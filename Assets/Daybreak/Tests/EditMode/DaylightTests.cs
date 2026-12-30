using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Daybreak.Tests
{
    public sealed class DaylightTests
    {
        const string Art="Assets/Art/Daylight/";
        const string Room="Assets/Scenes/DaylightReview.unity";

        [Test]
        public void GalleryIsIndependentOfCampaign()
        {
            Assert.False(EditorBuildSettings.scenes.Any(s=>s.enabled && s.path==Room));
            Assert.False(AssetDatabase.GetDependencies("Assets/Scenes/FrontYardDay.unity")
                .Any(p=>p.StartsWith(Art) || p==Room));
            Assert.AreEqual(12,AssetDatabase.GetDependencies(Room).Count(p=>p.StartsWith(Art) && p.EndsWith(".prefab")));
        }

        [TestCase("Halo",false),TestCase("Pod",false),TestCase("Bastion",false),TestCase("Chime",false)]
        [TestCase("Ember",false),TestCase("Thorn",false),TestCase("Duet",false)]
        [TestCase("Gardener",true),TestCase("Rivets",true),TestCase("Courier",true)]
        [TestCase("Apiarist",true),TestCase("Potter",true)]
        public void SeparateRigWithCompleteClips(string id,bool walks)
        {
            var obj=AssetDatabase.LoadAssetAtPath<GameObject>(Art+id+"Actor.prefab");
            var skin=obj.GetComponent<ActorSkin>();
            var original=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/"+id+"Actor.prefab");
            Assert.IsNotNull(original);
            Assert.AreNotSame(original.GetComponent<ActorSkin>().animator.runtimeAnimatorController,
                skin.animator.runtimeAnimatorController);
            Assert.AreEqual(id=="Rivets" || id=="Potter",skin.plates!=null);
            Assert.AreEqual(Vector3.zero,obj.transform.localPosition);
            var expected=walks ? new[]{"Idle","Walk","Attack","Death"} : new[]{"Idle","Attack","Death"};
            var clips=skin.animator.runtimeAnimatorController.animationClips;
            CollectionAssert.AreEquivalent(expected,clips.Select(c=>c.name));
            var model=Art+"Models/"+id+".fbx";
            foreach(var clip in clips)
            {
                Assert.AreEqual(model,AssetDatabase.GetAssetPath(clip));
                Assert.Greater(clip.length,.5f);
                Assert.AreEqual(clip.name=="Idle" || clip.name=="Walk",clip.isLooping);
            }
            int triangles=0;
            foreach(var part in obj.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                var mesh=part.sharedMesh;
                Assert.AreEqual(model,AssetDatabase.GetAssetPath(mesh));
                Assert.AreEqual("Assets/Art/Orchard.mat",AssetDatabase.GetAssetPath(part.sharedMaterial));
                Assert.AreEqual(1,mesh.subMeshCount);
                triangles+=(int)mesh.GetIndexCount(0)/3;
                Assert.AreEqual(mesh.vertexCount,mesh.colors32.Length);
                Assert.AreEqual(mesh.vertexCount,mesh.normals.Length);
                Assert.True(mesh.normals.All(n=>Mathf.Abs(1-n.sqrMagnitude)<.02f));
                Assert.AreEqual(mesh.vertexCount,mesh.boneWeights.Length);
                Assert.True(mesh.boneWeights.All(w=>Mathf.Abs(w.weight0+w.weight1+w.weight2+w.weight3-1)<.001f));
                Assert.True(part.bones.All(b=>b!=null));
            }
            Assert.That(triangles,Is.InRange(12000,13000));
        }
    }
}
