using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEditor;

namespace Daybreak.Tests
{
    public sealed class MoonRoofRules
    {
        GardenCampaign campaign;
        Battle round;
        PlantType[] plants;
        Random.State rng;

        [SetUp]
        public void Setup()
        {
            rng=Random.state;
            campaign=AssetDatabase.LoadAssetAtPath<GardenCampaign>("Assets/Daybreak/Data/Campaign/FrontYard.asset");
            plants=campaign.catalog;
            round=new Battle(campaign.levels[50]);
        }
        [TearDown]
        public void Close()=>Random.state=rng;

        void Advance(float seconds)
        {
            for(int i=0;i<Mathf.RoundToInt(seconds*60);i++)round.Step(1f/60,Vector3.one*99);
        }

        Walker Add(int type,int lane,float z)
        {
            var enemy=campaign.enemies[type];
            var w=new Walker{lane=lane,z=z,type=enemy,hp=enemy.health,armor=enemy.armor};
            round.enemies.Add(w);
            return w;
        }

        [Test]
        public void FifteenPotsAreFreeAndNoSkyDrops()
        {
            for(int i=50;i<60;i++)
            {
                var l=campaign.levels[i];
                round=new Battle(l);
                Assert.IsTrue(l.night && l.roof);
                Assert.AreEqual(0,l.skyPeriod);
                Assert.AreEqual((5,10,15,l.startEnergy),(l.lanes,l.cells,round.plants.Count,round.Energy));
                Assert.True(round.plants.All(p=>p.row<3 && p.type==plants[21] && p==round.grid[p.lane,p.row]));
                Assert.AreEqual(i%2==1?plants[27+(i-51)/2]:null,l.reward);
                Assert.AreEqual(i==59,l.finale!=null);
                Assert.AreEqual(i==59,l.schedule.arrivals.Length==0);
                Assert.IsTrue(round.Sow(plants[27],2,0));
                Assert.True(round.Dig(2,0));
                Assert.AreSame(plants[21],round.grid[2,0].type);
                Assert.AreEqual(l.startEnergy-plants[27].price,round.Energy);
                Advance(9);
                Assert.IsEmpty(round.drops);
                Assert.IsEmpty(round.enemies);
                Assert.AreEqual(Result.Playing,round.Outcome);
            }
        }

        [Test]
        public void StarStoresOnlyOneDoubleShot()
        {
            round.Sow(plants[27],0,1);
            Advance(10);
            Assert.True(round.grid[0,1].charged);
            var target=Add(16,0,20);
            int total=target.hp+target.armor;
            Advance(2.4f);
            Assert.AreEqual(total-92,target.hp+target.armor);
            Advance(2.8f);
            Assert.AreEqual(total-138,target.hp+target.armor);
        }

        [Test]
        public void ConeBypassesArmourAndLungwortCountsOnlyOwnLane()
        {
            round.Sow(plants[31],0,0);
            round.Sow(plants[28],0,6);
            float z=round.level.Z(6)+1;
            for(int i=0;i<3;i++)Add(1,0,z);
            Add(16,1,z+2);
            var safe=Add(1,2,z);
            Advance(2);
            Assert.AreEqual(4,round.Kills);
            Assert.AreSame(safe,round.enemies.Single());
            Assert.IsNull(round.grid[0,6]);
            Assert.AreEqual(20,round.drops.Single().value);
            Assert.AreSame(plants[31].projectile,round.drops.Single().nectar);
            Advance(11);
            Assert.IsEmpty(round.drops);
        }

        [Test]
        public void FruitDamagesDiagonalsButDoesNotDoubleHitCentre()
        {
            Assert.True(round.Sow(plants[29],2,1));
            var a=Add(16,2,18);
            var b=Add(16,3,20.45f);
            var c=Add(16,4,18);
            Advance(2.3f);
            Assert.AreEqual(180,a.type.health-a.hp);
            Assert.AreEqual(70,b.type.health-b.hp);
            Assert.AreEqual(c.type.health,c.hp);
        }

        [Test]
        public void SignalCrossesAllLanesAndPlatesAreLimited()
        {
            var signal=Add(18,4,30);
            var smith=Add(17,0,32);
            var targets=Enumerable.Range(0,4).Select(i=>Add(1,0,31-i*.15f)).ToArray();
            Advance(1.1f);
            Assert.AreEqual(1,smith.plates);
            Assert.AreEqual(smith.type.tileHealth,targets[0].addedArmor);
            Assert.True(targets.All(t=>Mathf.Abs(t.stride-1.3f)<.01f));
            Assert.AreEqual(0,signal.stride);
            Advance(4.1f);
            Assert.True(targets.All(t=>t.stride==1));
        }

        [Test]
        public void CarLocksThreeSecondsEarlyAndOnlyOrthogonalNeighboursSurvive()
        {
            round=new Battle(campaign.levels[59]);
            Advance(13.45f);
            Assert.AreEqual(0,round.Sent);
            Advance(.32f);
            Assert.AreEqual(1,round.Sent);
            Assert.False(round.enemies.Single().crossing);
            for(int i=0;i<60*60 && !(round.Warning is >0 and <=3);i++)Advance(1f/60);
            Assert.Greater(round.Warning,2.96f);
            int x=round.CargoLane,y=round.CargoRow;
            Assert.IsTrue(round.Sow(plants[30],x,y));
            Assert.IsTrue(round.Sow(plants[27],x+1,y));
            Assert.IsTrue(round.Sow(plants[27],x,y+1));
            Assert.IsTrue(round.Sow(plants[27],x+1,y+1));
            Advance(3.1f);
            Assert.AreEqual((x,y),(round.CargoLane,round.CargoRow));
            Assert.IsNull(round.grid[x,y]);
            Assert.IsNull(round.grid[x+1,y+1]);
            Assert.AreSame(plants[27],round.grid[x+1,y].type);
            Assert.AreSame(plants[27],round.grid[x,y+1].type);
        }

        [Test]
        public void BlockerBehindThePlantCancelsTheBossHitInFlight()
        {
            round=new Battle(campaign.levels[59]);
            int hp=round.BossHP;
            round.Sow(plants[29],2,6);
            round.Sow(plants[29],3,6);
            Advance(.86f);
            Assert.AreEqual(2,round.shots.Count(p=>p.boss));
            Add(1,2,10);
            Advance(2);
            Assert.AreEqual(hp-180,round.BossHP);
            Advance(5);
            Assert.IsFalse(round.shots.Any(p=>p.lane==2 && p.boss));
        }
    }
}
