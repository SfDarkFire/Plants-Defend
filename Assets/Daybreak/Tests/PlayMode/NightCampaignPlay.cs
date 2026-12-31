using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Daybreak.Tests
{
    public sealed class NightCampaignPlay
    {
        YardGame game;
        DayHud map;
        [UnitySetUp]
        public IEnumerator Open()
        {
            yield return SceneManager.LoadSceneAsync("FrontYardDay");
            yield return null;
            game=Object.FindAnyObjectByType<YardGame>();
            game.Mode=Difficulty.Normal;
            map=game.hud.day;
            var progress=new GardenProgress(game.campaign);
            for(int i=0;i<10;i++) progress.Complete(i);
            game.OpenProfile(progress);
            game.Menu();
            Time.timeScale=0;
        }

        [UnityTearDown]
        public IEnumerator Close()
        {
            Time.timeScale=1;
            if(game) game.Menu();
            yield return null;
        }

        [UnityTest]
        public IEnumerator NightEntryAndCrossChapterSelection()
        {
            Assert.True(game.lighting.Night);
            Assert.AreSame(game.lighting.moonSky,RenderSettings.skybox);
            Assert.True(map.levels[10].isActiveAndEnabled && map.levels[10].interactable);
            Assert.False(map.levels[11].interactable);
            map.levels[10].onClick.Invoke();
            Assert.AreEqual(7,game.hand.Count);
            Assert.False(game.hud.options[7].interactable);
            Assert.AreEqual(32,game.hud.options.Length);
            for(int i=10;i<20;i++) game.Progress.Complete(i);
            game.Menu();
            foreach(int chapter in new[]{0,1})
            {
                (chapter==0?map.dayTab:map.nightTab).onClick.Invoke();
                Assert.AreEqual(chapter!=0,game.lighting.Night);
                Assert.AreEqual(chapter!=0,RenderSettings.skybox==game.lighting.moonSky);
                map.levels[chapter*10].onClick.Invoke();
                foreach(int index in Enumerable.Range(0,12))
                {
                    map.clear.onClick.Invoke();
                    Assert.True(game.hud.options[index].interactable);
                    game.hud.options[index].onClick.Invoke();
                    Assert.AreSame(game.Roster[index],game.hand[0]);
                    if(index!=1) game.hud.options[1].onClick.Invoke();
                    Assert.True(game.ValidHand());
                }
                map.clear.onClick.Invoke();
                foreach(int i in new[]{7,8,9,10,11,1,0,6}) game.hud.options[i].onClick.Invoke();
                game.Toggle(game.Roster[3]);
                Assert.AreEqual(8,game.hand.Count);
                Assert.False(game.hud.options[3].interactable);
                game.Begin();
                Assert.True(game.Round.Sow(game.hand[0],0,0));
                Assert.True(game.Round.Sow(game.hand[1],1,0));
                Assert.False(game.Round.Sow(game.hand[4],2,0));
                for(int i=0;i<740;i++) game.Round.Step(1f/60,Vector3.one*99);
                yield return null;
                Assert.AreEqual(chapter==0,game.Round.drops.Any(s=>s.falling));
                Assert.True(game.Round.drops.Any(s=>!s.falling && s.value==10));
                Assert.IsTrue(game.hud.cards.All(c=>c.activeSelf));
                Assert.True(game.GetComponentsInChildren<ActorSkin>().All(s=>s.transform.forward.z>.99f));
                game.Menu();
            }
        }

        [UnityTest]
        public IEnumerator FogLampAndReset()
        {
            game.PickLevel(10);
            game.Begin();
            var round=game.Round;
            var lamp=game.campaign.enemies.Single(e=>e.trait==Trait.Lamp);
            for(int i=0;i<5;i++)
                round.enemies.Add(new Walker{lane=i,z=game.level.spawn,type=lamp,hp=lamp.health});
            yield return null;
            Assert.IsEmpty(game.GetComponentsInChildren<ActorSkin>());
            foreach(var e in round.enemies) e.z=18;
            yield return null;
            yield return null;
            var lights=game.GetComponentsInChildren<Light>();
            Assert.AreEqual(5,lights.Length);
            Assert.True(lights.All(v=>v.enabled));
            round.enemies[2].extinguished=true;
            yield return null;
            Assert.AreEqual(4,lights.Count(v=>v.enabled));
            game.Begin();
            Assert.IsEmpty(game.GetComponentsInChildren<Light>());
            game.Round.enemies.Add(new Walker{lane=3,z=16,type=lamp,hp=lamp.health});
            yield return null;
            Assert.True(game.GetComponentsInChildren<Light>().Single().enabled);
            Assert.AreEqual(0,game.Round.Sent);
        }

        [UnityTest]
        public IEnumerator InkAndBellSignalsTrackRealHitsAndClearOnRetry()
        {
            for(int i=10;i<19;i++) game.Progress.Complete(i);
            game.PickLevel(19);
            game.Begin();
            var b=game.Round;
            var bell=game.campaign.enemies.Single(e=>e.trait==Trait.Bell);
            b.enemies.Add(new Walker{type=bell,hp=bell.health,lane=2,z=9});
            Assert.True(b.Sow(game.Roster[9],2,1));
            for(int i=0;i<20;i++) b.Step(1f/60,Vector3.one*99);
            yield return null;
            var marker=game.GetComponentsInChildren<LineRenderer>().Single(r=>r.enabled);
            Assert.AreEqual(4,marker.positionCount);
            for(int i=0;i<17;i++) b.Step(1f/60,Vector3.one*99);
            yield return null;
            Assert.AreEqual(28,marker.positionCount);
            Assert.AreEqual(2,game.GetComponentsInChildren<LineRenderer>().Count(r=>r.enabled));
            for(int i=0;i<33;i++) b.Step(1f/60,Vector3.one*99);
            yield return null;
            Assert.AreEqual(4,marker.positionCount);
            game.Begin();
            Assert.IsEmpty(game.GetComponentsInChildren<LineRenderer>());
        }

        [UnityTest]
        public IEnumerator TenNightRun()
        {
            map.levels[10].onClick.Invoke();
            for(int id=10;id<20;id++)
            {
                Assert.AreEqual(ScreenState.Loadout,game.State);
                Assert.AreEqual(id,game.LevelIndex);
                Assert.True(game.lighting.Night);
                map.clear.onClick.Invoke();
                foreach(int i in new[]{0,1,7,8,9,10,2,6})
                    if(game.hud.options[i].interactable) game.hud.options[i].onClick.Invoke();
                Assert.True(game.hud.deploy.interactable);
                UnityEngine.Random.InitState(100*id+1);
                game.hud.deploy.onClick.Invoke();
                var b=game.Round;
                var plan=new NightTactics(b,game.Roster,game.hand,id+1);
                float progress=0;
                for(int tick=0;tick<60*285 && b.Outcome==Result.Playing;tick++)
                {
                    plan.Step();
                    if(tick%120!=0) continue;
                    game.eye.transform.position=plan.player;
                    Assert.False(b.drops.Any(s=>s.falling));
                    Assert.GreaterOrEqual(b.Progress,progress);
                    progress=b.Progress;
                    yield return null;
                }
                yield return null;
                var summary=$"Night {id+1}, {b.Kills}/{b.Total}, t={b.TimeInWave:F2}, mowers={b.spent.Count(v=>v)}, lane={b.LostLane+1}";
                Debug.Log(summary);
                Assert.AreEqual(Result.Victory,b.Outcome,summary);
                Assert.AreEqual(b.Total,b.Kills);
                Assert.AreEqual(b.level.schedule.flags.Length,b.FlagsPassed);
                Assert.AreEqual(1,b.Progress);
                Assert.AreEqual(ScreenState.End,game.State);
                Assert.True(game.Progress.Cleared(id));
                Assert.AreSame(game.level.reward,game.Earned);
                Assert.True(map.next.gameObject.activeSelf);
                map.next.onClick.Invoke();
            }
            Assert.True(game.Roster.Take(12).All(game.Progress.Has));
            Assert.False(game.Progress.Complete(19));
            Assert.AreEqual(20,game.LevelIndex);
            map.clear.onClick.Invoke();
            Assert.True(game.hud.options[11].interactable);
        }

        // Buy directly in cells once a second. Only the player's walking speed
        // and pickup radius control how much energy becomes available.
        sealed class NightTactics
        {
            public readonly Battle battle;
            public Vector3 player=new Vector3(0,1.82f,-.55f);
            readonly PlantType[] plants;
            readonly int number;
            readonly List<int> lanes=new List<int>();
            int tick;
            public NightTactics(Battle round,PlantType[] catalog,List<PlantType> hand,int id)
            {
                battle=round;
                plants=catalog.Select(p=>hand.Contains(p) ? p : null).ToArray();
                number=id;
            }
            void Place()
            {
                // Remember only HUD warnings and enemies that have already left the mist.
                if(battle.NextAt-battle.TimeInWave<=4 && !lanes.Contains(battle.NextLane))lanes.Add(battle.NextLane);
                foreach(var e in battle.enemies) if(e.z<=battle.level.visibleFrom && !lanes.Contains(e.lane)) lanes.Add(e.lane);
                foreach(int lane in lanes)
                    if(battle.grid[lane,1]==null){battle.Sow(plants[1],lane,1);return;}
                foreach(int lane in new[]{2,1,3,0,4}) if(battle.grid[lane,0]==null)
                {
                    battle.Sow(plants[number>=13 && (lane==0||lane==4)?7:0],lane,0);return;
                }
                if(lanes.Count<5 && battle.Energy<160) return;
                foreach(int row in new[]{3,2,4,5})
                    foreach(int lane in lanes) if(battle.grid[lane,row]==null)
                    {
                        int kind=row==3?(number>=15?8:1):row==2?(number>=17?9:6):row==4?(number>=19?10:2):6;
                        battle.Sow(plants[kind],lane,row);return;
                    }
            }
            public void Step()
            {
                if(tick++%60==0) Place();
                Vector3 destination=battle.level.Position(2,0);
                float best=float.PositiveInfinity;
                foreach(var drop in battle.drops)
                {
                    Vector3 point=new Vector3(battle.level.X(drop.lane),player.y,drop.z);
                    float dist=(point-player).sqrMagnitude;
                    if(dist>=best)continue;
                    best=dist;
                    destination=point;
                }
                destination.y=player.y;
                player=Vector3.MoveTowards(player,destination,6.2f/60);
                battle.Step(1f/60,player);
            }
        }
    }
}
