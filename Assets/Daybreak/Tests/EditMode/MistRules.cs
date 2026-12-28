using System.Linq;
using UnityEngine;
using UnityEditor;
using NUnit.Framework;

namespace Daybreak.Tests
{
    public sealed class MistRules
    {
        GardenCampaign campaign;
        YardLevel map;
        PlantType[] plants;
        Battle round;
        Random.State prior;

        [SetUp]
        public void Open()
        {
            prior=Random.state;
            campaign=AssetDatabase.LoadAssetAtPath<GardenCampaign>("Assets/Daybreak/Data/Campaign/FrontYard.asset");
            map=campaign.levels[39];
            plants=campaign.catalog;
            round=new Battle(map);
        }

        [TearDown]
        public void Restore()=>Random.state=prior;

        Walker Add(Trait trait,int lane,float z)
        {
            var data=campaign.enemies.Single(e=>e.trait==trait);
            var e=new Walker{lane=lane,z=z,hp=data.health,armor=data.armor,type=data,diveWait=data.firstDive};
            round.enemies.Add(e);
            return e;
        }
        void Step(int ticks=1)
        {
            for(int i=0;i<ticks;i++)round.Step(1f/60,Vector3.one*90);
        }

        [Test]
        public void TenNightPoolsWithFourClearApproachesAndTwoWaterLanes()
        {
            int count=0;
            var progress=new GardenProgress(campaign);
            for(int i=0;i<30;i++)progress.Complete(i);
            for(int i=30;i<40;i++)
            {
                var l=campaign.levels[i];
                Assert.True(l.Foggy && l.mist);
                Assert.AreEqual((6,8,0f),(l.lanes,l.cells,l.skyPeriod));
                CollectionAssert.AreEqual(new[]{2,3},l.waterLanes);
                Assert.AreEqual(i%2==1?plants[17+(i-31)/2]:null,l.reward);
                Assert.True(l.plants.All(progress.Has));
                Assert.AreEqual(8,l.plants.Distinct().Count());
                Assert.True(l.plants.Any(p=>p.IsGenerator));
                var events=l.schedule.Timeline();
                Assert.Greater(events.Length,count);
                count=events.Length;
                Assert.LessOrEqual(events.Select(a=>a.type).Distinct().Count(),8);
                Assert.That(events.First().delay,Is.InRange(24,30));
                Assert.That(l.schedule.flags.Length,Is.InRange(3,4));
                float last=0;
                foreach(float flag in l.schedule.flags)
                {
                    Assert.That(events.Count(a=>a.delay==flag),Is.GreaterThanOrEqualTo(4));
                    Assert.True(events.Any(a=>a.delay>last+6 && a.delay<flag &&
                        events.Count(v=>v.delay==a.delay)==1));
                    last=flag;
                }
                Assert.True(events.All(a=>a.lane>=0 && a.lane<6 &&
                    (a.type.trait is not (Trait.Bobber or Trait.Diver) || l.IsWater(a.lane))));
                var b=new Battle(l);
                var retry=new Battle(l,b.LaneOrder);
                for(int lane=0;lane<6;lane++)
                {
                    Assert.AreNotEqual(b.LaneOrder[lane],retry.LaneOrder[lane]);
                    Assert.AreEqual(l.IsWater(lane),l.IsWater(retry.LaneOrder[lane]));
                }
                progress.Complete(i);
            }
            Assert.True(plants.Take(22).All(progress.Has));
            Assert.False(progress.Has(plants[22]));
        }

        [Test]
        public void LegacySaveRetainsAllThirtyRewardsAndDoesNotWrap()
        {
            string key="Mist-"+System.Guid.NewGuid().ToString();
            try
            {
                PlayerPrefs.SetInt(key,(1<<30)-1);
                var profile=new GardenProgress(campaign,key);
                Assert.AreEqual(30,profile.Current);
                Assert.True(profile.Has(plants[16]));
                for(int i=30;i<40;i++)
                {
                    Assert.False(profile.Cleared(i));
                    Assert.True(profile.Complete(i));
                    profile=new GardenProgress(campaign,key);
                    for(int j=0;j<40;j++)Assert.AreEqual(j<=i,profile.Cleared(j));
                }
                Assert.True(profile.Has(plants[21]));
            }
            finally { PlayerPrefs.DeleteKey(key);PlayerPrefs.DeleteKey(key+".high");PlayerPrefs.Save(); }
        }

