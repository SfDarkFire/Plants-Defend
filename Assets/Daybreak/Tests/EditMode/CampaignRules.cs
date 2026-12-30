using System.Linq;
using UnityEngine;
using UnityEditor;
using NUnit.Framework;

namespace Daybreak.Tests
{
    public sealed class CampaignRules
    {
        GardenCampaign campaign;
        YardLevel level;
        Battle round;
        const float Dt=1f/60;
        static readonly Vector3 Away=new Vector3(100,0,100);

        [SetUp]
        public void SetUp()
        {
            campaign=AssetDatabase.LoadAssetAtPath<GardenCampaign>("Assets/Daybreak/Data/Campaign/FrontYard.asset");
            level=campaign.levels[0];
            round=new Battle(level);
        }
        void Steps(int ticks,Vector3? at=null)
        {
            for(int i=0;i<ticks;i++) round.Step(Dt,at??Away);
        }
        Walker Add(int type=0,int lane=2,float z=10)
        {
            var kind=campaign.enemies[type];
            var unit=new Walker {lane=lane,z=z,type=kind,hp=kind.health,armor=kind.armor};
            round.enemies.Add(unit);
            return unit;
        }

        [Test]
        public void TenOrderedLevelsWithMassAttacksAndPatrols()
        {
            Assert.AreEqual(60,campaign.levels.Distinct().Count());
            CollectionAssert.AreEqual(new[]{24f,24f,24f,24f,22f,22f,24f,22f,20f,22f},
                campaign.levels.Take(10).Select(l=>l.schedule.Timeline()[0].delay));
            int prev=0;
            foreach(var l in campaign.levels.Take(10))
            {
                var t=l.schedule.Timeline();
                Assert.Greater(t.Length,prev);
                prev=t.Length;
                Assert.IsTrue(t.All(a=>a.type!=null && a.lane>=0 && a.lane<5));
                var flags=l.schedule.flags;
                Assert.GreaterOrEqual(flags.Length,2);
                for(int j=0;j<flags.Length;j++)
                {
                    Assert.GreaterOrEqual(t.Count(a=>a.delay==flags[j]),2);
                    if(j>0) Assert.True(t.Any(a=>a.delay>flags[j-1]+6 && a.delay<flags[j] &&
                        t.Count(v=>v.delay==a.delay)==1));
                }
                Assert.AreEqual((10,12,10),((int)l.firstSky,(int)l.skyPeriod,(int)l.lifetime));
                Assert.AreEqual(2,l.plants[1].interval);
                Assert.AreEqual(18,l.plants[0].interval);
                Assert.AreEqual(12,l.plants[0].firstProduction);
            }
            CollectionAssert.AreEqual(new[]{1,2,4,7,10,14,17,20,24,27,30,34,37,40,44,47,50,54,57},campaign.enemies.Select(e=>
                System.Array.FindIndex(campaign.levels,l=>l.schedule.arrivals.Any(a=>a.type==e))+1));
        }

        [Test]
        public void RerollMovesEveryLaneAndLeavesAuthoredFormationsUntouched()
        {
            var map=campaign.levels[3];
            var authored=map.schedule.arrivals.ToArray();
            var prior=new Battle(map);
            for(int i=0;i<20;i++)
            {
                var next=new Battle(map,prior.LaneOrder);
                CollectionAssert.AreEquivalent(Enumerable.Range(0,map.lanes),next.LaneOrder);
                for(int lane=0;lane<map.lanes;lane++)
                    Assert.AreNotEqual(prior.LaneOrder[lane],next.LaneOrder[lane]);
                Assert.AreEqual(prior.EndAt,next.EndAt);
                Assert.AreEqual(prior.Total,next.Total);
                prior=next;
            }
            CollectionAssert.AreEqual(authored,map.schedule.arrivals);
        }

        [Test]
        public void DigCostsNothingAndDoesNotRefundOrProduceAfterRemoval()
        {
            Assert.False(round.Dig(-1,0));
            Assert.False(round.Dig(0,level.cells));
            Assert.False(round.Dig(1,1));
            Assert.True(round.Sow(level.plants[0],1,1));
            Steps(710);
            Assert.True(round.Dig(1,1));
            Assert.IsNull(round.grid[1,1]);
            Assert.IsEmpty(round.plants);
            Assert.False(round.Dig(1,1));
            Steps(30);
            Assert.False(round.drops.Any(d=>!d.falling));
            Assert.AreEqual(60,round.Energy);
            Assert.True(round.Sow(level.plants[1],1,1));
            Assert.True(round.Dig(1,1));
            Assert.AreEqual(0,round.Energy);
        }

        [Test]
        public void DigReleasesBitingWalkerOnItsOriginalLane()
        {
            Assert.True(round.Sow(level.plants[2],3,1));
            Assert.True(round.Sow(level.plants[2],2,1));
            var walker=Add(1,3,level.Z(1)+1);
            Steps(1);
            Assert.IsTrue(walker.biting);
            float start=walker.z;
            Assert.True(round.Dig(3,1));
            Steps(8,level.Position(3,1));
            Assert.False(walker.biting);
            Assert.AreEqual(3,walker.lane);
            Assert.Less(walker.z,start);
            Assert.AreEqual(level.plants[2].health,round.grid[2,1].hp);
        }

