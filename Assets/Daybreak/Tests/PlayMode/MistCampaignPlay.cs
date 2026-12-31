using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Daybreak.Tests
{
    public sealed class MistCampaignPlay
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
            for(int i=0;i<30;i++) progress.Complete(i);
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
        public IEnumerator TenFogVictories()
        {
            map.levels[30].onClick.Invoke();
            for(int id=30;id<40;id++)
            {
                Assert.AreEqual(ScreenState.Loadout,game.State);
                Assert.AreEqual(id,game.LevelIndex);
                Assert.True(game.level.Foggy && game.lighting.Night);
                Assert.True(game.hud.deploy.interactable);
                Random.InitState(100*id+1);
                game.hud.deploy.onClick.Invoke();
                var b=game.Round;
                var plan=new MistPlan(b,game.Roster,game.hand);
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
                var summary=$"Mist {id+1}, {b.Kills}/{b.Total}, t={b.TimeInWave:F2}, mowers={b.spent.Count(v=>v)}, lane={b.LostLane+1}";
                Debug.Log(summary);
                Assert.AreEqual(Result.Victory,b.Outcome,summary);
                Assert.AreEqual(b.Total,b.Kills);
                Assert.AreEqual(b.level.schedule.flags.Length,b.FlagsPassed);
                Assert.AreEqual(1,b.Progress);
                Assert.AreEqual(ScreenState.End,game.State);
                Assert.True(game.Progress.Cleared(id));
                Assert.AreSame(game.level.reward,game.Earned);
                Assert.True(map.next.gameObject.activeSelf);
                if(id<39)map.next.onClick.Invoke();
            }
            Assert.True(game.Roster.Take(22).All(game.Progress.Has));
            Assert.False(game.Progress.Complete(39));
            Assert.False(map.plan.gameObject.activeSelf);
            map.next.onClick.Invoke();
            Assert.AreEqual(40,game.LevelIndex);
            Assert.True(game.level.roof && !game.lighting.Night);
        }

        [UnityTest]
        public IEnumerator ConcealedActorsArePooledAndDaylightRestoresClearView()
        {
            map.levels[30].onClick.Invoke();
            game.Begin();
            var round=game.Round;
            var kind=game.campaign.enemies.First(e=>e.trait==Trait.Gardener);
            var e=new Walker{lane=1,z=15,hp=kind.health,type=kind};
            round.enemies.Add(e);
            var mist=Object.FindAnyObjectByType<PoolMist>();
            Assert.True(mist && mist.isActiveAndEnabled);
            void Tick()
            {
                for(int i=0;i<5;i++)round.Step(1f/60,Vector3.one*99);
            }
            Tick();
            yield return null;
            Assert.IsEmpty(game.GetComponentsInChildren<ActorSkin>());
            Assert.True(round.Sow(game.Roster[16],1,2));
            Tick();
            yield return null;
            Assert.AreEqual(2,game.GetComponentsInChildren<ActorSkin>().Length);
            Assert.True(round.Dig(1,2));
            Tick();
            yield return null;
            Assert.IsEmpty(game.GetComponentsInChildren<ActorSkin>());
            game.Menu();
            map.poolTab.onClick.Invoke();
            map.levels[20].onClick.Invoke();
            game.Begin();
            yield return null;
            Assert.False(mist.gameObject.activeSelf);
            Assert.False(game.lighting.Night);
            Assert.True(game.lighting.Water.gameObject.activeInHierarchy);
        }

        [UnityTest]
        public IEnumerator AnUnguardedLaneFallsAfterItsMowerAndRestartsInFog()
        {
            game.PickLevel(30);
            game.Begin();
            var b=game.Round;
            for(int i=0;i<60*200 && b.Outcome==Result.Playing;i++)b.Step(1f/60,Vector3.one*99);
            yield return null;
            Assert.AreEqual(Result.Defeat,b.Outcome);
            Assert.True(b.spent[b.LostLane]);
            Assert.AreEqual(ScreenState.End,game.State);
            Assert.False(game.Progress.Cleared(30));
            game.Begin();
            yield return null;
            Assert.AreEqual(ScreenState.Playing,game.State);
            Assert.False(game.Round.spent.Any(used=>used));
            Assert.AreNotEqual(b.LaneOrder[2],game.Round.LaneOrder[2]);
            Assert.True(game.level.Foggy);
        }
    }

    // The test player knows the public board only. No spawn schedule, free
    // energy or remote collection. At most one purchase each second.
    public sealed class MistPlan
    {
        readonly Battle b;
        readonly PlantType[] cards;
        static readonly int[] Lanes={2,3,1,4,0,5};
        static readonly int[] Income={1,4,0,5,2,3};
        int tick;
        public Vector3 player=new(0,1.82f,-.55f);
        public MistPlan(Battle round,PlantType[] catalog,IEnumerable<PlantType> hand)
        {
            b=round;
            cards=catalog.Select(p=>hand.Contains(p)?p:null).ToArray();
        }
        bool Buy(int slot,int lane,int row)
        {
            var cell=b.grid[lane,row];
            if(cell!=null && !cell.type.Support)return false;
            if(b.level.IsWater(lane) && !cards[slot].Aquatic && cell==null)slot=11;
            b.Sow(cards[slot],lane,row);
            return true;
        }
        void Plant()
        {
            foreach(int lane in Income)
                if(Buy(0,lane,0))return;
            foreach(int lane in new[]{1,4})
                if(Buy(0,lane,1))return;
            int first=cards[17]?17:1;
            foreach(int lane in Lanes)
                if(Buy(b.level.IsWater(lane)?12:first,lane,2))return;
            foreach(int lane in new[]{1,4,0,5})
                if(Buy(15,lane,3))return;
            foreach(int lane in new[]{0,5})
                if(Buy(0,lane,1))return;
            if(cards[16])
            {
                if(Buy(16,1,5) || Buy(16,4,5))return;
            }
            if(cards[18] && Buy(18,2,1))return;
            foreach(int row in new[]{4,5,6,7})
                foreach(int lane in Lanes)
                {
                    bool wet=b.level.IsWater(lane);
                    int slot=wet ? (row==5 && cards[13]?13:12) :
                        row==4?first:row==5 && cards[19] && (lane==1||lane==4)?19:cards[20]?20:6;
                    if(Buy(slot,lane,row))return;
                }
        }
        public void Step()
        {
            if(tick++%60==0)Plant();
            Vector3 goal=new(0,player.y,2.6f);
            float best=float.PositiveInfinity;
            foreach(var d in b.drops)
            {
                var pos=new Vector3(b.level.X(d.lane),player.y,d.z);
                float distance=(pos-player).sqrMagnitude;
                if(distance>=best)continue;
                best=distance;
                goal=pos;
            }
            player=Vector3.MoveTowards(player,goal,6.2f/60);
            b.Step(1f/60,player);
        }
    }
}
