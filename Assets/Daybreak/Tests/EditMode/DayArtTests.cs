using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Daybreak.Tests
{
    public class DayArtTests
    {
        const string Art = "Assets/Art/";

        [Test]
        public void DaytimeCastHasVertexPaintRigsAndRoleClips()
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(Art+"Orchard.mat");
            Assert.IsFalse(ShaderUtil.ShaderHasError(material.shader));
            foreach (var id in new[]{"Halo","Bastion","Chime","Ember","Thorn","Duet","Rivets","Courier","Apiarist","Potter"})
            {
                var actor = AssetDatabase.LoadAssetAtPath<GameObject>(Art+id+"Actor.prefab").GetComponent<ActorSkin>();
                Assert.AreEqual(Vector3.one, actor.transform.localScale, id);
                Assert.IsFalse(actor.animator.applyRootMotion, id);
                var parts=actor.GetComponentsInChildren<SkinnedMeshRenderer>();
                int tris=0;
                foreach(var part in parts)
                {
                    Assert.AreSame(material, part.sharedMaterial, id);
                    Assert.IsTrue(part.bones.All(b=>b!=null), id);
                    var mesh=part.sharedMesh;
                    Assert.AreEqual(mesh.vertexCount, mesh.colors.Length, id);
                    Assert.IsTrue(mesh.normals.All(n=>n.sqrMagnitude>.9f), id);
                    tris+=mesh.triangles.Length/3;
                }
                Assert.That(tris, Is.InRange(2000,6000), id);
                Assert.AreEqual(id=="Rivets" || id=="Potter", actor.plates!=null, id);
                Assert.AreEqual(id=="Halo", actor.lantern!=null, id);
                var clips=actor.animator.runtimeAnimatorController.animationClips;
                var walks=id=="Rivets" || id=="Potter" || id=="Courier" || id=="Apiarist";
                CollectionAssert.AreEquivalent(walks? new[]{"Idle","Walk","Attack","Death"}:
                    new[]{"Idle","Attack","Death"},clips.Select(c=>c.name),id);
                Assert.IsTrue(clips.All(c=>c.length>.5f && c.isLooping==(c.name=="Idle"||c.name=="Walk")), id);
            }
        }

        [Test]
        public void FortyBedsAndClearCemeteryEntrance()
        {
            var yard=AssetDatabase.LoadAssetAtPath<GameObject>(Art+"GardenBlock.prefab");
            var meshes=yard.GetComponentsInChildren<MeshRenderer>();
            Assert.IsTrue(meshes.All(m=>m.sharedMaterial && m.GetComponent<MeshFilter>().sharedMesh));
            var beds=meshes.Where(m=>m.name=="Lawn"||m.name=="Stripe").ToArray();
            Assert.AreEqual(40,beds.Length);
            var level=AssetDatabase.LoadAssetAtPath<YardLevel>("Assets/Daybreak/Data/Day/FrontYardDay.asset");
            for(int i=0;i<5;i++)
                for(int j=0;j<8;j++)
                    Assert.AreEqual(1,beds.Count(b=>b.transform.position==level.Position(i,j)));
            var rail=meshes.Where(m=>m.name=="Gatepost"||m.name=="Ironwork"||m.name=="Column").ToArray();
            Assert.AreEqual(2,rail.Count(m=>m.name=="Gatepost"));
            var stones=meshes.Where(m=>m.name=="Memorial"||m.name=="OldStone"||m.name=="Cross").ToArray();
            Assert.AreEqual(24,stones.Length);
            foreach(var stone in stones)
                Assert.Greater(stone.bounds.min.z,rail.Max(m=>m.bounds.max.z)+1.5f);
            Assert.AreEqual(9,meshes.Count(m=>m.name=="Violet haze"));
        }
    }
}