        [Test]
        public void SunTimingAndTenSecondsOfPickupTime()
        {
            round.Sow(level.plants[0],1,0);
            Steps(598);
            Assert.IsEmpty(round.drops);
            Steps(4);
            Assert.IsTrue(round.drops.Single().falling);
            Steps(116);
            Assert.AreEqual(1,round.drops.Count);
            Steps(4);
            Assert.AreEqual(2,round.drops.Count);
            Steps(543);
            Assert.AreEqual(2,round.drops.Count);
            Steps(12);
            Assert.IsFalse(round.drops.Single().falling);
            Steps(47);
            Assert.IsTrue(round.drops.Single().falling);
            Steps(479);
            Assert.AreEqual(2,round.drops.Count);
        }

        [Test]
        public void SpawnsKeepTimeAndFinalWaveStillHasToBeDefeated()
        {
            var slow=Object.Instantiate(campaign.enemies[0]);
            var copy=Object.Instantiate(level);
            var timeline=ScriptableObject.CreateInstance<Wave>();
            try
            {
                slow.speed=0;
                timeline.arrivals=new[]{new Arrival {lane=2,type=slow,count=3,spacing=2}};
                timeline.flags=new[]{0f,4f};
                copy.schedule=timeline;
                round=new Battle(copy);
                Steps(245);
                Assert.AreEqual(3,round.enemies.Count);
                Assert.AreEqual(2,round.FlagsPassed);
                Assert.AreEqual(1,round.Progress);
                Assert.AreEqual(Result.Playing,round.Outcome);
                round.enemies.Clear();
                Steps(1);
                Assert.AreEqual(Result.Victory,round.Outcome);
            }
            finally
            {
                Object.DestroyImmediate(timeline);
                Object.DestroyImmediate(copy);
                Object.DestroyImmediate(slow);
            }
        }

        [Test]
        public void FrostAndCourierSpeedResetOnHit()
        {
            round.Sow(level.plants[3],2,1);
            var courier=Add(2);
            Assert.AreEqual(1.86f,courier.type.speed);
            Steps(1);
            Assert.Greater(courier.stride,1);
            Steps(22);
            Assert.Less(courier.stride,.6f);
            Assert.Greater(courier.frost,0);
            round.plants.Clear();
            Steps(191);
            Assert.AreEqual(1,courier.stride);
        }

        [TestCase(4,10f)]
        [TestCase(5,7.23f)]
        public void AreaDamageNeverCrossesALane(int plant,float z)
        {
            Assert.True(round.Sow(level.plants[plant],2,1));
            var a=Add(0,2,z);
            var b=Add(0,2,z+.8f);
            var far=Add(0,2,z+5.9f);
            var beside=Add(0,1,z);
            Steps(25);
            Assert.Less(a.hp,a.type.health);
            Assert.AreEqual(a.hp,b.hp);
            Assert.AreEqual(far.type.health,far.hp);
            Assert.AreEqual(beside.type.health,beside.hp);
        }

        [Test]
        public void TwinShotsShareOnePurchaseAndTravelSeparately()
        {
            Assert.True(round.Sow(level.plants[6],2,1));
            var unit=Add(1,2,22);
            Steps(3);
            Assert.AreEqual(1,round.shots.Count);
            Steps(20);
            Assert.AreEqual(2,round.shots.Count);
            Steps(69);
            Assert.AreEqual(90,unit.type.armor);
            Assert.AreEqual(50,unit.armor);
            Assert.AreEqual(0,round.Energy);
        }

        [Test]
        public void ApiaristBoostsOnlyNearbyAlliesAndPotterHitsTwoRows()
        {
            var a=Add(3);
            var b=Add(0,2,11);
            var c=Add(0,1);
            var far=Add(0,2,17);
            Steps(1);
            Assert.Greater(b.stride,1);
            Assert.AreEqual(1,c.stride);
            Assert.AreEqual(1,far.stride);
            round.enemies.Remove(a);
            Steps(1);
            Assert.AreEqual(1,b.stride);
            var guard=level.plants[2];
            Assert.True(round.Sow(guard,2,0));
            Assert.True(round.Sow(guard,2,1));
            var tank=Add(4,2,6.53f);
            Steps(1);
            Assert.IsTrue(tank.biting);
            Assert.AreEqual(guard.health-tank.type.bite,round.grid[2,1].hp);
            Assert.AreEqual(guard.health-tank.type.splash,round.grid[2,0].hp);
        }

        [Test]
        public void ProgressIsSavedOnceAndLastPrizeIsUsableOnReplay()
        {
            string key="Daybreak.Tests."+System.Guid.NewGuid().ToString();
            try
            {
                var p=new GardenProgress(campaign,key);
                Assert.False(p.Complete(2));
                for(int i=0;i<campaign.levels.Length;i++)
                {
                    var reward=campaign.levels[i].reward;
                    Assert.AreEqual(i%2==1,reward!=null);
                    if(reward)Assert.False(p.Has(reward));
                    Assert.True(p.Complete(i));
                    p=new GardenProgress(campaign,key);
                    Assert.True(p.Cleared(i));
                    Assert.False(p.Complete(i));
                    if(reward)Assert.True(p.Has(reward));
                }
                Assert.IsTrue(campaign.catalog.All(p.Has));
            }
            finally { PlayerPrefs.DeleteKey(key);PlayerPrefs.DeleteKey(key+".high");PlayerPrefs.Save(); }
        }
    }
}
