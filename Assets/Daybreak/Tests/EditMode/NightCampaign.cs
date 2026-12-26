using System.Linq;
using UnityEngine;
using UnityEditor;
using NUnit.Framework;

namespace Daybreak.Tests
{
    public sealed class NightCampaign
    {
        GardenCampaign campaign;
        YardLevel level;
        Battle round;
        PlantType[] plants;
        [SetUp]
        public void Open()
        {
            campaign=AssetDatabase.LoadAssetAtPath<GardenCampaign>("Assets/Daybreak/Data/Campaign/FrontYard.asset");
            level=Object.Instantiate(campaign.levels[10]);
            plants=campaign.catalog;
            round=new Battle(level);
        }
        [TearDown]
        public void Close()=>Object.DestroyImmediate(level);

        Walker Spawn(Trait trait,float z,int lane=2)
        {
            var kind=campaign.enemies.Single(e=>e.trait==trait);
            var e=new Walker{lane=lane,z=z,type=kind,hp=kind.health,armor=kind.armor};
            round.enemies.Add(e);
            return e;
        }

        void Step(int ticks=1)
        {
            for(int i=0;i<ticks;i++) round.Step(1f/60,Vector3.one*100);
        }

        [Test]
        public void TenNightsIntroduceDistinctFormationsAndRewards()
        {
            Assert.AreEqual(17,plants.Distinct().Count());
            Assert.True(plants.All(p=>p.portrait && p.prefab));
            Assert.True(campaign.enemies.All(e=>e.portrait && e.prefab));
            int previous=0;
            for(int i=10;i<20;i++)
            {
                var l=campaign.levels[i];
                Assert.True(l.night);
                Assert.Zero(l.skyPeriod);
                Assert.AreEqual((5,8),(l.lanes,l.cells));
                Assert.AreEqual(i%2==1 ? plants[7+(i-11)/2] : null,l.reward);
                var timeline=l.schedule.Timeline();
                Assert.Greater(timeline.Length,previous);
                previous=timeline.Length;
                Assert.GreaterOrEqual(timeline[0].delay,20);
                Assert.AreEqual(5,timeline.Select(a=>a.lane).Distinct().Count());
                Assert.That(l.schedule.flags.Length,Is.InRange(2,4));
                float prior=0;
                foreach(float flag in l.schedule.flags)
                {
                    Assert.GreaterOrEqual(timeline.Count(a=>a.delay==flag),3);
                    Assert.True(timeline.Any(a=>a.delay>prior+6 && a.delay<flag &&
                        timeline.Count(b=>b.delay==a.delay)==1));
                    prior=flag;
                }
            }
        }

        [Test]
        public void LampAbsorbsExactlyOneSporeEvenInABurst()
        {
            Assert.True(round.Sow(plants[8],2,0));
            var lamp=Spawn(Trait.Lamp,6);
            var other=Spawn(Trait.Gardener,6,1);
            Step(15);
            Assert.True(lamp.extinguished);
            Assert.AreEqual(lamp.type.health,lamp.hp);
            Step(26);
            Assert.AreEqual(lamp.type.health-2*plants[8].damage,lamp.hp);
            Assert.AreEqual(other.type.health,other.hp);
            Assert.IsEmpty(round.shots);
        }

        [Test]
        public void SporesExpireAtShortRangeAndDoNotLaunchAfterDigging()
        {
            round.Sow(plants[8],2,0);
            var far=Spawn(Trait.Gardener,18);
            Step(35);
            Assert.IsEmpty(round.shots);
            Spawn(Trait.Gardener,8);
            Step();
            Assert.AreEqual(1,round.shots.Count);
            Assert.True(round.Dig(2,0));
            round.enemies.RemoveAt(1);
            Step(60);
            Assert.IsEmpty(round.shots);
            Assert.AreEqual(far.type.health,far.hp);
        }

        [Test]
        public void InkBoostsLaterHitsAndWearsOff()
        {
            round.Sow(plants[9],2,1);
            var e=Spawn(Trait.Potter,14);
            Step(40);
            Assert.Greater(e.mark,0);
            Assert.AreEqual(e.type.armor-plants[9].damage,e.armor);
            round.Dig(2,1);
            round.Sow(plants[1],2,1);
            Step(40);
            Assert.AreEqual(e.type.armor-plants[9].damage-30,e.armor);
            round.Dig(2,1);
            Step(300);
            Assert.Zero(e.mark);
        }

        [Test]
        public void ShieldBlocksTriggerAndReopensBeforeRecharge()
        {
            round.Sow(plants[10],2,0);
            var shield=round.grid[2,0];
            var e=Spawn(Trait.Gardener,3.8f);
            Step(175);
            Assert.AreEqual(shield.type.health,shield.hp);
            Assert.Greater(shield.shield,0);
            Step(65);
            Assert.AreEqual(shield.type.health-e.type.bite,shield.hp);
            Step(350);
            Assert.Greater(shield.shield,0);
        }

        [Test]
        public void PillowBreakTriggersASingleShortSprint()
        {
            var e=Spawn(Trait.Sleeper,19);
            round.Sow(plants[1],2,1);
            Step(260);
            Assert.Greater(e.armor,0);
            Step(35);
            Assert.Zero(e.armor);
            Assert.Greater(e.dash,0);
            Assert.AreEqual(e.type.boost,e.stride);
            round.Dig(2,1);
            Step(140);
            Assert.Zero(e.dash);
            Assert.AreEqual(1,e.stride);
        }

        [Test]
        public void BellOnlyInterruptsClosestShooterOnItsLane()
        {
            Assert.True(round.Sow(plants[1],2,0));
            Assert.True(round.Sow(plants[8],2,1));
            Assert.True(round.Sow(plants[8],3,1));
            var bell=Spawn(Trait.Bell,9);
            Step(15);
            Assert.Greater(bell.windup,0);
            var near=round.grid[2,1];
            Assert.Zero(near.silenced);
            near.timer=.18f;
            Step(18);
            Assert.Greater(near.silenced,0);
            Assert.Zero(near.remaining);
            Assert.Zero(round.grid[2,0].silenced);
            Assert.Zero(round.grid[3,1].silenced);
            float timer=near.timer;
            Step(40);
            Assert.AreEqual(timer,near.timer);
            Step(121);
            Assert.Zero(near.silenced);
        }

        [Test]
        public void FloatingSupportAllowsOnePlantAndIsExposedAfterRemoval()
        {
            Assert.False(round.Sow(plants[11],0,1));
            level.waterLanes=new[]{2};
            Assert.False(round.Sow(plants[1],2,1));
            Assert.True(round.Sow(plants[11],2,1));
            var pad=round.grid[2,1];
            Assert.False(round.Sow(plants[11],2,1));
            Assert.True(round.Sow(plants[1],2,1));
            var plant=round.grid[2,1];
            Assert.True(round.OnPad(plant));
            Spawn(Trait.Gardener,6);
            Step(4);
            Assert.Less(plant.hp,plant.type.health);
            Assert.AreEqual(pad.type.health,pad.hp);
            Assert.True(round.Dig(2,1));
            Assert.AreSame(pad,round.grid[2,1]);
            Assert.True(round.Dig(2,1));
            Assert.IsEmpty(round.plants);
        }
    }
}