        [Test]
        public void BankIsIndependentOfShootingAndNeverUncoversSpawns()
        {
            var e=Add(Trait.Gardener,1,map.Z(2));
            Assert.AreEqual(1,round.Visibility(e));
            e.z=map.Z(3);
            Assert.AreEqual(.5f,round.Visibility(e),.001f);
            e.z=map.Z(5);
            Assert.Zero(round.Visibility(e));
            Assert.True(round.Sow(plants[17],1,1));
            var other=Add(Trait.Gardener,1,e.z+2);
            Step(73);
            Assert.Less(e.hp,e.type.health);
            Assert.Greater(e.dew,0);
            Assert.AreEqual(1,round.Visibility(e));
            Assert.Zero(round.Visibility(other));
            other.crossing=true;
            other.sonar=2;
            Assert.Zero(round.Visibility(other));
            round.Dig(1,1);
            e.trapped=7;
            Step(312);
            Assert.Zero(round.Visibility(e));
        }

        [Test]
        public void BeaconAndWindClearThreeLanesButOnlyOneIsPushed()
        {
            Assert.True(round.Sow(plants[16],1,1));
            for(int i=0;i<6;i++)Assert.AreEqual(i<=2,round.ClearAt(i,15));
            Assert.False(round.ClearAt(1,21));
            Assert.True(round.Dig(1,1));
            var on=Add(Trait.Gardener,4,14);
            var side=Add(Trait.Gardener,3,14);
            Assert.True(round.Sow(plants[19],4,1));
            Step();
            for(int i=0;i<6;i++)Assert.AreEqual(i>=3,round.ClearAt(i,15));
            Assert.Greater(on.z,15);
            Assert.Less(side.z,14);
            Step(365);
            Assert.False(round.ClearAt(4,15));
            Assert.True(round.Sow(plants[19],0,0));
            Step();
            for(int i=0;i<6;i++)Assert.AreEqual(i<2,round.ClearAt(i,15));
        }

        [Test]
        public void KettleCoversOneFollowerUntilDispersed()
        {
            var brewer=Add(Trait.Brewer,1,map.MistEdge-.2f);
            var first=Add(Trait.Gardener,1,12.1f);
            var next=Add(Trait.Gardener,1,12.6f);
            Step(93);
            Assert.True(brewer.vented && brewer.cloud>0);
            Assert.True(round.InCloud(brewer));
            Assert.True(round.InCloud(first));
            Assert.False(round.InCloud(next));
            Assert.Zero(round.Visibility(first));
            first.dew=1;
            Assert.AreEqual(1,round.Visibility(first));
            Assert.Zero(round.Visibility(brewer));
            Assert.True(round.Sow(plants[16],0,1));
            Assert.AreEqual(1,round.Visibility(brewer));
            Step(230);
            Assert.Zero(brewer.cloud);
        }

        [TestCase(0f,false)]
        [TestCase(1f,true)]
        public void NutCanBounceOnceOnlyOnTheOriginalLane(float chance,bool bounce)
        {
            var nut=Object.Instantiate(plants[20]);
            try
            {
                nut.bounceChance=chance;
                Assert.True(round.Sow(nut,1,1));
                var a=Add(Trait.Gardener,1,11);
                var b=Add(Trait.Gardener,1,13);
                var c=Add(Trait.Gardener,1,15);
                var side=Add(Trait.Gardener,2,12);
                Step(25);
                Assert.AreSame(a,round.shots.Single().target);
                Step(86);
                Assert.AreEqual(nut.damage,a.type.health-a.hp);
                Assert.AreEqual(bounce?nut.damage:0,b.type.health-b.hp);
                Assert.AreEqual(c.type.health,c.hp);
                Assert.AreEqual(side.type.health,side.hp);
                Assert.IsEmpty(round.shots);
            }
            finally {Object.DestroyImmediate(nut);}
        }

