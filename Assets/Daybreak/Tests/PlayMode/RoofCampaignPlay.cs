using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Daybreak.Tests
{
    public sealed class RoofCampaignPlay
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
            for(int i=0;i<40;i++) progress.Complete(i);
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
        public IEnumerator TenRoofVictoriesFromAnExistingProfile()
        {
            map.levels[40].onClick.Invoke();
            for(int id=40;id<50;id++)
            {
                Assert.AreEqual(ScreenState.Loadout,game.State);
                Assert.AreEqual(id,game.LevelIndex);
                Assert.True(game.level.roof && !game.lighting.Night);
                Assert.True(game.hud.deploy.interactable);
                Random.InitState(100*id+1);
                game.hud.deploy.onClick.Invoke();
                var b=game.Round;
                var plan=new RoofPlan(b,game.Roster,game.hand);
                float progress=0;
                for(int tick=0;tick<60*300 && b.Outcome==Result.Playing;tick++)
                {
                    plan.Step();
                    if(tick%120!=0)continue;
                    game.eye.transform.position=plan.player;
                    Assert.GreaterOrEqual(b.Progress,progress);
                    progress=b.Progress;
                    yield return null;
                }
                yield return null;
                var summary=$"Roof {id+1}, {b.Kills}/{b.Total}, t={b.TimeInWave:F2}, mowers={b.spent.Count(v=>v)}, lane={b.LostLane+1}, energy={b.Energy}";
                Debug.Log(summary);
                Assert.AreEqual(Result.Victory,b.Outcome,summary);
                Assert.AreEqual(b.Total,b.Kills);
                Assert.AreEqual(b.level.schedule.flags.Length,b.FlagsPassed);
                Assert.AreEqual(1,b.Progress);
                Assert.AreEqual(ScreenState.End,game.State);
                Assert.True(game.Progress.Cleared(id));
                Assert.AreSame(game.level.reward,game.Earned);
                Assert.True(map.next.gameObject.activeSelf);
                if(id<49)map.next.onClick.Invoke();
            }
            Assert.True(game.Roster.Take(27).All(game.Progress.Has));
            Assert.False(game.Progress.Has(game.Roster[27]));
            map.next.onClick.Invoke();
            Assert.AreEqual(50,game.LevelIndex);
            map.clear.onClick.Invoke();
            game.hud.options[26].onClick.Invoke();
            Assert.True(game.ValidHand());
        }

        [UnityTest]
        public IEnumerator LaddersAreOnlyOnTheRoofAndAllLanesStartBelowTheirEave()
        {
            game.PickLevel(40);
            game.Begin();
            var l=game.level;
            var roof=GameObject.Find(game.lighting.roofPrefab.name+"(Clone)").transform;
            for(int i=0;i<5;i++)
            {
                var ladder=roof.Find("Ladder "+(i+1));
                var parts=ladder.GetComponentsInChildren<MeshRenderer>();
                Assert.AreEqual(3,parts.Length);
                Assert.Greater(parts.Max(r=>r.bounds.max.y),-l.roofRise+1);
                Assert.Less(parts.Min(r=>r.bounds.min.y),-l.roofRise-5);
                Assert.Greater(ladder.position.z,3*l.Run);
                Assert.AreEqual(l.X(i),ladder.position.x,.01f);
                var w=new Walker{lane=i,type=game.campaign.enemies[i==2?16:0]};
                var start=RoofRoute.Climb(l,w);
                Assert.Less(start.y+(i==2?5:2.4f),-l.roofRise);
                for(int frame=0;frame<100;frame++)
                {
                    w.age=RoofRoute.Duration(w)*frame/100;
                    var point=RoofRoute.Climb(l,w);
                    if(Mathf.Abs(point.z-ladder.position.z)<.06f)
                        Assert.Greater(point.y,ladder.position.y);
                }
                w.age=RoofRoute.Duration(w);
                var end=RoofRoute.Climb(l,w);
                Assert.AreEqual(l.visibleFrom,end.z,.01f);
                Assert.AreEqual(l.Surface(end.z),end.y,.01f);
            }
            var b=game.Round;
            while(b.TimeInWave<b.NextAt && b.Sent==0)b.Step(1f/60,Vector3.zero);
            Assert.True(b.enemies[0].crossing);
            for(int i=0;i<200;i++)b.Step(1f/60,Vector3.zero);
            Assert.False(b.enemies[0].crossing);
            yield return null;
            var walker=game.GetComponentsInChildren<ActorSkin>().Single();
            Assert.AreEqual(l.Surface(walker.transform.position.z),walker.transform.position.y,.01f);
            var order=b.LaneOrder;
            game.Begin();
            Assert.AreNotEqual(order[0],game.Round.LaneOrder[0]);
            Assert.IsEmpty(game.GetComponentsInChildren<ActorSkin>());
            game.Menu();
            map.dayTab.onClick.Invoke();
            Assert.False(roof.gameObject.activeSelf);
            Assert.AreEqual(Vector3.zero,game.lighting.garden.position);
            map.mistTab.onClick.Invoke();
            Assert.True(game.lighting.Night);
            map.roofTab.onClick.Invoke();
            Assert.True(roof.gameObject.activeSelf && !game.lighting.Night);
            Assert.False(game.lighting.Water.gameObject.activeInHierarchy);
        }

        [UnityTest]
        public IEnumerator OpenGrilleShowsDoubleDamageAndClearsOnRestart()
        {
            for(int i=40;i<49;i++)game.Progress.Complete(i);
            game.PickLevel(49);
            game.Begin();
            var b=game.Round;
            Assert.True(b.Sow(game.Roster[24],1,7));
            var type=game.campaign.enemies.Single(e=>e.trait==Trait.Stovemaker);
            var boss=new Walker{lane=1,z=game.level.Z(7)+1.4f,type=type,hp=type.health/2};
            b.enemies.Add(boss);
            for(int i=0;i<70;i++)b.Step(1f/60,Vector3.zero);
            yield return null;
            Assert.True(boss.Open && map.bossPanel.activeInHierarchy);
            StringAssert.Contains("×2",map.bossName.text);
            Assert.AreEqual(75.5f,map.bossHealth.rectTransform.sizeDelta.x,.1f);
            game.Begin();
            yield return null;
            Assert.False(map.bossPanel.activeSelf);
            Assert.False(GameObject.Find("Firebox").GetComponent<Light>().enabled);
        }

        [UnityTest]
        public IEnumerator MowerAndDefeatThenFreshRestart()
        {
            game.PickLevel(40);
            game.Begin();
            var b=game.Round;
            for(int i=0;i<60*160 && b.Outcome==Result.Playing;i++)b.Step(1f/60,Vector3.one*99);
            yield return null;
            Assert.AreEqual(Result.Defeat,b.Outcome);
            Assert.True(b.spent[b.LostLane]);
            Assert.False(game.Progress.Cleared(40));
            game.hud.retry.onClick.Invoke();
            Assert.True(game.Round.spent.All(spent=>!spent));
            Assert.AreEqual(0,game.Round.Sent);
            Assert.AreEqual(game.level.startEnergy,game.Round.Energy);
        }
    }

    // A repeatable playthrough at 60 Hz. The player runs between live drops at the
    // normal walking speed and spends only earned energy on the selected hand.
    public sealed class RoofPlan
    {
        readonly Battle b;
        readonly PlantType[] cards;
        static readonly int[] Lanes={2,1,3,0,4};
        int tick;
        public Vector3 player;
        public RoofPlan(Battle round,PlantType[] catalog,IEnumerable<PlantType> hand)
        {
            b=round;
            cards=catalog.Select(p=>hand.Contains(p)?p:null).ToArray();
            player=new Vector3(0,b.level.Surface(.24f)+1.82f,.24f);
        }

        bool Buy(int slot,int lane,int row)
        {
            var cell=b.grid[lane,row];
            if(cell!=null && !cell.type.Support)return false;
            if(row<5 && cell==null && slot!=24)slot=21;
            b.Sow(cards[slot],lane,row);
            return true;
        }

        void Plant()
        {
            foreach(int lane in Lanes)if(Buy(0,lane,5))return;
            foreach(var e in b.enemies)
                if(!e.crossing && Buy(1,e.lane,7))return;
            foreach(int lane in Lanes)if(Buy(0,lane,6))return;
            foreach(int lane in Lanes)if(Buy(1,lane,7))return;
            int first=cards[22]?22:20;
            foreach(var e in b.enemies)
                if(!e.crossing && Buy(first,e.lane,4))return;
            foreach(int lane in Lanes)if(Buy(first,lane,4))return;
            foreach(int lane in Lanes)if(Buy(cards[24]?24:2,lane,9))return;
            foreach(int lane in Lanes)if(Buy(cards[23]?23:20,lane,8))return;
            foreach(int lane in Lanes)if(Buy(cards[25]?25:first,lane,3))return;
            foreach(int lane in Lanes)if(Buy(20,lane,2))return;
        }

        public void Step()
        {
            if(tick++%60==0)Plant();
            Vector3 goal=new(0,player.y,b.level.Z(6));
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
            player.y=b.level.Surface(player.z)+1.82f;
            b.Step(1f/60,player);
        }
    }
}
