using System.Linq;
using UnityEngine;
using UnityEditor;
using NUnit.Framework;

namespace Daybreak.Tests
{
    public sealed class PoolRules
    {
        GardenCampaign campaign;
        YardLevel level;
        Battle round;
        PlantType[] plants;
        Random.State random;

        [SetUp]
        public void Setup()
        {
            random=Random.state;
            campaign=AssetDatabase.LoadAssetAtPath<GardenCampaign>("Assets/Daybreak/Data/Campaign/FrontYard.asset");
            level=campaign.levels[29];
            plants=campaign.catalog;
            round=new Battle(level);
        }

        [TearDown]
        public void RestoreRandom() => Random.state=random;

        Walker Add(Trait trait,float z,int lane=2)
        {
            var type=campaign.enemies.Single(e=>e.trait==trait);
            var e=new Walker{type=type,lane=lane,z=z,hp=type.health,nets=type.catches,diveWait=type.firstDive};
            round.enemies.Add(e);
            return e;
        }

        void Step(int ticks)
        {
            for(int i=0;i<ticks;i++) round.Step(1f/60,Vector3.one*99);
        }

        [Test]
        public void TenPoolsUseTwoWaterLanesAndKeepTerrainOnRetry()
        {
            int prior=0;
            for(int i=20;i<30;i++)
            {
                var l=campaign.levels[i];
                Assert.True(l.backyard && !l.night && l.skyPeriod>0);
                Assert.AreEqual((6,8),(l.lanes,l.cells));
                CollectionAssert.AreEqual(new[]{2,3},l.waterLanes);
                Assert.AreEqual(i%2==1?plants[12+(i-21)/2]:null,l.reward);
                var timeline=l.schedule.Timeline();
                Assert.Greater(timeline.Length,prior);
                prior=timeline.Length;
                Assert.That(timeline[0].delay,Is.InRange(24,26));
                Assert.AreEqual(6,timeline.Select(a=>a.lane).Distinct().Count());
                Assert.True(timeline.All(a=>a.lane>=0 && a.lane<6 && (a.type.trait!=Trait.Diver || l.IsWater(a.lane))));
                Assert.That(l.schedule.flags.Length,Is.InRange(3,4));
                float last=0;
                foreach(float flag in l.schedule.flags)
                {
                    Assert.GreaterOrEqual(timeline.Count(a=>a.delay==flag),4);
                    Assert.True(timeline.Any(a=>a.delay>last+6 && a.delay<flag &&
                        timeline.Count(b=>b.delay==a.delay)==1));
                    last=flag;
                }
                var play=new Battle(l);
                for(int attempt=0;attempt<12;attempt++)
                {
                    var retry=new Battle(l,play.LaneOrder);
                    CollectionAssert.AreEquivalent(Enumerable.Range(0,6),retry.LaneOrder);
                    for(int j=0;j<6;j++)
                    {
                        Assert.AreNotEqual(play.LaneOrder[j],retry.LaneOrder[j]);
                        Assert.AreEqual(l.IsWater(j),l.IsWater(retry.LaneOrder[j]));
                    }
                    play=retry;
                }
                CollectionAssert.AreEqual(timeline,l.schedule.Timeline());
            }
        }

        [Test]
        public void PadSupportsOnePlantAndEachLayerDigsWithoutRefund()
        {
            Assert.False(round.Sow(plants[1],2,0));
            foreach(int i in new[]{11,12,13}) Assert.False(round.Sow(plants[i],0,0));
            Assert.True(round.Sow(plants[11],2,0));
            var pad=round.grid[2,0];
            Assert.False(round.Sow(plants[12],2,0));
            Assert.True(round.Sow(plants[1],2,0));
            Assert.True(round.OnPad(round.grid[2,0]));
            Assert.False(round.Sow(plants[0],2,0));
            Assert.True(round.Dig(2,0));
            Assert.AreSame(pad,round.grid[2,0]);
            Assert.True(round.Dig(2,0));
            Assert.IsEmpty(round.plants);
            Assert.AreEqual(level.startEnergy-plants[1].price-plants[11].price,round.Energy);
            Assert.True(round.Sow(plants[12],2,0));
            Assert.False(round.Sow(plants[11],2,0));
        }

        [Test]
        public void ClimbIsProtectedAndLandsOnTheSameLane()
        {
            var lane=round.NextLane;
            if(level.IsWater(lane))Assert.True(round.Sow(plants[11],lane,0));
            Assert.True(round.Sow(plants[1],lane,0));
            Step(24*60+2);
            var e=round.enemies.Single();
            Assert.True(e.crossing && e.z>FenceRoute.FenceZ);
            Step(260);
            Assert.AreEqual(FenceRoute.Height,FenceRoute.Position(0,e.age).y,.001f);
            Step(256);
            Assert.True(e.crossing && e.z<FenceRoute.FenceZ);
            Assert.IsEmpty(round.shots);
            Step(30);
            Assert.False(e.crossing);
            Assert.AreEqual(lane,e.lane);
            Assert.LessOrEqual(e.z,level.visibleFrom);
            Assert.AreEqual(1,round.shots.Count);
        }

        [Test]
        public void ArrowPiercesOnceOnItsOwnLane()
        {
            Assert.True(round.Sow(plants[12],2,0));
            var a=Add(Trait.Gardener,6);
            var b=Add(Trait.Gardener,8);
            var c=Add(Trait.Gardener,10);
            var d=Add(Trait.Gardener,5,3);
            Step(40);
            Assert.AreEqual(34,a.type.health-a.hp);
            Assert.AreEqual(21,b.type.health-b.hp);
            Assert.AreEqual(c.type.health,c.hp);
            Assert.AreEqual(d.type.health,d.hp);
            Assert.IsEmpty(round.shots);
        }