        [Test]
        public void RootpotAbsorbsTheNextBiteAfterTheTopIsLost()
        {
            Assert.False(round.Sow(plants[21],2,0));
            Assert.True(round.Sow(plants[21],1,0));
            var pot=round.grid[1,0];
            Assert.False(round.Sow(plants[21],1,0));
            Assert.True(round.Sow(plants[0],1,0));
            var top=round.grid[1,0];
            Assert.AreEqual(.444f,round.SupportHeight(top));
            top.hp=1;
            Add(Trait.Gardener,1,3);
            Step();
            Assert.AreSame(pot,round.grid[1,0]);
            Assert.AreEqual(pot.type.health,pot.hp);
            Step(60);
            Assert.Less(pot.hp,pot.type.health);
            int balance=round.Energy;
            Assert.True(round.Dig(1,0));
            Assert.AreEqual(balance,round.Energy);
            Assert.IsNull(round.grid[1,0]);
        }

        [Test]
        public void SwimmerDashesToTheFirstPlantAndOnlyTheFirstBiteIsBoosted()
        {
            Assert.True(round.Sow(plants[11],2,1));
            Assert.True(round.Sow(plants[11],2,2));
            var e=Add(Trait.Bobber,2,12);
            Step(10);
            Assert.Greater(e.charge,0);
            Assert.AreEqual(12,e.z);
            Step(152);
            Assert.True(e.rushed && e.biting);
            Assert.AreEqual(110,round.grid[2,1].hp);
            Assert.AreEqual(110-e.type.bite-e.type.splash,round.grid[2,2].hp);
            Step(55);
            Assert.AreEqual(110-2*e.type.bite-e.type.splash,round.grid[2,2].hp);
        }

        [Test]
        public void RushAndBiteUseTheSameBoundaryInEveryPoolCell()
        {
            for(int row=0;row<map.cells;row++)
            {
                round=new Battle(map);
                Assert.True(round.Sow(plants[11],2,row));
                var e=Add(Trait.Bobber,2,Mathf.Min(map.PoolEnd,map.Z(row)+2));
                e.rushed=e.rushReady=true;
                Step(24);
                Assert.True(e.biting,$"Cell {row+1}");
                Assert.False(e.rushReady);
                Assert.AreEqual(110-e.type.bite-e.type.splash,round.grid[2,row].hp);
            }
        }

        [TestCase(18)]
        [TestCase(13)]
        public void PulseOrBubbleInterruptsPreparation(int plant)
        {
            Assert.True(round.Sow(plants[11],2,1));
            var e=Add(Trait.Bobber,2,12);
            var diver=Add(Trait.Diver,3,15);
            diver.diving=3;
            Step(10);
            Assert.Greater(e.charge,0);
            Assert.True(round.Sow(plants[plant],plant==18?3:2,2));
            Step(38);
            Assert.True(e.rushed && !e.rushReady);
            Assert.Zero(e.charge);
            if(plant==18)
            {
                Assert.Greater(diver.sonar,0);
                Assert.Greater(e.sonar,0);
                Assert.Greater(diver.diving,0);
                Assert.AreEqual(1,round.Visibility(diver));
            }
            else Assert.Greater(e.trapped,0);
        }

        [Test]
        public void MusicCoversNineCellsWithoutRepairingArmourOrHealingTheOrganist()
        {
            var musician=Add(Trait.Organist,1,15);
            musician.hp=80;
            var near=Add(Trait.Armour,0,15-map.spacing);
            var behind=Add(Trait.Gardener,2,15+map.spacing);
            var remote=Add(Trait.Gardener,3,15);
            var far=Add(Trait.Gardener,1,15-2*map.spacing);
            near.armor=12;
            near.hp=behind.hp=remote.hp=far.hp=20;
            foreach(var e in new[]{near,behind,remote,far})e.trapped=2;
            Step(30);
            Assert.Greater(musician.music,0);
            Assert.AreEqual(15,musician.z);
            Step(44);
            Assert.AreEqual(80,musician.hp);
            Assert.AreEqual(12,near.armor);
            Assert.AreEqual(20+musician.type.healing,near.hp);
            Assert.AreEqual(near.hp,behind.hp);
            Assert.AreEqual(20,remote.hp);
            Assert.AreEqual(20,far.hp);
        }
    }
}
