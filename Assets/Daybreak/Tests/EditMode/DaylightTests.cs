using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Daybreak.Tests
{
    public sealed class DaylightTests
    {
        const string Art="Assets/Art/Daylight/";
        const string Night="Assets/Art/Moonlight/";
        const string Pool="Assets/Art/Poolside/";
        const string Stars="Assets/Art/Starlight/";
        const string Roof="Assets/Art/Sunroof/";
        const string Mist="Assets/Art/Mistlight/";
        const string Room="Assets/Scenes/DaylightReview.unity";

        [Test]
        public void CampaignSharesTheApprovedActorsWithoutLoadingTheStudio()
        {
            Assert.False(EditorBuildSettings.scenes.Any(s=>s.enabled && s.path==Room));
            var campaign=AssetDatabase.LoadAssetAtPath<GardenCampaign>("Assets/Daybreak/Data/Campaign/FrontYard.asset");
            var actors=campaign.catalog.Select(p=>(p.name,p.prefab)).Concat(campaign.enemies.Select(e=>(e.name,e.prefab))).ToArray();
            Assert.AreEqual(32,campaign.catalog.Length);
            Assert.AreEqual(19,campaign.enemies.Length);
            var gallery=AssetDatabase.GetDependencies(Room).Where(p=>p.EndsWith("Actor.prefab")).ToArray();
            CollectionAssert.AreEquivalent(gallery,actors.Select(a=>AssetDatabase.GetAssetPath(a.prefab)));
            foreach(var (id,prefab) in actors)Assert.AreEqual(id+"Actor",prefab.name);
            var build=AssetDatabase.GetDependencies("Assets/Scenes/FrontYardDay.unity");
            CollectionAssert.IsSubsetOf(gallery,build);
            Assert.False(build.Any(p=>p==Room || p.EndsWith("/Studio.mat") || p.EndsWith("/DaylightReview.cs")));
            CollectionAssert.IsEmpty(actors.Select(a=>"Assets/Art/"+a.name+"Actor.prefab").Intersect(build));
            Assert.AreEqual(7,AssetDatabase.GetDependencies(Room).Count(p=>p.StartsWith(Stars) && p.EndsWith(".prefab")));
            Assert.AreEqual(8,AssetDatabase.GetDependencies(Room).Count(p=>p.StartsWith(Roof) && p.EndsWith(".prefab")));
            Assert.AreEqual(8,AssetDatabase.GetDependencies(Room).Count(p=>p.StartsWith(Mist) && p.EndsWith(".prefab")));
            Assert.AreEqual(8,AssetDatabase.GetDependencies(Room).Count(p=>p.StartsWith(Pool) && p.EndsWith(".prefab")));
            Assert.AreEqual(8,AssetDatabase.GetDependencies(Room).Count(p=>p.StartsWith(Night) && p.EndsWith(".prefab")));
            Assert.AreEqual(12,AssetDatabase.GetDependencies(Room).Count(p=>p.StartsWith(Art) && p.EndsWith(".prefab")));
        }

        [Test]
        public void LobbedProjectilesStartAtTheAnimatedJoint()
        {
            var campaign=AssetDatabase.LoadAssetAtPath<GardenCampaign>("Assets/Daybreak/Data/Campaign/FrontYard.asset");
            foreach(var p in campaign.catalog.Where(t=>t.Lobbed))
            {
                var skin=Object.Instantiate(p.prefab).GetComponent<ActorSkin>();
                try
                {
                    Assert.True(AssetDatabase.GetAssetPath(p.projectile).StartsWith("Assets/Art/CampaignProps/"),p.name);
                    var attack=skin.animator.runtimeAnimatorController.animationClips.Single(c=>c.name=="Attack");
                    var joints=skin.GetComponentInChildren<SkinnedMeshRenderer>().bones;
                    bool trio=p.ability==Botany.Rowan;
                    Assert.AreEqual(trio ? 3 : 1,p.releases.Length);
                    for(int i=0;i<p.releases.Length;i++)
                    {
                        var id=trio?"Berry"+i:p.ability==Botany.Hazel?"Nut":"Shot";
                        var joint=joints.Single(b=>b.name==id);
                        float time=trio?.4f+p.secondDelay*i:p.secondDelay;
                        void Pose(float t)=>attack.SampleAnimation(skin.animator.gameObject,p.AttackPhase(t,attack.length)*attack.length);
                        Pose(time);
                        Assert.Less(Vector3.Distance(joint.position,p.releases[i]),.002f,p.name);
                        Assert.Greater(joint.localScale.x,.8f,p.name);
                        // By the end of the follow-through the clip itself takes over hiding the fruit.
                        attack.SampleAnimation(skin.animator.gameObject,p.ReloadPhase*attack.length);
                        Assert.Less(joint.localScale.x,.06f,p.name);
                    }
                }
                finally { Object.DestroyImmediate(skin.gameObject); }
            }
        }

        [TestCase("Halo",false),TestCase("Pod",false),TestCase("Bastion",false),TestCase("Chime",false)]
        [TestCase("Ember",false),TestCase("Thorn",false),TestCase("Duet",false)]
        [TestCase("Gardener",true),TestCase("Rivets",true),TestCase("Courier",true)]
        [TestCase("Apiarist",true),TestCase("Potter",true)]
        [TestCase("Mooncap",false,true),TestCase("Spore",false,true),TestCase("Inkcap",false,true)]
        [TestCase("Shieldcap",false,true),TestCase("Floatbud",false,true)]
        [TestCase("Lamplighter",true,true),TestCase("Sleepwalker",true,true),TestCase("Bellringer",true,true)]
        [TestCase("Arrowleaf",false,false,true),TestCase("Bladderwort",false,false,true)]
        [TestCase("Pitcher",false,false,true),TestCase("Thunderpear",false,false,true),TestCase("Physalis",false,false,true)]
        [TestCase("Oarsman",true,false,true),TestCase("Diver",true,false,true),TestCase("Skimmer",true,false,true)]
        [TestCase("Sundew",false,true,true),TestCase("Cattail",false,true,true)]
        [TestCase("Windflower",false,true,true),TestCase("Hazel",false,true,true),TestCase("Rootpot",false,true,true)]
        [TestCase("MistBrewer",true,true,true),TestCase("Bobber",true,true,true),TestCase("Organist",true,true,true)]
        [TestCase("Rowan",false,false,false,true),TestCase("ResinPine",false,false,false,true)]
        [TestCase("Houseleek",false,false,false,true),TestCase("Thistle",false,false,false,true)]
        [TestCase("Firepoppy",false,false,false,true),TestCase("Roofer",true,false,false,true)]
        [TestCase("Sweep",true,false,false,true),TestCase("Stovemaker",true,false,false,true)]
        [TestCase("Sparkcone",false,true,false,true),TestCase("Pomegranate",false,true,false,true)]
        [TestCase("Starleaf",false,true,false,true),TestCase("Parasol",false,true,false,true)]
        [TestCase("Lungwort",false,true,false,true),TestCase("Riveter",true,true,false,true)]
        [TestCase("Signalman",true,true,false,true)]
        public void SeparateRigWithCompleteClips(string id,bool walks,bool night=false,bool pool=false,bool roof=false)
        {
            var folder=roof?(night?Stars:Roof):pool?(night?Mist:Pool):(night?Night:Art);
            var obj=AssetDatabase.LoadAssetAtPath<GameObject>(folder+id+"Actor.prefab");
            var skin=obj.GetComponent<ActorSkin>();
            var original=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/"+id+"Actor.prefab");
            Assert.IsNotNull(original);
            Assert.AreNotSame(original.GetComponent<ActorSkin>().animator.runtimeAnimatorController,
                skin.animator.runtimeAnimatorController);
            Assert.AreEqual(id=="Rivets" || id=="Potter" || id=="Sleepwalker" || id=="Skimmer",skin.plates!=null);
            Assert.AreEqual(Vector3.zero,obj.transform.localPosition);
            var expected=walks ? new[]{"Idle","Walk","Attack","Death"} : new[]{"Idle","Attack","Death"};
            if(folder==Art && walks)expected=expected.Concat(new[]{"Climb","Descend"}).ToArray();
            if(id=="Sparkcone")expected=expected.Append("Burst").ToArray();
            if(id=="Starleaf")expected=expected.Append("Charge").ToArray();
            if(id=="Parasol")expected=expected.Append("Open").ToArray();
            if(id=="Riveter")expected=expected.Concat(new[]{"Rivet1","Rivet2","Rivet3"}).ToArray();
            if(id=="Signalman")expected=expected.Append("Whistle").ToArray();
            if(id=="Houseleek")expected=expected.Append("Recover").ToArray();
            if(id=="Roofer")expected=expected.Concat(new[]{"Brace","Shatter"}).ToArray();
            if(id=="Sweep")expected=expected.Append("Slide").ToArray();
            if(id=="Sleepwalker")expected=expected.Append("Dash").ToArray();
            if(pool && night && walks)expected=expected.Concat(new[]{"Climb","Descend"}).Concat(
                id=="Bobber"?new[]{"Swim","Prepare","Dash"}:new[]{id=="MistBrewer"?"Vent":"Heal"}).ToArray();
            else if(pool && walks)expected=expected.Concat(new[]{"Climb","Descend"}).Concat(
                id=="Diver"?new[]{"Dive","Swim","Surface"}:new[]{id=="Oarsman"?"Row":"Catch"}).ToArray();
            if(walks)Assert.AreEqual(1.8f,skin.deathDuration,.001f);
            if(id=="Physalis" || id=="Thunderpear")Assert.AreEqual("Highlight",skin.lantern.name);
            if(id=="Mooncap")Assert.AreEqual("Dew",skin.lantern.name);
            if(id=="Lamplighter")Assert.True(obj.GetComponentsInChildren<SkinnedMeshRenderer>().Any(r=>r.name=="Glass"));
            var clips=skin.animator.runtimeAnimatorController.animationClips;
            CollectionAssert.AreEquivalent(expected,clips.Select(c=>c.name));
            var model=folder+"Models/"+id+".fbx";
            foreach(var clip in clips)
            {
                bool shared=folder==Art && clip.name is "Climb" or "Descend";
                Assert.AreEqual(shared ? Art+clip.name+".anim" : model,AssetDatabase.GetAssetPath(clip));
                Assert.Greater(clip.length,.5f);
                Assert.AreEqual(clip.name is "Idle" or "Walk" or "Dash" or "Row" or "Swim" or "Climb" or "Descend" or "Heal" or "Slide",clip.isLooping);
            }
            int triangles=0;
            foreach(var part in obj.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                var mesh=part.sharedMesh;
                Assert.AreEqual(model,AssetDatabase.GetAssetPath(mesh));
                Assert.AreEqual(id=="Bladderwort" && part.name=="Highlight"?"Assets/Art/DewBubble.mat":
                    night?"Assets/Art/MoonGarden.mat":"Assets/Art/Orchard.mat",AssetDatabase.GetAssetPath(part.sharedMaterial));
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
