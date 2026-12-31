using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Daybreak.Tests
{
    public sealed class CampaignPlay
    {
        YardGame game;

        [UnitySetUp]
        public IEnumerator Open()
        {
            yield return UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("FrontYardDay");
            yield return null;
            game=Object.FindAnyObjectByType<YardGame>();
            game.Mode=Difficulty.Normal;
            game.OpenProfile(new GardenProgress(game.campaign));
            game.Menu();
        }

        [UnityTearDown]
        public IEnumerator Exit()
        {
            Time.timeScale=1;
            if(game) game.Menu();
            yield return null;
        }

        [UnityTest]
        public IEnumerator MapLoadoutHudAndPause()
        {
            var h=game.hud;
            var day=h.day;
            Assert.IsFalse(day.levels[1].interactable);
            game.PickLevel(1);
            Assert.AreEqual(ScreenState.Title,game.State);
            day.helpButton.onClick.Invoke();
            Assert.True(day.controls.activeInHierarchy);
            day.closeHelp.onClick.Invoke();
            day.levels[0].onClick.Invoke();
            Assert.AreEqual(2,game.hand.Count);
            h.options[1].onClick.Invoke();
            Assert.False(h.deploy.interactable);
            h.options[1].onClick.Invoke();
            h.options[0].onClick.Invoke();
            h.options[0].onClick.Invoke();
            Assert.AreEqual(game.level.plants[1],game.hand[0]);
            h.deploy.onClick.Invoke();
            game.SelectSlot(1);
            yield return new WaitForSeconds(.47f);
            Assert.AreEqual(game.hand[1].title,day.caption.text);
            game.SelectSlot(0);
            yield return new WaitForSeconds(.11f);
            Assert.Greater(game.NameTime,1.15f);
            Assert.AreEqual(game.hand[0].title,day.caption.text);
            Assert.AreSame(game.hand[0].portrait,day.faces[0].sprite);
            game.Pause();
            var time=game.Round.TimeInWave;
            var shown=game.NameTime;
            yield return new WaitForSeconds(.15f);
            Assert.AreEqual(time,game.Round.TimeInWave);
            Assert.AreEqual(shown,game.NameTime);
            h.resume.onClick.Invoke();
            yield return new WaitForSeconds(1.61f);
            Assert.False(day.label.activeSelf);
            Canvas.ForceUpdateCanvases();
            Assert.IsTrue(h.cards.Take(2).All(g=>g.activeInHierarchy));
            Assert.AreEqual(2,day.flags.Count(f=>f.gameObject.activeSelf));
            Assert.Greater(day.track.rectTransform.rect.width,0);
            Assert.AreEqual(1,Object.FindObjectsByType<UnityEngine.EventSystems.EventSystem>().Length);
        }

        [UnityTest]
        public IEnumerator RetryChangesOpeningLaneAndMatchesReservedEnemy()
        {
            Time.timeScale=0;
            for(int i=0;i<3;i++) game.Progress.Complete(i);
            game.PickLevel(3);
            int previous=-1;
            for(int attempt=0;attempt<2;attempt++)
            {
                game.Begin();
                var b=game.Round;
                Assert.AreEqual(24,b.NextAt);
                var lane=b.NextLane;
                Assert.AreNotEqual(previous,lane);
                var chosen=b.Spawner.Pending;
                for(int tick=0;tick<23*60;tick++) b.Step(1f/60,Vector3.zero);
                yield return null;
                Assert.IsEmpty(b.enemies);
                StringAssert.Contains($"Линия {lane+1}",game.hud.day.imminent.text);
                for(int tick=0;tick<60*2;tick++) b.Step(1f/60,Vector3.zero);
                var walker=b.enemies.Single();
                Assert.AreSame(chosen,walker.type);
                Assert.AreEqual(lane,walker.lane);
                previous=lane;
            }
        }

        [UnityTest]
        public IEnumerator NoPlantsLosesWithoutUnlocking()
        {
            game.PickLevel(0);
            game.Begin();
            Time.timeScale=0;
            var b=game.Round;
            for(int i=0;i<18000 && b.Outcome==Result.Playing;i++) b.Step(1f/60,Vector3.zero);
            yield return null;
            Assert.AreEqual(Result.Defeat,b.Outcome);
            Assert.True(b.spent[b.LostLane]);
            Assert.AreEqual(ScreenState.End,game.State);
            Assert.False(game.Progress.Available(1));
            Assert.False(game.hud.day.next.gameObject.activeSelf);
            game.hud.retry.onClick.Invoke();
            Assert.IsFalse(game.Round.spent.Any(v=>v));
            Assert.AreEqual(0,game.Round.Sent);
        }

        // This driver only walks toward real pickups and buys plants from the unlocked hand.
        // Each rendered frame covers up to two seconds of fixed simulation ticks.
        [UnityTest]
        public IEnumerator TenDayRun()
        {
            Time.timeScale=0;
            game.hud.day.levels[0].onClick.Invoke();
            for(int id=0;id<10;id++)
            {
                Assert.AreEqual(ScreenState.Loadout,game.State);
                Assert.AreEqual(id,game.LevelIndex);
                Assert.AreEqual(2+id/2,game.hand.Count);
                UnityEngine.Random.InitState(100*id+1);
                game.hud.deploy.onClick.Invoke();
                var b=game.Round;
                var l=game.level;
                Vector3 player=new Vector3(0,1.82f,-.55f);
                var order=Enumerable.Range(0,l.lanes).OrderBy(lane=>lane==b.NextLane ? 0 : 1).ToArray();
                var plan=new Queue<(int plant,int lane,int row)>();
                plan.Enqueue((0,2,0));
                plan.Enqueue((1,order[0],1));
                plan.Enqueue((0,3,0));
                // In the two densest encounters, protect the outer lanes before adding more income.
                if(id<8) plan.Enqueue((0,1,0));
                foreach(var lane in order.Skip(1)) plan.Enqueue((1,lane,1));
                foreach(var lane in order)
                    plan.Enqueue((id>=8?5:game.hand.Count>3?3:1,lane,2));
                foreach(var lane in order)
                    plan.Enqueue((game.hand.Count>4?4:1,lane,3));
                foreach(var lane in order)
                    plan.Enqueue((game.hand.Count>5?5:game.hand.Count>2?2:1,lane,4));
                float progress=0;
                for(int tick=0;tick<60*285 && b.Outcome==Result.Playing;tick++)
                {
                    if(tick%30==0 && plan.Count>0)
                    {
                        // Cover newly announced lanes before spending more on the economy.
                        var threatened=b.enemies.Select(e=>e.lane)
                            .Prepend(b.NextAt-b.TimeInWave<=4 ? b.NextLane : -1)
                            .Where(lane=>lane>=0 && b.grid[lane,1]==null).DefaultIfEmpty(-1).First();
                        if(threatened>=0 && b.Sow(game.hand[1],threatened,1))
                            plan=new Queue<(int plant,int lane,int row)>(plan.Where(p=>p.row!=1 || p.lane!=threatened));
                        if(plan.Count>0)
                        {
                            var buy=plan.Peek();
                            if(b.Sow(game.hand[buy.plant],buy.lane,buy.row)) plan.Dequeue();
                        }
                    }
                    Vector3 target=l.Position(2,0);
                    float best=float.PositiveInfinity;
                    foreach(var drop in b.drops)
                    {
                        Vector3 point=new Vector3(l.X(drop.lane),player.y,drop.z);
                        float dist=(point-player).sqrMagnitude;
                        if(dist>=best)continue;
                        best=dist;
                        target=point;
                    }
                    target.y=player.y;
                    player=Vector3.MoveTowards(player,target,6.2f/60);
                    b.Step(1f/60,player);
                    if(tick%120==0)
                    {
                        game.eye.transform.position=player;
                        Assert.GreaterOrEqual(b.Progress,progress);
                        progress=b.Progress;
                        yield return null;
                    }
                }
                yield return null;
                string state=$"Day {id+1}, {b.Kills}/{b.Total}, t={b.TimeInWave}, lane={b.LostLane+1}, plants={b.plants.Count}";
                Assert.AreEqual(Result.Victory,b.Outcome,state);
                Assert.AreEqual(b.Total,b.Kills,state);
                Assert.AreEqual(1,b.Progress);
                Assert.True(game.Progress.Cleared(id));
                Assert.AreSame(l.reward,game.Earned);
                Assert.AreEqual(ScreenState.End,game.State);
                if(id<9)game.hud.day.next.onClick.Invoke();
            }
            Assert.True(game.hud.day.next.gameObject.activeSelf);
            game.hud.day.next.onClick.Invoke();
            Assert.AreEqual(10,game.LevelIndex);
            Assert.True(game.level.night);
            Assert.AreEqual(7,game.hand.Count);
            Assert.IsTrue(game.hud.options[6].interactable);
            game.hud.deploy.onClick.Invoke();
            Assert.True(game.Round.Sow(game.hand.Single(p=>p.ability==Botany.Twins),2,1));
            yield return null;
            Assert.IsTrue(game.transform.Find("DuetActor(Clone)").gameObject.activeSelf);
        }
    }
}
