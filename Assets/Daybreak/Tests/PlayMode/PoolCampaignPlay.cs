using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

namespace Daybreak.Tests
{
    public sealed class PoolCampaignPlay
    {
        YardGame game;
        DayHud map;
        Random.State random;
        [UnitySetUp]
        public IEnumerator Open()
        {
            random=Random.state;
            yield return SceneManager.LoadSceneAsync("FrontYardDay");
            yield return null;
            game=Object.FindAnyObjectByType<YardGame>();
            game.Mode=Difficulty.Normal;
            map=game.hud.day;
            var progress=new GardenProgress(game.campaign);
            for(int i=0;i<20;i++) progress.Complete(i);
            game.OpenProfile(progress);
            game.Menu();
            Time.timeScale=0;
        }

        [UnityTearDown]
        public IEnumerator Close()
        {
            Random.state=random;
            Time.timeScale=1;
            if(game) game.Menu();
            yield return null;
        }

        [UnityTest]
        public IEnumerator PoolEntryRetryAndReturnToFiveLanes()
        {
            Assert.True(game.lighting.Water.gameObject.activeInHierarchy);
            Assert.False(game.lighting.garden.gameObject.activeInHierarchy);
            Assert.True(map.levels[20].isActiveAndEnabled && map.levels[20].interactable);
            Assert.False(map.levels[21].interactable);
            map.levels[20].onClick.Invoke();
            Assert.True(game.hand.Contains(game.Roster[11]));
            game.hud.deploy.onClick.Invoke();
            var round=game.Round;
            Assert.AreEqual(6,game.hud.lines.Count(l=>l.isActiveAndEnabled));
            Assert.True(round.Sow(game.Roster[11],2,0));
            Assert.True(round.Sow(game.Roster[1],2,0));
            game.eye.transform.position=game.level.Position(2,2);
            for(int i=0;i<60*31;i++) round.Step(1f/60,Vector3.one*99);
            yield return null;
            yield return null;
            Assert.Less(game.eye.transform.position.y,1.5f);
            var cast=game.GetComponentsInChildren<ActorSkin>();
            Assert.AreEqual(3,cast.Length);
            var enemy=cast.Single(s=>s.transform.forward.z<0);
            Assert.Greater(enemy.transform.position.y,2);
            Assert.True(enemy.animator.GetCurrentAnimatorStateInfo(0).IsName("Base Layer.Descend"));
            game.Pause();
            game.hud.resume.onClick.Invoke();
            game.Begin();
            Assert.AreNotEqual(round.LaneOrder[2],game.Round.LaneOrder[2]);
            Assert.IsEmpty(game.GetComponentsInChildren<ActorSkin>());
            game.Menu();
            map.dayTab.onClick.Invoke();
            map.levels[0].onClick.Invoke();
            game.Begin();
            yield return null;
            Assert.True(game.lighting.garden.gameObject.activeInHierarchy);
            Assert.False(game.lighting.Water.gameObject.activeInHierarchy);
            Assert.AreEqual(5,game.hud.lines.Count(l=>l.isActiveAndEnabled));
            Assert.AreEqual(1.82f,game.eye.transform.position.y,.001f);
        }

