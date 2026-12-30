using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Daybreak.Tests
{
    public sealed class RoofRules
    {
        GardenCampaign campaign;
        YardLevel level;
        Battle b;
        PlantType[] plants;
        Random.State random;

        [SetUp]
        public void Open()
        {
            random=Random.state;
            campaign=AssetDatabase.LoadAssetAtPath<GardenCampaign>("Assets/Daybreak/Data/Campaign/FrontYard.asset");
            plants=campaign.catalog;
            level=campaign.levels[49];
            b=new Battle(level);
        }
        [TearDown] public void Reset()=>Random.state=random;

        Walker Add(Trait trait,float z,int lane=2)
        {
            var type=campaign.enemies.Single(e=>e.trait==trait);
            var e=new Walker{type=type,lane=lane,z=z,hp=type.health,armor=type.armor,tiles=trait==Trait.Roofer?3:0};
            b.enemies.Add(e);
            return e;
        }

        void Step(int ticks=1)
        {
            for(int i=0;i<ticks;i++)b.Step(1f/60,Vector3.one*80);
        }

        void Impact(Walker target,int index,int damage)
        {
            var p=plants[index];
            b.shots.Add(new Pellet{source=p,damage=damage,z=target.z,origin=target.z,lane=target.lane,
                target=p.Lobbed?target:null,flight=.01f,rise=1,aim=1,endpoint=target.z});
            Step();
        }

        [Test]
        public void RosterAwardsSchedulesAndSingleFinalBoss()
        {
            var profile=new GardenProgress(campaign);
            for(int i=0;i<40;i++)profile.Complete(i);
            int previous=0;
            for(int i=40;i<50;i++)
            {
                var l=campaign.levels[i];
                Assert.True(l.roof && !l.night && !l.backyard);
                Assert.AreEqual((5,10,10f,12f,10f),(l.lanes,l.cells,l.firstSky,l.skyPeriod,l.lifetime));
                Assert.AreEqual(8,l.plants.Distinct().Count());
                Assert.True(l.plants.All(profile.Has));
                Assert.True(l.plants.Any(p=>p.IsGenerator) && l.plants.Any(p=>p.Lobbed) && l.plants.Contains(plants[21]));
                Assert.AreEqual(i%2==1?plants[22+(i-41)/2]:null,l.reward);
                var t=l.schedule.Timeline();
                Assert.Greater(t.Length,previous);
                previous=t.Length;
                Assert.That(t.First().delay,Is.InRange(24,30));
                Assert.LessOrEqual(t.Select(a=>a.type).Distinct().Count(),8);
                Assert.True(t.All(a=>a.lane>=0 && a.lane<5 && a.type));
                Assert.AreEqual(i==49?1:0,t.Count(a=>a.type.trait==Trait.Stovemaker));
                var flags=l.schedule.flags;
                if(i==49)Assert.AreEqual(flags.Last(),t.Single(a=>a.type.trait==Trait.Stovemaker).delay);
                Assert.That(flags.Length,Is.InRange(3,4));
                float last=0;
                foreach(float flag in flags)
                {
                    Assert.GreaterOrEqual(t.Count(a=>a.delay==flag),3);
                    Assert.True(t.Any(a=>a.delay>last+6 && a.delay<flag && t.Count(o=>o.delay==a.delay)==1));
                    last=flag;
                }
                var round=new Battle(l);
                var restart=new Battle(l,round.LaneOrder);
                Assert.True(Enumerable.Range(0,5).All(j=>round.LaneOrder[j]!=restart.LaneOrder[j]));
                profile.Complete(i);
            }
            Assert.True(plants.Take(27).All(profile.Has));
            Assert.False(plants.Skip(27).Any(profile.Has));
        }

        [Test]
        public void BothPlantingPlanesAllowExactlyFiftyCenters()
        {
            Assert.AreEqual(-3.616f,level.Surface(0),.001f);
            Assert.AreEqual(0,level.Surface(level.Run),.001f);
            Assert.AreEqual(-3.616f,level.Surface(3*level.Run),.001f);
            for(int x=0;x<5;x++)
                for(int r=0;r<15;r++)
                {
                    var p=level.Position(x,r);
                    var ray=new Ray(p+new Vector3(.3f,1.82f,-.5f),new Vector3(-.3f,-1.82f,.5f));
                    Assert.AreEqual(r<10,level.Aim(ray,out int lane,out int row));
                    if(r<10)Assert.AreEqual((x,r),(lane,row));
                    Assert.AreEqual(r>=5 && r<10,b.Blocked(plants[1],x,r)==null);
                }
            Assert.False(level.Aim(new Ray(new Vector3(0,1.82f,20),Vector3.forward),out _,out _));
            Assert.True(b.Sow(plants[21],1,2));
            Assert.True(b.Sow(plants[1],1,2));
            int left=b.Energy;
            Assert.True(b.Dig(1,2));
            Assert.AreSame(plants[21],b.grid[1,2].type);
            Assert.True(b.Dig(1,2));
            Assert.AreEqual(left,b.Energy);
            Assert.True(b.Sow(plants[24],1,2));
            Assert.False(b.Sow(plants[11],0,6));
        }

        [Test]
        public void CatapultClearsBothCrestsWhileDirectShotWaits()
        {
            var far=Add(Trait.Roofer,level.visibleFrom);
            Assert.True(b.Sow(plants[21],2,0));
            Assert.True(b.Sow(plants[1],2,0));
            Step(2);
            Assert.IsEmpty(b.shots);
            Assert.True(b.Dig(2,0));
            Assert.True(b.Sow(plants[20],2,0));
            Step(20);
            int samples=0;
            while(b.shots.Count>0 && samples++<160)
            {
                var shot=b.shots[0];
                Assert.Greater(b.ShotHeight(shot),level.Surface(shot.z)+.37f);
                Step();
            }
            Assert.Greater(samples,90);
            Assert.AreEqual(far.type.health-plants[20].damage,far.hp);
            Assert.AreEqual(far.type.armor,far.armor);
            far.z=level.Z(2);
            b.Dig(2,0);
            b.Sow(plants[1],2,0);
            Step();
            Assert.AreEqual(plants[1],b.shots.Single().source);
        }

        [Test]
        public void RowanReacquiresBetweenThreeReleases()
        {
            Assert.True(b.Sow(plants[22],2,5));
            var a=Add(Trait.Gardener,22);
            var c=Add(Trait.Gardener,25);
            Step(26);
            Assert.AreSame(a,b.shots.Single().target);
            // Use a single-target projectile. A random hazel bounce can kill the second target.
            Impact(a,25,99);
            Step(36);
            Assert.AreEqual(2,b.shots.Count);
            Assert.True(b.shots.All(x=>x.target==c));
            Step(70);
            Assert.AreEqual(c.type.health-2*plants[22].damage,c.hp);
        }

        [Test]
        public void ResinSlowsFollowersWithoutStackingAndStopsSlide()
        {
            var a=Add(Trait.Sweep,11.5f);
            var c=Add(Trait.Gardener,11.75f);
            var other=Add(Trait.Sweep,11.5f,1);
            Step();
            Assert.True(a.sliding);
            Impact(a,23,1);
            Impact(a,23,1);
            Assert.AreEqual(1,b.patches.Count);
            Assert.False(a.sliding);
            Assert.True(other.sliding);
            Assert.AreEqual(plants[23].factor,c.stride,.001f);
            Step(310);
            Assert.IsEmpty(b.patches);
            Assert.AreEqual(1,a.stride);
            Assert.False(a.sliding);
        }

        [Test]
        public void FirstBarrierEndsTheRunAndRecoversAfterRest()
        {
            Assert.True(b.Sow(plants[24],2,2));
            var p=b.grid[2,2];
            var e=Add(Trait.Sweep,14);
            Step(205);
            Assert.True(e.biting && !e.sliding && e.braked);
            Assert.Greater(e.z,p.z);
            int hp=p.hp;
            b.enemies.Clear();
            Step(350);
            Assert.AreEqual(hp,p.hp);
            Step(90);
            Assert.Greater(p.hp,hp);
            Assert.LessOrEqual(p.hp,p.type.health);
        }

        [Test]
        public void ShieldBreaksInThreeStepsAndBurrBonusOnlyAffectsArmor()
        {
            var e=Add(Trait.Roofer,21);
            for(int i=2;i>=0;i--)
            {
                Impact(e,1,e.type.tileHealth);
                Assert.AreEqual(i,e.tiles);
                Assert.AreEqual(e.type.health,e.hp);
            }
            Impact(e,1,20);
            Assert.AreEqual(e.type.health-20,e.hp);
            var f=Add(Trait.Potter,28);
            Impact(f,25,40);
            Assert.AreEqual(f.type.armor-80,f.armor);
            Assert.AreEqual(f.type.health,f.hp);
            Impact(f,25,50);
            int hp=f.hp;
            Impact(f,25,40);
            Assert.AreEqual(hp-40,f.hp);
        }

        [Test]
        public void SeedsCoverExactlyFiveCells()
        {
            var hit=Add(Trait.Potter,level.Z(7));
            var center=Add(Trait.Potter,level.Z(7)+.4f);
            var side=Add(Trait.Potter,level.Z(7),1);
            var back=Add(Trait.Potter,level.Z(6));
            var corner=Add(Trait.Potter,level.Z(8),1);
            var far=Add(Trait.Potter,level.Z(9));
            Impact(hit,26,92);
            Assert.AreEqual(hit.type.armor-92,hit.armor);
            Assert.AreEqual(hit.armor,center.armor);
            Assert.AreEqual(hit.type.armor-46,side.armor);
            Assert.AreEqual(side.armor,back.armor);
            Assert.AreEqual(hit.type.armor,corner.armor);
            Assert.AreEqual(hit.type.armor,far.armor);
        }

        [Test]
        public void FireboxDoublesDamageOnlyWhileOpenAndStrikeNeverTransfers()
        {
            b.Sow(plants[21],2,3);
            b.Sow(plants[24],2,3);
            b.Sow(plants[24],1,3);
            var boss=Add(Trait.Stovemaker,level.Z(3)+1.4f);
            var p=b.grid[2,3];
            Impact(boss,20,10);
            Assert.AreEqual(boss.type.health-10,boss.hp);
            Step(55);
            Assert.True(boss.Open);
            Impact(boss,20,10);
            Assert.AreEqual(boss.type.health-30,boss.hp);
            Assert.AreEqual(p.type.health,p.hp);
            Step(62);
            Assert.False(boss.Open);
            Assert.AreEqual(p.type.health-boss.type.bite,p.hp);
            Assert.AreEqual(p.type.health,b.grid[1,3].hp);
            Step(132);
            Assert.True(boss.Open);
            b.Dig(2,3);
            Step(90);
            Assert.AreEqual(plants[21].health,b.grid[2,3].hp);
            boss.z=.9f;
            Step();
            Assert.True(b.spent[2]);
            Assert.IsEmpty(b.enemies);
            Add(Trait.Gardener,.03f);
            Step();
            Assert.AreEqual(Result.Defeat,b.Outcome);
        }
    }
}
