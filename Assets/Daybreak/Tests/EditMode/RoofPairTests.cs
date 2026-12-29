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

        [TestCase("Pomegranate")]
        [TestCase("ResinPine")]
        [TestCase("Thistle")]
        [TestCase("Firepoppy")]
        public void RoofProjectileUsesOnlyTheReleaseJoint(string name)
        {
            var shot=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/"+name+"Shot.prefab");
            var mesh=shot.GetComponent<MeshFilter>().sharedMesh;
            var actor=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/"+name+"Actor.prefab");
            var skin=actor.GetComponentInChildren<SkinnedMeshRenderer>();
            int id=System.Array.FindIndex(skin.bones,b=>b.name=="Shot");
            Assert.GreaterOrEqual(id,0);
            Assert.AreEqual(mesh.vertexCount,skin.sharedMesh.boneWeights.Count(w=>w.boneIndex0==id));
            Assert.AreSame(skin.sharedMaterial,shot.GetComponent<MeshRenderer>().sharedMaterial);
            Assert.That(mesh.bounds.size.y,Is.InRange(.3f,name=="Pomegranate" ? .8f : .6f));
            Assert.Less(mesh.bounds.center.magnitude,.12f);
            Assert.AreEqual(mesh.vertexCount,mesh.colors32.Length);
        }

        [Test]
        public void RiveterBootsCarryOnlyFootwear()
        {
            var actor=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/RiveterActor.prefab");
            var r=actor.GetComponentInChildren<SkinnedMeshRenderer>();
            var weights=r.sharedMesh.boneWeights;
            var points=r.sharedMesh.vertices;
            foreach(string foot in new[]{"Shoe_L","Shoe_R"})
            {
                int id=System.Array.FindIndex(r.bones,b=>b.name==foot);
                Assert.GreaterOrEqual(id,0);
                var top=Enumerable.Range(0,points.Length).Where(i=>weights[i].boneIndex0==id)
                    .Max(i=>r.transform.TransformPoint(points[i]).y);
                Assert.That(top,Is.InRange(.24f,.3f),foot);
            }
        }

        [TestCase("Starleaf","Shot","StarleafShot",.62f)]
        [TestCase("Lungwort","Nectar","LungwortDrop",.238f)]
        public void MoonRoofCastPropFollowsItsOwnJoint(string actor,string bone,string prop,float height)
        {
            var obj=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/"+actor+"Actor.prefab");
            var part=obj.GetComponentInChildren<SkinnedMeshRenderer>();
            var shot=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/"+prop+".prefab");
            var mesh=shot.GetComponent<MeshFilter>().sharedMesh;
            int id=System.Array.FindIndex(part.bones,b=>b.name==bone);
            Assert.GreaterOrEqual(id,0);
            Assert.AreEqual(mesh.vertexCount,part.sharedMesh.boneWeights.Count(w=>w.boneIndex0==id));
            Assert.AreSame(part.sharedMaterial,shot.GetComponent<MeshRenderer>().sharedMaterial);
            Assert.That(mesh.bounds.center.magnitude,Is.LessThan(.05f));
            Assert.That(mesh.bounds.size.y,Is.EqualTo(height).Within(.02f));
            Assert.AreEqual(mesh.vertexCount,mesh.colors32.Length);
        }

        [TestCase("Sparkcone",12,"Burst")]
        [TestCase("Starleaf",6,"Charge")]
        [TestCase("Parasol",8,"Open")]
        [TestCase("Lungwort",12,"")]
        [TestCase("Signalman",21,"Walk Whistle")]
        [TestCase("ResinPine",6,"")]
        [TestCase("Thistle",7,"")]
        [TestCase("Firepoppy",6,"")]
        [TestCase("Houseleek",10,"Recover")]
        [TestCase("Sweep",20,"Walk Slide")]
        [TestCase("Stovemaker",20,"Walk")]
        [TestCase("Pomegranate",8,"")]
        [TestCase("Riveter",22,"Walk Rivet1 Rivet2 Rivet3")]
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
            string paint=name is "Pomegranate" or "Riveter" or "Sparkcone" or "Starleaf" or "Parasol"
                or "Lungwort" or "Signalman"?"MoonGarden":"Orchard";
            Assert.True(skin.animator.avatar.isValid);
            Assert.False(skin.animator.isHuman);
            Assert.AreSame(AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/"+paint+".mat"),part.sharedMaterial);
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
                Assert.AreEqual(c.name is "Idle" or "Walk" or "Slide",c.isLooping,c.name);
                Assert.That(c.frameRate,Is.EqualTo(30).Within(.01f));
            }
        }
    }
}
