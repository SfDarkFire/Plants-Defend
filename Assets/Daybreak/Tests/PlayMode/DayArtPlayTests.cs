using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Daybreak.Tests
{
    public class DayArtPlayTests
    {
        YardGame game;
        YardLevel level;

        [UnitySetUp]
        public IEnumerator Open()
        {
            yield return SceneManager.LoadSceneAsync("FrontYardDay");
            yield return null;
            game = Object.FindAnyObjectByType<YardGame>();
            game.OpenProfile(new GardenProgress(game.campaign));
            level = game.level;
            game.Begin();
        }

        Walker Add(int lane,float z)
        {
            var type=game.campaign.enemies[1];
            var e=new Walker {lane=lane, z=z, type=type, hp=type.health, armor=type.armor};
            game.Round.enemies.Add(e);
            return e;
        }

        [UnityTest]
        public IEnumerator ApproachAndReuseInEveryLane()
        {
            var row=new Walker[5];
            for(int i=0;i<row.Length;i++) row[i]=Add(i,level.spawn);
            yield return null;
            Assert.IsEmpty(game.GetComponentsInChildren<ActorSkin>());
            foreach(var e in row) e.z=level.visibleFrom+1.15f;
            yield return null;
            var actors=game.GetComponentsInChildren<ActorSkin>();
            Assert.AreEqual(5,actors.Length);
            foreach(var actor in actors)
            {
                Assert.IsTrue(actor.plates.enabled);
                Assert.IsTrue(actor.plates.HasPropertyBlock());
            }
            var smith=System.Array.Find(game.campaign.enemies,e=>e.trait==Trait.Riveter);
            row[0].plated=true;
            row[0].plating=smith;
            row[0].addedArmor=smith.tileHealth;
            foreach(var e in row) { e.armor=0; e.z=20; }
            yield return null;
            foreach(var actor in actors)
            {
                Assert.IsFalse(actor.plates.enabled);
                Assert.IsFalse(actor.plates.HasPropertyBlock());
                Assert.AreEqual(ActorSkin.Walk,actor.animator.GetCurrentAnimatorStateInfo(0).fullPathHash);
            }
            var plate=System.Array.Find(game.GetComponentsInChildren<Transform>(),t=>t.name==smith.plate.name+"(Clone)");
            Assert.True(plate);
            Assert.AreEqual("Back",plate.parent.name);
            float start=plate.position.z;
            game.Round.enemies.Clear();
            yield return new WaitForSeconds(1.38f);
            foreach(var actor in actors)
            {
                Assert.True(actor.isActiveAndEnabled);
                Assert.AreEqual(ActorSkin.Death,actor.animator.GetCurrentAnimatorStateInfo(0).fullPathHash);
            }
            Assert.Less(plate.position.z,start-.1f);
            yield return new WaitForSeconds(actors[0].deathDuration-1.38f+.1f);
            Assert.IsEmpty(game.GetComponentsInChildren<ActorSkin>());
            for(int i=0;i<row.Length;i++) Add(i,12);
            // The test resumes after Update. Wait for the Animator's first evaluation as well.
            yield return null;
            yield return null;
            Assert.IsFalse(plate.gameObject.activeSelf);
            foreach(var actor in actors)
            {
                Assert.IsTrue(actor.gameObject.activeSelf);
                Assert.IsTrue(actor.plates.enabled);
                Assert.AreEqual(ActorSkin.Walk,actor.animator.GetCurrentAnimatorStateInfo(0).fullPathHash);
            }
        }

        [UnityTest]
        public IEnumerator LongBiteClipRestartsOnTheNextHit()
        {
            float speed=Time.timeScale;
            try
            {
                Time.timeScale=0;
                var battle=game.Round;
                Assert.True(battle.Sow(level.plants[0],1,1));
                var target=battle.grid[1,1];
                var walker=Add(1,target.z+1);
                void Advance(int ticks)
                {
                    for(int i=0;i<ticks;i++)battle.Step(1f/60,Vector3.one*100);
                }
                Advance(47);
                yield return null;
                var skin=game.transform.Find(walker.type.prefab.name+"(Clone)").GetComponent<ActorSkin>();
                Assert.Greater(skin.AttackDuration,walker.type.biteDelay);
                Assert.AreEqual(ActorSkin.Attack,skin.animator.GetCurrentAnimatorStateInfo(0).fullPathHash);
                Assert.Greater(skin.animator.GetCurrentAnimatorStateInfo(0).normalizedTime,.75f);
                int hp=target.hp;
                Advance(17);
                yield return null;
                Assert.AreEqual(hp-walker.type.bite,target.hp);
                Assert.AreEqual(ActorSkin.Attack,skin.animator.GetCurrentAnimatorStateInfo(0).fullPathHash);
                Assert.Less(skin.animator.GetCurrentAnimatorStateInfo(0).normalizedTime,.2f);
            }
            finally { Time.timeScale=speed; }
        }

        [UnityTest]
        public IEnumerator LanternProducesAndResetClearsTheYard()
        {
            Assert.IsTrue(game.Round.Sow(level.plants[0],1,1));
            var plant=game.Round.grid[1,1];
            plant.timer=.47f;
            yield return null;
            var actor=game.GetComponentInChildren<ActorSkin>();
            Assert.True(actor.lantern);
            Assert.Greater(actor.transform.forward.z,.99f,"The lantern should face the cemetery");
            var paint=new MaterialPropertyBlock();
            actor.lantern.GetPropertyBlock(paint);
            Assert.Greater(paint.GetFloat("_Harvest"),.6f);
            plant.timer=.003f;
            yield return new WaitForSeconds(.1f);
            Assert.True(game.Round.drops.Exists(d=>!d.falling && d.lane==1));
            Assert.AreEqual(ActorSkin.Attack,actor.animator.GetCurrentAnimatorStateInfo(0).fullPathHash);
            Assert.True(game.transform.Find("Sun(Clone)").gameObject.activeSelf);
            Add(3,level.mowerAt);
            yield return new WaitForSeconds(.14f);
            Assert.IsTrue(game.Round.spent[3]);
            Assert.AreEqual(1,game.Round.Kills);
            game.Begin();
            Assert.IsFalse(actor.gameObject.activeSelf);
            Assert.IsFalse(game.Round.spent[3]);
            Assert.IsEmpty(game.Round.drops);
        }

        [UnityTest]
        public IEnumerator LastWalkerIsReleasedOnResultsScreen()
        {
            var one=Object.Instantiate(level);
            var wave=ScriptableObject.CreateInstance<Wave>();
            try
            {
                var type=game.campaign.enemies[0];
                wave.arrivals=new[]{new Arrival {lane=2,type=type}};
                one.schedule=wave;
                one.spawn=12;
                game.level=one;
                game.Begin();
                yield return new WaitForSeconds(.1f);
                var actor=game.GetComponentInChildren<ActorSkin>();
                Assert.IsTrue(actor);
                var target=game.Round.enemies[0];
                game.Round.shots.Add(new Pellet{lane=target.lane,z=target.z-.2f,damage=type.health});
                yield return new WaitForSeconds(.15f);
                Assert.AreEqual(Result.Victory,game.Round.Outcome);
                Assert.AreEqual(ScreenState.End,game.State);
                Assert.AreEqual(ActorSkin.Death,actor.animator.GetCurrentAnimatorStateInfo(0).fullPathHash);
                yield return new WaitForSeconds(actor.deathDuration);
                Assert.IsFalse(actor.gameObject.activeSelf);
            }
            finally
            {
                game.level=level;
                Object.Destroy(wave);
                Object.Destroy(one);
            }
        }

#if UNITY_EDITOR
        [UnityTest]
        public IEnumerator AllDayActorsAnimateInPlace()
        {
            foreach(var id in new[]{"Halo","Bastion","Chime","Ember","Thorn","Duet","Rivets","Courier","Apiarist","Potter"})
            {
                var prefab=UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/"+id+"Actor.prefab");
                var actor=Object.Instantiate(prefab).GetComponent<ActorSkin>();
                actor.animator.speed=0;
                var scratch=new Mesh();
                var renderer=System.Array.Find(actor.GetComponentsInChildren<SkinnedMeshRenderer>(),r=>r!=actor.plates);
                foreach(var clip in actor.animator.runtimeAnimatorController.animationClips)
                {
                    actor.animator.Play("Base Layer."+clip.name,0,0);
                    actor.animator.Update(0);
                    yield return null;
                    renderer.BakeMesh(scratch);
                    var start=scratch.vertices;
                    if(clip.name=="Idle")
                    {
                        float floor=100,top=-100;
                        foreach(var p in start)
                        {
                            float y=renderer.transform.TransformPoint(p).y;
                            floor=Mathf.Min(floor,y);
                            top=Mathf.Max(top,y);
                        }
                        Assert.That(floor,Is.InRange(-.03f,.03f),id);
                        Assert.That(top,Is.InRange(.85f,2.7f),id);
                    }
                    actor.animator.Play("Base Layer."+clip.name,0,clip.name=="Death"?.79f:.36f);
                    actor.animator.Update(0);
                    yield return null;
                    renderer.BakeMesh(scratch);
                    var after=scratch.vertices;
                    float max=0;
                    for(int i=0;i<after.Length;i++) max=Mathf.Max(max,(after[i]-start[i]).magnitude);
                    Assert.Greater(max,.00005f,id+" "+clip.name);
                    Assert.AreEqual(Vector3.zero,actor.transform.position);
                }
                Object.Destroy(scratch);
                Object.Destroy(actor.gameObject);
                yield return null;
            }
        }
#endif
    }
}
