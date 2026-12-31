using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Daybreak.Tests
{
    public sealed class MoonRoofCampaignPlay
    {
        YardGame game;
        Random.State rng;

        [UnitySetUp]
        public IEnumerator Open()
        {
            rng=Random.state;
            yield return SceneManager.LoadSceneAsync("FrontYardDay");
            yield return null;
            game=Object.FindAnyObjectByType<YardGame>();
            game.Mode=Difficulty.Normal;
            var save=new GardenProgress(game.campaign);
            for(int i=0;i<50;i++)save.Complete(i);
            game.OpenProfile(save);
            game.Menu();
            Time.timeScale=0;
        }

        [UnityTearDown]
        public IEnumerator Close()
        {
            Random.state=rng;
            Time.timeScale=1;
            if(game)game.Menu();
            yield return null;
        }

        [UnityTest]
        public IEnumerator ChapterThroughFinalReward()
        {
            var map=game.hud.day;
            map.moonTab.onClick.Invoke();
            Assert.AreEqual(10,map.levels.Count(b=>b.gameObject.activeSelf));
            map.levels[50].onClick.Invoke();
            for(int id=50;id<60;id++)
            {
                Random.InitState(760+id);
                Assert.AreEqual(ScreenState.Loadout,game.State);
                Assert.AreEqual(id,game.LevelIndex);
                Assert.True(game.lighting.Night && game.level.roof && game.hud.deploy.interactable);
                Assert.IsTrue(game.hand.All(game.Progress.Has));
                game.hud.deploy.onClick.Invoke();
                bool last=id==59;
                Assert.AreEqual(!last,GameObject.Find(game.lighting.roofPrefab.name+"(Clone)")!=null);
                var b=game.Round;
                Assert.AreEqual(15,b.plants.Count);
                Assert.AreEqual(game.level.startEnergy,b.Energy);
                var player=new Vector3(0,0,.24f);
                var page=game.Roster;
                int cars=0,wear=0;
                bool throwing=false;
                float high=0;
                for(int tick=0;tick<60*360 && b.Outcome==Result.Playing;tick++)
                {
                    if(tick%30==0)Build(b,page,id);
                    if(b.drops.Count>0)
                    {
                        var s=b.drops[0];
                        player=Vector3.MoveTowards(player,new Vector3(b.level.X(s.lane),0,s.z),6.2f/60);
                    }
                    b.Step(1f/60,player);
                    if(!throwing && b.Motion=="Hurl")cars++;
                    throwing=b.Motion=="Hurl";
                    wear=Mathf.Max(wear,b.DamageStage);
                    if(tick%120!=0)continue;
                    Assert.GreaterOrEqual(b.Progress,high);
                    high=b.Progress;
                    game.eye.transform.position=player+Vector3.up*(game.level.Surface(player.z)+1.82f);
                    yield return null;
                }
                yield return null;
                var report=$"MoonRoof {id+1}: {b.Outcome} {b.Kills}/{b.Total}, {b.TimeInWave:F1}s, mowers {b.spent.Count(v=>v)}, energy {b.Energy}, HP {b.BossHP}, cars {cars}, breaks {wear}";
                Debug.Log(report);
                Assert.AreEqual(Result.Victory,b.Outcome,report);
                Assert.AreEqual(b.Total,b.Kills);
                Assert.AreEqual(1,b.Progress);
                Assert.AreEqual(ScreenState.End,game.State);
                Assert.True(game.Progress.Cleared(id));
                Assert.AreSame(game.level.reward,game.Earned);
                Assert.AreEqual(!last,map.next.gameObject.activeSelf);
                if(last)
                {
                    Assert.AreEqual(3,wear);
                    Assert.GreaterOrEqual(cars,1);
                    Assert.True(b.ShutdownComplete);
                    Assert.IsEmpty(b.level.schedule.arrivals);
                    Assert.True(game.Roster.All(game.Progress.Has));
                    Assert.True(map.plan.gameObject.activeSelf);
                }
                else map.next.onClick.Invoke();
            }
        }

        void Build(Battle b,PlantType[] roster,int id)
        {
            bool Need(int x,int y,int index)
            {
                var cell=b.grid[x,y];
                if(cell!=null && !cell.type.Support)return false;
                var type=roster[index];
                Assert.Contains(type,game.hand);
                if(cell==null && y<5 && type.ability!=Botany.Houseleek)
                    b.Sow(roster[21],x,y);
                b.Sow(type,x,y);
                return true;
            }
            int shot=id>=52?27:22;
            if(id==59)
            {
                if(b.Warning is >.7f and <=3)
                {
                    for(int x=b.CargoLane;x<=b.CargoLane+1;x++)
                        if(Need(x,b.CargoRow+1,30))return;
                    return;
                }
                foreach(int lane in b.LaneOrder)if(Need(lane,0,7))return;
                foreach(int lane in b.LaneOrder)if(Need(lane,6,shot))return;
                foreach(int lane in b.LaneOrder)if(Need(lane,2,shot))return;
                foreach(int lane in b.LaneOrder)if(Need(lane,5,29))return;
                return;
            }
            foreach(int x in b.LaneOrder)if(Need(x,0,7))return;
            foreach(int x in b.LaneOrder)if(Need(x,1,shot))return;
            foreach(int x in b.LaneOrder)if(Need(x,2,shot))return;
            foreach(int x in b.LaneOrder)if(Need(x,5,id>=56?29:26))return;
            foreach(int x in b.LaneOrder)if(Need(x,6,23))return;
            foreach(int x in b.LaneOrder)if(Need(x,7,shot))return;
        }
    }
}