        [UnityTest]
        public IEnumerator SowAndDigBothLayersThroughTheKeyboard()
        {
            var keyboard=InputSystem.AddDevice<Keyboard>();
            try
            {
                game.PickLevel(20);
                game.Begin();
                game.eye.transform.position=new Vector3(game.level.X(2),1.82f,-.55f);
                yield return null;
                var b=game.Round;
                IEnumerator Press(params Key[] keys)
                {
                    InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));
                    yield return null;
                    InputSystem.QueueStateEvent(keyboard,new KeyboardState());
                    yield return null;
                }
                yield return Press(Key.Digit3,Key.E);
                Assert.IsEmpty(b.plants);
                Assert.AreEqual(b.level.startEnergy,b.Energy);
                yield return Press(Key.Digit2,Key.E);
                var pad=b.plants.Single();
                Assert.AreEqual(Botany.Float,pad.type.ability);
                Assert.AreEqual((2,1),(pad.lane,pad.row));
                yield return Press(Key.Digit3,Key.E);
                Assert.AreSame(game.Roster[1],b.grid[2,1].type);
                int balance=b.Energy;
                yield return Press(Key.F);
                Assert.AreSame(pad,b.grid[2,1]);
                yield return Press(Key.F);
                Assert.IsEmpty(b.plants);
                Assert.AreEqual(balance,b.Energy);
            }
            finally
            {
                InputSystem.RemoveDevice(keyboard);
            }
        }

        [UnityTest]
        public IEnumerator EntireCollectionCanBeSelectedAcrossAllFiveChapters()
        {
            for(int i=20;i<60;i++) game.Progress.Complete(i);
            game.Menu();
            foreach(int start in new[]{20,0,10,30,40,50,20})
            {
                (start==50?map.moonTab:start==40?map.roofTab:start==0?map.dayTab:start==10?map.nightTab:start==30?map.mistTab:map.poolTab).onClick.Invoke();
                map.levels[start].onClick.Invoke();
                Assert.AreEqual(32,game.Roster.Length);
                foreach(var option in game.hud.options)
                {
                    map.clear.onClick.Invoke();
                    Assert.True(option.interactable);
                    option.onClick.Invoke();
                    Assert.AreEqual(1,game.hand.Count);
                    if(game.hand[0]!=game.Roster[1]) game.hud.options[1].onClick.Invoke();
                    Assert.True(game.ValidHand());
                }
                game.Menu();
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator TenPoolVictories()
        {
            map.levels[20].onClick.Invoke();
            for(int id=20;id<30;id++)
            {
                Assert.AreEqual(ScreenState.Loadout,game.State);
                Assert.AreEqual(id,game.LevelIndex);
                Assert.True(game.level.backyard && !game.lighting.Night);
                Assert.True(game.hud.deploy.interactable);
                Random.InitState(100*id+1);
                game.hud.deploy.onClick.Invoke();
                var b=game.Round;
                var plan=new PoolPlan(b,game.Roster,game.hand);
                float progress=0;
                for(int tick=0;tick<60*285 && b.Outcome==Result.Playing;tick++)
                {
                    plan.Step();
                    if(tick%120!=0) continue;
                    game.eye.transform.position=plan.player;
                    Assert.GreaterOrEqual(b.Progress,progress);
                    progress=b.Progress;
                    yield return null;
                }
                yield return null;
                var summary=$"Pool {id+1}, {b.Kills}/{b.Total}, t={b.TimeInWave:F2}, mowers={b.spent.Count(v=>v)}, lane={b.LostLane+1}";
                Debug.Log(summary);
                Assert.AreEqual(Result.Victory,b.Outcome,summary);
                Assert.AreEqual(b.Total,b.Kills);
                Assert.AreEqual(b.level.schedule.flags.Length,b.FlagsPassed);
                Assert.AreEqual(1,b.Progress);
                Assert.AreEqual(ScreenState.End,game.State);
                Assert.True(game.Progress.Cleared(id));
                Assert.AreSame(game.level.reward,game.Earned);
                Assert.True(map.next.gameObject.activeSelf);
                if(id<29)map.next.onClick.Invoke();
            }
            Assert.True(game.Roster.Take(17).All(game.Progress.Has));
            Assert.False(game.Progress.Complete(29));
            Assert.False(map.plan.gameObject.activeSelf);
            map.next.onClick.Invoke();
            Assert.AreEqual(30,game.LevelIndex);
        }

        // Use the offered hand only. Buy at most once per second and walk to every pickup.
        sealed class PoolPlan
        {
            readonly Battle b;
            readonly PlantType[] cards;
            readonly List<int> lanes=new();
            public Vector3 player=new(0,1.82f,-.55f);
            int tick;

            public PoolPlan(Battle battle,PlantType[] catalog,IEnumerable<PlantType> hand)
            {
                b=battle;
                cards=catalog.Select(p=>hand.Contains(p)?p:null).ToArray();
            }

            bool Buy(int slot,int lane,int row)
            {
                var cell=b.grid[lane,row];
                if(cell!=null && cell.type.ability!=Botany.Float) return false;
                if(b.level.IsWater(lane) && !cards[slot].Aquatic && cell==null) slot=11;
                b.Sow(cards[slot],lane,row);
                return true;
            }

            void Place()
            {
                if(b.NextAt-b.TimeInWave<=4 && !lanes.Contains(b.NextLane)) lanes.Add(b.NextLane);
                foreach(var e in b.enemies) if(e.age>2 && !lanes.Contains(e.lane)) lanes.Add(e.lane);
                foreach(int lane in lanes)
                    if(Buy(b.level.IsWater(lane)&&cards[12]?12:cards[13]?6:1,lane,1)) return;
                foreach(int lane in new[]{1,4,0,5})
                    if(Buy(0,lane,0)) return;
                // Reinforce the pool before spending on floating generators.
                if(cards[13] && cards[12])
                    foreach(int lane in b.level.waterLanes)
                        if(Buy(12,lane,2))return;
                foreach(int lane in b.level.waterLanes)
                    if(Buy(0,lane,0)) return;
                if(lanes.Count<6 && b.Energy<160) return;
                foreach(int row in new[]{2,3,5,4,6})
                    foreach(int lane in lanes)
                    {
                        bool water=b.level.IsWater(lane);
                        int slot=row==2?(water && cards[13]?12:cards[15]?15:6):
                            row==3?(water && cards[13]?13:6):
                            row==5?10:6;
                        if(Buy(slot,lane,row)) return;
                    }
            }

            public void Step()
            {
                if(tick++%60==0) Place();
                Vector3 goal=new(0,player.y,2.6f);
                float best=float.PositiveInfinity;
                foreach(var s in b.drops)
                {
                    Vector3 pos=new(b.level.X(s.lane),player.y,s.z);
                    float d=(pos-player).sqrMagnitude;
                    if(d>=best)continue;
                    best=d;
                    goal=pos;
                }
                player=Vector3.MoveTowards(player,goal,6.2f/60);
                b.Step(1f/60,player);
            }
        }
    }
}
