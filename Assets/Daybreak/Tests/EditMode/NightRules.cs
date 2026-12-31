using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Daybreak.Tests
{
    public sealed class NightRules
    {
        [TestCase("Spore", 3)]
        [TestCase("Lamplighter", 4)]
        [TestCase("Mooncap", 3)]
        [TestCase("Inkcap", 3)]
        [TestCase("Shieldcap", 3)]
        [TestCase("Floatbud", 3)]
        [TestCase("Sleepwalker", 5)]
        [TestCase("Bellringer", 4)]
        public void NightRigHasPaintBonesAndCompleteClips(string id,int count)
        {
            var actor=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/"+id+"Actor.prefab").GetComponent<ActorSkin>();
            var material=AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/MoonGarden.mat");
            Assert.False(ShaderUtil.ShaderHasError(material.shader));
            Assert.AreEqual(Vector3.zero,actor.transform.localPosition);
            Assert.AreEqual(Vector3.one,actor.transform.localScale);
            Assert.False(actor.animator.applyRootMotion);
            var pieces=actor.GetComponentsInChildren<SkinnedMeshRenderer>();
            Assert.AreEqual(id=="Lamplighter",pieces.Any(p=>p.name=="Glass"));
            Assert.AreEqual(id=="Sleepwalker",actor.plates!=null);
            Assert.AreEqual(id=="Mooncap",actor.lantern!=null);
            if(id=="Mooncap")
            {
                var plant=AssetDatabase.LoadAssetAtPath<PlantType>("Assets/Daybreak/Data/Night/Mooncap.asset");
                Assert.AreSame(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Moonlight/MooncapActor.prefab"),plant.prefab);
                Assert.AreEqual("Dew",plant.prefab.GetComponent<ActorSkin>().lantern.name);
                Assert.AreEqual("Dew",actor.lantern.name);
                Assert.True(material.HasProperty("_Harvest"));
            }
            int tris=0;
            foreach(var p in pieces)
            {
                var m=p.sharedMesh;
                Assert.AreSame(material,p.sharedMaterial);
                Assert.IsTrue(p.bones.Length>0 && p.bones.All(b=>b));
                Assert.AreEqual(m.vertexCount,m.colors.Length);
                Assert.AreEqual(m.vertexCount,m.normals.Length);
                Assert.IsTrue(m.normals.All(n=>Mathf.Abs(n.sqrMagnitude-1)<.01f));
                tris+=m.triangles.Length/3;
            }
            Assert.That(tris,Is.InRange(2000,6000));
            var clips=actor.animator.runtimeAnimatorController.animationClips;
            Assert.AreEqual(count,clips.Length);
            CollectionAssert.AreEquivalent(count==3 ? new[]{"Idle","Attack","Death"} :
                count==5 ? new[]{"Idle","Walk","Attack","Death","Dash"} :
                new[]{"Idle","Walk","Attack","Death"},clips.Select(c=>c.name));
            Assert.True(clips.All(c=>c.isLooping==(c.name=="Idle"||c.name=="Walk"||c.name=="Dash")));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void MooncapDropsKeepTheirOriginalValueAcrossGrowth(bool night)
        {
            var cap=AssetDatabase.LoadAssetAtPath<PlantType>("Assets/Daybreak/Data/Night/Mooncap.asset");
            var level=Object.Instantiate(AssetDatabase.LoadAssetAtPath<YardLevel>("Assets/Daybreak/Data/Campaign/Day01.asset"));
            var wave=Object.Instantiate(level.schedule);
            try
            {
                // Isolate plant production without granting the player extra energy.
                wave.budget=null;
                wave.arrivals=new[]{new Arrival { delay=120,lane=2,count=1,type=wave.arrivals[0].type }};
                level.schedule=wave;
                if(night) level.skyPeriod=0;
                var b=new Battle(level);
                var halo=level.plants[0];
                Assert.True(b.Sow(halo,1,1));
                Assert.True(b.Sow(cap,2,1));
                Assert.AreEqual(50,cap.matureAfter);
                Assert.AreEqual(10,cap.YieldAt(49.99f,20));
                Assert.AreEqual(30,cap.YieldAt(50,20));
                Assert.Less(cap.SizeAt(0),cap.SizeAt(50));
                Assert.AreEqual(1,cap.SizeAt(50));
                void Advance(float to)
                {
                    while(b.TimeInWave<to) b.Step(1f/60,Vector3.one*100);
                }
                Spark From(int lane)=>b.drops.Single(s=>!s.falling && s.lane==lane);
                Advance(12.3f);
                Assert.AreEqual(!night,b.drops.Any(d=>d.falling));
                Assert.AreEqual(20,From(1).value);
                Assert.AreEqual(10,From(2).value);
                Advance(50.2f);
                Assert.AreEqual(20,From(1).value);
                Assert.AreEqual(10,From(2).value);
                b.Step(1f/60,level.Position(2,1));
                Assert.AreEqual(30,b.Energy);
                Advance(66.3f);
                Assert.AreEqual(20,From(1).value);
                Assert.AreEqual(30,From(2).value);
                b.Step(1f/60,level.Position(2,1));
                Assert.AreEqual(60,b.Energy);
                Assert.True(b.Dig(2,1));
                Assert.True(b.Sow(cap,2,1));
                Advance(78.6f);
                Assert.AreEqual(10,From(2).value);
            }
            finally
            {
                Object.DestroyImmediate(wave);
                Object.DestroyImmediate(level);
            }
        }
    }
}