        [Test]
        public void BubbleRaisesAnUnlitDiverAndHoldsHimInPlace()
        {
            var e=Add(Trait.Diver,16);
            Step(120);
            Assert.AreEqual(1,e.depth);
            Assert.True(round.Sow(plants[12],2,0));
            Step(6);
            Assert.IsEmpty(round.shots);
            Assert.True(round.Sow(plants[13],2,2));
            Step(52);
            Assert.Greater(e.trapped,0);
            float z=e.z;
            Step(60);
            Assert.Zero(e.depth);
            Assert.AreEqual(z,e.z);
            Assert.AreEqual(46,e.type.health-e.hp);
            Step(54);
            Assert.Less(e.z,z);
        }

        [Test]
        public void BeaconRevealsOnlyTheForwardAreaUntilDug()
        {
            var a=Add(Trait.Diver,16);
            var b=Add(Trait.Diver,16,3);
            var c=Add(Trait.Diver,7);
            Assert.True(round.Sow(plants[16],1,2));
            Step(120);
            Assert.True(a.lit && !b.lit && !c.lit);
            Assert.True(round.Sow(plants[12],2,3));
            Step(20);
            Assert.Less(a.hp,a.type.health);
            round.Dig(1,2);
            Step(1);
            Assert.False(a.lit);
        }

        [Test]
        public void DiverSurfacesBeforeBitingAndEatsUpperLayerFirst()
        {
            var e=Add(Trait.Diver,16);
            Step(120);
            Assert.AreEqual(1,e.depth);
            Assert.True(round.Sow(plants[11],2,3));
            var pad=round.grid[2,3];
            Assert.True(round.Sow(plants[0],2,3));
            var top=round.grid[2,3];
            top.hp=1;
            e.z=top.z+.2f;
            Step(30);
            Assert.Greater(e.depth,0);
            Assert.False(e.biting);
            Assert.AreSame(top,round.grid[2,3]);
            Step(18);
            Assert.Zero(e.depth);
            Assert.True(e.biting);
            Assert.AreSame(pad,round.grid[2,3]);
            Assert.AreEqual(pad.type.health,pad.hp);
        }

        [Test]
        public void StrokesAccelerateInWaterOnlyAndIgnoreThePlayer()
        {
            var wet=Add(Trait.Row,16);
            var dry=Add(Trait.Row,16,1);
            for(int i=0;i<30;i++) round.Step(1f/60,new Vector3(level.X(2),0,wet.z));
            Assert.AreEqual(16-dry.type.speed*.5f,dry.z,.001f);
            Assert.AreEqual(16-wet.type.speed*wet.type.boost*.5f,wet.z,.001f);
            Step(15);
            Assert.AreEqual(1,wet.stride);
            Assert.AreEqual(2,wet.lane);
        }

        [Test]
        public void NetStopsThreeProjectilesThenTakesDamage()
        {
            var e=Add(Trait.Net,10,1);
            for(int i=1;i<=4;i++)
            {
                round.shots.Add(new Pellet{source=plants[1],lane=1,z=e.z-.5f,damage=20});
                Step(1);
                Assert.IsEmpty(round.shots);
                Assert.AreEqual(Mathf.Max(0,3-i),e.nets);
                Assert.AreEqual(i<=3?0:20,e.type.health-e.hp);
            }
        }

        [Test]
        public void LightningCanChainTwiceThroughNetsButCannotCrossALargeGap()
        {
            var a=Add(Trait.Net,7,0);
            var b=Add(Trait.Net,8,0);
            var c=Add(Trait.Net,8,0);
            var d=Add(Trait.Net,9,0);
            Assert.True(round.Sow(plants[15],0,0));
            Step(1);
            Assert.AreEqual(3,a.nets);
            Assert.AreEqual(40,a.type.health-a.hp);
            Assert.AreEqual(30,b.type.health-b.hp);
            Assert.AreEqual(22,c.type.health-c.hp);
            Assert.AreEqual(d.type.health,d.hp);
            Assert.AreEqual(3,round.links.Count);
            b.z=c.z=d.z=17;
            round.grid[0,0].timer=0;
            Step(1);
            Assert.AreEqual(30,b.type.health-b.hp);
        }

        [Test]
        public void NectarHealsOnlyMostInjuredOrthogonalNeighbourAndCapsHealth()
        {
            Assert.True(round.Sow(plants[14],1,1));
            foreach(var cell in new[]{(0,1),(0,0),(1,0)}) Assert.True(round.Sow(plants[0],cell.Item1,cell.Item2));
            var a=round.grid[0,1];
            var b=round.grid[1,0];
            var c=round.grid[0,0];
            a.hp-=45;
            b.hp-=15;
            c.hp-=55;
            Step(1);
            Assert.AreEqual(10,a.type.health-a.hp);
            Assert.AreEqual(15,b.type.health-b.hp);
            Assert.AreEqual(55,c.type.health-c.hp);
            Step(306);
            Assert.AreEqual(b.type.health,b.hp);
            Assert.AreEqual(10,a.type.health-a.hp);
        }

        [TestCase(3)]
        [TestCase(5)]
        public void EachLaneHasOnlyOneMower(int lane)
        {
            Add(Trait.Gardener,level.mowerAt,lane);
            Add(Trait.Gardener,15,lane);
            var other=Add(Trait.Gardener,10,lane-1);
            Step(1);
            Assert.True(round.spent[lane]);
            Assert.AreEqual(1,round.spent.Count(s=>s));
            Assert.AreSame(other,round.enemies.Single());
            Add(Trait.Gardener,level.home+.1f,lane);
            Step(20);
            Assert.AreEqual(Result.Defeat,round.Outcome);
            Assert.AreEqual(lane,round.LostLane);
        }
    }
}
