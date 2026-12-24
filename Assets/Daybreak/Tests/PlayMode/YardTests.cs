using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Daybreak.Tests
{
    public class YardTests
    {
        YardGame game;
        YardLevel level;
        Battle round;

        [UnitySetUp]
        public IEnumerator OpenYard()
        {
            yield return SceneManager.LoadSceneAsync("Daybreak");
            yield return null;
            game = Object.FindAnyObjectByType<YardGame>();
            Assert.AreEqual(ScreenState.Title, game.State);
            game.hud.start.onClick.Invoke();
            Assert.AreEqual(ScreenState.Loadout, game.State);
            game.hud.deploy.onClick.Invoke();
            level = game.level;
            round = game.Round;
        }

        Walker Add(int lane, float z, bool armor=false)
        {
            var type=level.waves[1].arrivals[armor?2:0].type;
            var e=new Walker { lane=lane, z=z, type=type, hp=type.health, armor=type.armor };
            round.enemies.Add(e);
            return e;
        }

        [UnityTest]
        public IEnumerator LiveClockAndRestart()
        {
            float t=round.TimeInWave;
            yield return new WaitForSeconds(.1f);
            Assert.Greater(round.TimeInWave,t);
            round.Sow(level.plants[1],0,1);
            round.spent[0]=true;
            round.drops.Add(new Spark());
            round.shots.Add(new Pellet());
            yield return null;
            game.Begin();
            Assert.AreNotSame(round,game.Round);
            Assert.IsEmpty(game.Round.plants);
            Assert.IsEmpty(game.Round.drops);
            Assert.IsEmpty(game.Round.shots);
            Assert.False(game.Round.spent[0]);
            Assert.AreEqual(100,game.Round.Energy);
        }

        [UnityTest]
        public IEnumerator OnlySameLanePlantCanBlock()
        {
            round.Sow(level.plants[0],0,1);
            round.Sow(level.plants[0],1,2);
            var e=Add(0,level.Z(2)+1);
            var player=level.Position(0,2);
            game.eye.transform.position=player+Vector3.up*1.82f;
            for (int i=0; i<160; i++) round.Step(1f/60,player);
            Assert.Less(e.z,player.z);
            Assert.IsTrue(e.biting);
            Assert.Less(round.grid[0,1].hp,level.plants[0].health);
            Assert.AreEqual(level.plants[0].health,round.grid[1,2].hp);
            for (int i=0; i<230; i++) round.Step(1f/60,player);
            Assert.Null(round.grid[0,1]);
            Assert.Less(e.z,level.Z(1));
            yield return null;
        }

        [UnityTest]
        public IEnumerator MowerOnceAndOnlyInItsLane()
        {
            Add(1,level.mowerAt);
            Add(1,20,true);
            var neighbor=Add(2,22);
            round.Step(.02f,Vector3.zero);
            Assert.IsTrue(round.spent[1]);
            Assert.AreEqual(2,round.Kills);
            Assert.AreSame(neighbor,round.enemies[0]);
            Assert.AreEqual(Result.Playing,round.Outcome);
            Add(1,level.home);
            round.Step(.02f,Vector3.zero);
            yield return null;
            Assert.AreEqual(Result.Defeat,round.Outcome);
            Assert.AreEqual(1,round.LostLane);
            Assert.AreEqual(ScreenState.End,game.State);
            game.hud.retry.onClick.Invoke();
            Assert.IsFalse(game.Round.spent[1]);
        }

        [UnityTest]
        public IEnumerator HiddenSpawnAndPooledArmorReset()
        {
            var e=Add(2,level.spawn,true);
            yield return null;
            Assert.IsNull(game.transform.Find("Rivets(Clone)"));
            e.z=21;
            e.armor=0;
            yield return null;
            var first=game.transform.Find("Rivets(Clone)");
            Assert.False(first.Find("Plates").gameObject.activeSelf);
            round.enemies.Remove(e);
            yield return null;
            Assert.False(first.gameObject.activeSelf);
            var fresh=Add(3,18,true);
            yield return null;
            Assert.True(first.gameObject.activeSelf);
            Assert.True(first.Find("Plates").gameObject.activeSelf);
            Assert.AreEqual(fresh.type.health,fresh.hp);
            Assert.AreEqual(fresh.type.armor,fresh.armor);
        }

        [UnityTest]
        public IEnumerator PairAnimatesInCombatAndCanBeReused()
        {
            Assert.True(round.Sow(level.plants[1], 2, 1));
            var walker = Add(2, 14);
            yield return new WaitForSeconds(.12f);
            var shooter = game.transform.Find("PodActor(Clone)").GetComponent<ActorSkin>();
            var zombie = game.transform.Find("GardenerActor(Clone)").GetComponent<ActorSkin>();
            Assert.AreEqual(ActorSkin.Attack, shooter.animator.GetCurrentAnimatorStateInfo(0).fullPathHash);
            Assert.AreEqual(ActorSkin.Walk, zombie.animator.GetCurrentAnimatorStateInfo(0).fullPathHash);
            Assert.That(zombie.transform.forward.z, Is.LessThan(-.99f));
            Assert.That(shooter.transform.forward.z, Is.GreaterThan(.99f));
            walker.z = level.Z(1) + walker.type.reach - .01f;
            yield return new WaitForSeconds(.08f);
            Assert.IsTrue(walker.biting);
            Assert.AreEqual(ActorSkin.Attack, zombie.animator.GetCurrentAnimatorStateInfo(0).fullPathHash);
            round.enemies.Remove(walker);
            yield return new WaitForSeconds(.1f);
            Assert.AreEqual(ActorSkin.Death, zombie.animator.GetCurrentAnimatorStateInfo(0).fullPathHash);
            yield return new WaitForSeconds(zombie.deathDuration);
            Assert.IsFalse(zombie.gameObject.activeSelf);
            Add(3, 18);
            yield return new WaitForSeconds(.1f);
            Assert.IsTrue(zombie.gameObject.activeSelf);
            Assert.AreEqual(ActorSkin.Walk, zombie.animator.GetCurrentAnimatorStateInfo(0).fullPathHash);
            game.Begin();
            Assert.IsFalse(zombie.gameObject.activeSelf);
            Assert.IsFalse(shooter.gameObject.activeSelf);
        }

        [UnityTest]
        public IEnumerator EmptyLoadoutCannotStartAndOrderIsPreserved()
        {
            game.Menu();
            game.Choose();
            game.hud.options[0].onClick.Invoke();
            game.hud.options[1].onClick.Invoke();
            Assert.IsFalse(game.hud.deploy.interactable);
            game.Begin();
            Assert.AreEqual(ScreenState.Loadout,game.State);
            game.hud.options[1].onClick.Invoke();
            game.hud.options[0].onClick.Invoke();
            game.hud.deploy.onClick.Invoke();
            yield return null;
            Assert.AreSame(level.plants[1],game.hand[0]);
            Assert.AreEqual(level.plants[1].title,game.hud.cardLabels[0].text);
        }
    }
}
