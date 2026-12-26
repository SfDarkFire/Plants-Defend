using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using static Daybreak.PoolPairReview;

namespace Daybreak.Tests
{
    public sealed class PoolArtTests
    {
        [TestCase("Arrowleaf",7)]
        [TestCase("Oarsman",17)]
        public void PaintedActorsUseBoundBonesAndCorrectLoops(string name,int boneCount)
        {
            var obj=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/"+name+"Actor.prefab");
            var skin=obj.GetComponent<ActorSkin>();
            var part=obj.GetComponentInChildren<SkinnedMeshRenderer>();
            var m=part.sharedMesh;
            Assert.AreEqual(Vector3.one,obj.transform.localScale);
            Assert.AreEqual(Vector3.zero,obj.transform.localPosition);
            Assert.AreSame(AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Orchard.mat"),part.sharedMaterial);
            Assert.IsFalse(skin.animator.applyRootMotion);
            Assert.True(part.bones.All(b=>b));
            Assert.AreEqual(boneCount,part.bones.Length);
            Assert.AreEqual(m.bindposes.Length,part.bones.Length);
            Assert.That(m.triangles.Length/3,Is.InRange(2000,6000));
            Assert.AreEqual(m.vertexCount,m.colors.Length);
            Assert.AreEqual(m.vertexCount,m.normals.Length);
            Assert.IsTrue(m.normals.All(n=>n.sqrMagnitude>.9f));
            var clips=skin.animator.runtimeAnimatorController.animationClips;
            CollectionAssert.AreEquivalent(name=="Arrowleaf"? new[]{"Idle","Attack","Death"}:
                new[]{"Idle","Attack","Death","Walk","Climb","Descend","Row"},clips.Select(c=>c.name));
            foreach(var c in clips)
                Assert.AreEqual(c.name!="Attack" && c.name!="Death",c.isLooping,c.name);
        }

        [Test]
        public void FourGrassLanesTwoWaterLanesAndSixHiddenApproaches()
        {
            const string path="Assets/Scenes/PoolPairReview.unity";
            var scene=SceneManager.GetSceneByPath(path);
            bool alreadyOpen=scene.isLoaded;
            if(!alreadyOpen) scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
            var barrier=new GameObject("Fence sightline probes");
            barrier.hideFlags=HideFlags.HideAndDontSave;
            try
            {
                var roots=scene.GetRootGameObjects();
                var review=roots.Single(g=>g.GetComponent<PoolPairReview>()).GetComponent<PoolPairReview>();
                Assert.False(ShaderUtil.ShaderHasError(review.water.sharedMaterial.shader));
                var meshes=roots.SelectMany(g=>g.GetComponentsInChildren<MeshFilter>()).ToArray();
                var grass=meshes.Where(m=>m.name is "Stripe" or "Lawn").ToArray();
                var stairs=meshes.Where(m=>m.name=="PoolLadder").ToArray();
                var tops=meshes.Where(m=>m.name=="PoolLanding").ToArray();
                Assert.AreEqual(32,grass.Length);
                Assert.AreEqual(12,stairs.Length);
                Assert.AreEqual(6,tops.Length);
                var panels=meshes.Where(m=>m.name=="PoolBoards").Select(m=>{
                    var g=new GameObject("Boards");
                    g.transform.SetParent(barrier.transform,false);
                    g.transform.SetPositionAndRotation(m.transform.position,m.transform.rotation);
                    var panel=g.AddComponent<MeshCollider>();
                    panel.sharedMesh=m.sharedMesh;
                    return panel;
                }).ToArray();
                Physics.SyncTransforms();
                for(int lane=0;lane<6;lane++)
                {
                    float x=Lane(lane);
                    for(int row=0;row<8;row++)
                    {
                        Vector3 p=new(x,Surface,Row(row));
                        bool pool=lane==2 || lane==3;
                        Assert.AreEqual(pool,review.water.bounds.Contains(p));
                        Assert.AreEqual(pool?0:1,grass.Count(g=>Vector3.Distance(g.transform.position,p)<.04f));
                    }
                    var top=tops.Single(m=>Mathf.Abs(m.transform.position.x-x)<.01f);
                    Assert.AreEqual(FenceZ,top.transform.position.z,.001f);
                    foreach(float sign in new[]{-1f,1f})
                    {
                        var ladder=stairs.Single(m=>Vector3.Distance(m.transform.position,new Vector3(x,0,FenceZ+sign*3))<.01f);
                        Vector3 end=ladder.transform.TransformPoint(0,Height,-2.4f);
                        Assert.AreEqual(FenceZ+sign*.6f,end.z,.001f);
                        Assert.That(ladder.sharedMesh.bounds.max.y,Is.InRange(Height-.04f,Height+.07f));
                        Assert.That(ladder.sharedMesh.bounds.min.z,Is.InRange(-2.51f,-2.38f));
                    }
                    // Feet, torso and hat, including both edges of the silhouette.
                    foreach(float side in new[]{-8.4f,0,8.4f})
                    foreach(float z in new[]{0,11.175f,21.1f})
                    foreach(float dx in new[]{-.86f,0,.86f})
                    foreach(float height in new[]{.02f,1.24f,2.4f})
                    {
                        var origin=new Vector3(side,1.82f,z);
                        var delta=new Vector3(x+dx,height,FenceZ+3)-origin;
                        var ray=new Ray(origin,delta.normalized);
                        Assert.True(panels.Any(m=>m.Raycast(ray,out _,delta.magnitude)),$"Lane {lane}, {ray}");
                    }
                }
            }
            finally
            {
                Object.DestroyImmediate(barrier);
                if(!alreadyOpen) EditorSceneManager.CloseScene(scene,true);
            }
        }
    }
}
