using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Daybreak.Tests
{
    public sealed class SpawnDirectorTests
    {
        GardenCampaign campaign;

        [SetUp]
        public void Setup() => campaign=AssetDatabase.LoadAssetAtPath<GardenCampaign>(
            "Assets/Daybreak/Data/Campaign/FrontYard.asset");

        static SpawnDirector Director(YardLevel level,int seed,Difficulty mode,List<Arrival> sent)
            => new SpawnDirector(level,Enumerable.Range(0,level.lanes).ToArray(),mode,seed,sent.Add);

        [Test]
        public void EveryMapHasGrowingPaymentsAndLegalChoices()
        {
            foreach(var l in campaign.levels.Take(59))
            {
                var w=l.schedule;
                Assert.True(w.UsesBudget,l.name);
                var b=w.budget;
                Assert.AreEqual(w.Timeline()[0].delay,b.firstAt);
                Assert.AreEqual(w.flags.Length,b.income.Length);
                Assert.AreEqual(w.flags.Length,b.grants.Length);
                float rate=0,grant=0,at=b.firstAt;
                for(int i=0;i<w.flags.Length;i++)
                {
                    Assert.Greater(w.flags[i],at,l.name);
                    Assert.Greater(b.income[i],rate,l.name);
                    Assert.Greater(b.grants[i],grant,l.name);
                    rate=b.income[i];grant=b.grants[i];at=w.flags[i];
                }
                Assert.True(b.roster.Any(c=>c.afterFlags==0));
                foreach(var c in b.roster)
                {
                    Assert.Greater(c.weight,0);
                    Assert.Greater(c.enemy.spawnCost,0);
                    Assert.That(c.afterFlags,Is.InRange(0,w.flags.Length-1));
                    Assert.True(Enumerable.Range(0,l.lanes).Any(i=>c.enemy.CanEnter(l,i)));
                }
                var pool=b.roster.Select(c=>c.enemy).ToList();
                if(b.finalGuest)pool.Add(b.finalGuest);
                CollectionAssert.AreEquivalent(w.arrivals.Select(a=>a.type).Distinct(),pool);
            }
            Assert.False(campaign.levels[59].schedule.UsesBudget);
        }

        [TestCase(Difficulty.Normal,100)]
        [TestCase(Difficulty.Increased,125)]
        [TestCase(Difficulty.Hard,150)]
        [TestCase(Difficulty.HardMod,200)]
        public void MoneyConservedAndFinalFlagClosesEachLevel(Difficulty mode,int percent)
        {
            foreach(var l in campaign.levels.Take(59))
            {
                var events=new List<Arrival>();
                var d=Director(l,387,mode,events);
                var budget=l.schedule.budget;
                double amount=d.Pending.spawnCost;
                float at=budget.firstAt;
                for(int i=0;i<l.schedule.flags.Length;i++)
                {
                    float end=l.schedule.flags[i];
                    amount+=(end-at)*budget.income[i]+budget.grants[i];
                    d.Advance(end);
                    while(d.InWave)
                    {
                        Assert.AreEqual(0,d.Rate);
                        Assert.False(d.Finished);
                        d.Advance(d.NextAt+.001f);
                    }
                    at=d.LastSpawn;
                    if(i+1<l.schedule.flags.Length)
                    {
                        Assert.Less(at,l.schedule.flags[i+1]);
                        Assert.AreEqual(budget.income[i+1]*percent/100f,d.Rate,.00001f);
                    }
                }
                d.Advance(1000);
                Assert.AreEqual(amount*percent/100,d.Awarded,.001,l.name);
                Assert.AreEqual(events.Sum(e=>e.type.spawnCost),d.Spent);
                Assert.AreEqual(d.Awarded-d.Spent,d.Points,.001);
                Assert.True(d.Finished);
                Assert.AreEqual(-1,d.Lane);
                Assert.AreEqual(l.schedule.flags.Length,d.Flags);
                Assert.AreEqual(budget.firstAt,events[0].delay);
                Assert.GreaterOrEqual(events.Last().delay,at);
                Assert.AreEqual(budget.finalGuest?1:0,events.Count(e=>e.type.trait==Trait.Stovemaker));
                foreach(var a in events)
                {
                    Assert.True(a.type.CanEnter(l,a.lane));
                    if(a.type==budget.finalGuest) Assert.GreaterOrEqual(a.delay,l.schedule.flags.Last());
                    else
                    {
                        var entry=budget.roster.Single(c=>c.enemy==a.type);
                        if(entry.afterFlags>0) Assert.Greater(a.delay,l.schedule.flags[entry.afterFlags-1]);
                    }
                }
                int count=d.Sent;
                d.Advance(1200);
                Assert.AreEqual(count,d.Sent);
            }
        }

        [Test]
        public void InsufficientFundsPreserveExpensiveOrderAndLane()
        {
            var l=campaign.levels[9];
            var events=new List<Arrival>();
            for(int seed=1;seed<100;seed++)
            {
                events.Clear();
                var d=Director(l,seed,Difficulty.Normal,events);
                d.Advance(d.NextAt);
                var pending=d.Pending;
                if(pending.spawnCost<=2 || d.NextAt>=l.schedule.flags[0])continue;
                int lane=d.Lane;
                float due=d.NextAt;
                d.Advance(due-.3f);
                Assert.GreaterOrEqual(d.Points,2);
                Assert.Less(d.Points,pending.spawnCost);
                Assert.AreSame(pending,d.Pending);
                Assert.AreEqual(lane,d.Lane);
                Assert.AreEqual(1,events.Count);
                d.Advance(due+.01f);
                Assert.AreSame(pending,events[1].type);
                Assert.AreEqual(lane,events[1].lane);
                return;
            }
            Assert.Fail("No seed chose a costly second unit");
        }

        [Test]
        public void CurrentWaveUsesOldPoolAndNewPoolOpensAfterIt()
        {
            var l=campaign.levels[1];
            var events=new List<Arrival>();
            var d=Director(l,18,Difficulty.Normal,events);
            d.Advance(l.schedule.flags[0]);
            Assert.AreEqual(1,d.Flags);
            Assert.AreEqual(0,d.Unlocked);
            d.Advance(l.schedule.flags[0]+4);
            Assert.True(events.All(a=>a.type.trait==Trait.Gardener));
            Assert.AreEqual(1,d.Unlocked);
            Assert.True(l.schedule.budget.roster.Any(c=>c.afterFlags==1));
        }

        [Test]
        public void RandomChoicesAreIndependentOfFrameRateAndVaryBeyondLanePermutation()
        {
            var l=campaign.levels[38];
            var whole=new List<Arrival>();
            var small=new List<Arrival>();
            var other=new List<Arrival>();
            Director(l,923,Difficulty.HardMod,whole).Advance(500);
            var d=Director(l,923,Difficulty.HardMod,small);
            for(int i=0;i<=5000;i++)d.Advance(i*.1f);
            Assert.AreEqual(whole.Count,small.Count);
            for(int i=0;i<whole.Count;i++)
            {
                Assert.AreEqual(whole[i].lane,small[i].lane);
                Assert.AreSame(whole[i].type,small[i].type);
                Assert.AreEqual(whole[i].delay,small[i].delay,.001f);
            }
            Director(l,135,Difficulty.HardMod,other).Advance(500);
            Assert.False(whole.Select(a=>a.type).SequenceEqual(other.Select(a=>a.type)));
            Assert.False(whole.Select(a=>a.lane).SequenceEqual(other.Select(a=>a.lane)));
        }

        [Test]
        public void BossKeepsHisOwnDeploymentSystem()
        {
            var l=campaign.levels[59];
            var old=Random.state;
            try
            {
                foreach(Difficulty difficulty in System.Enum.GetValues(typeof(Difficulty)))
                {
                    Random.InitState(500);
                    var battle=new Battle(l,null,difficulty);
                    Assert.IsNull(battle.Spawner);
                    for(int i=0;i<60*15;i++)battle.Step(1/60f,Vector3.zero);
                    Assert.AreEqual(1,battle.Deployed);
                    Assert.AreSame(l.finale.crew[0],battle.enemies.Single().type);
                    Assert.AreEqual(battle.LaneOrder[0],battle.enemies.Single().lane);
                }
            }
            finally { Random.state=old; }
        }
    }
}
