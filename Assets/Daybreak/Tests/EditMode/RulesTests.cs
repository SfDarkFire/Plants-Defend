using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using System.Linq;

namespace Daybreak.Tests
{
    public class RulesTests
    {
        YardLevel level;
        Battle round;
        PlantType generator, shooter;

        [SetUp]
        public void SetUp()
        {
            level = AssetDatabase.LoadAssetAtPath<YardLevel>("Assets/Daybreak/Data/FrontYard.asset");
            round = new Battle(level);
            generator = level.plants[0];
            shooter = level.plants[1];
        }

        [Test]
        public void FiveByEightCellsRoundTrip()
        {
            Assert.AreEqual(5, level.lanes);
            Assert.AreEqual(8, level.cells);
            for (int i = 0; i < 5; i++)
            for (int j = 0; j < 8; j++)
            {
                Assert.True(level.Cell(level.Position(i, j), out int lane, out int row));
                Assert.AreEqual((i,j), (lane,row));
            }
            Assert.False(level.Cell(Vector3.zero, out _, out _));
            Assert.False(level.Cell(level.Position(5, 0), out _, out _));
        }

        [Test]
        public void PurchaseOnlyDebitsOnceOnSuccess()
        {
            Assert.False(round.Sow(generator, -1, 0));
            Assert.True(round.Sow(generator, 0, 0));
            Assert.False(round.Sow(shooter, 0, 0));
            Assert.AreEqual(60, round.Energy);
            Assert.True(round.Sow(shooter, 4, 7));
            Assert.False(round.Sow(generator, 1, 2));
            Assert.AreEqual(0, round.Energy);
            Assert.AreEqual(2, round.plants.Count);
            Assert.AreEqual(100, level.startEnergy);
        }

        [Test]
        public void ScheduleIsOrderedAndSpawnsBeyondMist()
        {
            Assert.AreEqual(3, level.waves.Length);
            Assert.Greater(level.spawn, level.visibleFrom);
            foreach (var w in level.waves)
            {
                Assert.IsNotEmpty(w.arrivals);
                CollectionAssert.IsOrdered(w.arrivals.Select(a => a.delay).ToArray());
                foreach (var a in w.arrivals)
                {
                    Assert.That(a.lane, Is.InRange(0, 4));
                    Assert.NotNull(a.type.prefab);
                }
            }
            CollectionAssert.AreEquivalent(new[]{0,1,2,3,4},
                level.waves[2].arrivals.Select(a => a.lane).Distinct().ToArray());
            round.Sow(shooter, 2, 0);
            for (int i=0; i<615; i++) round.Step(1f/60, Vector3.zero);
            Assert.AreEqual(1, round.enemies.Count);
            Assert.IsEmpty(round.shots);
            Assert.AreEqual(Result.Playing, round.Outcome);
        }

        [Test]
        public void ArmoredWalkerAbsorbsFirstHit()
        {
            var heavy = level.waves[1].arrivals.First(a => a.type.armor > 0).type;
            var e = new Walker { lane=0, type=heavy, hp=heavy.health, armor=heavy.armor, z=5 };
            round.enemies.Add(e);
            round.Sow(shooter, 0, 0);
            for (int i=0; i<20; i++) round.Step(1f/60, Vector3.zero);
            Assert.AreEqual(heavy.armor - shooter.damage, e.armor);
            Assert.AreEqual(heavy.health, e.hp);
        }

        [Test]
        public void NoPlantDefenseEventuallyLosesAndStaysLost()
        {
            for (int i=0; i<12000; i++) round.Step(1f/60, Vector3.zero);
            Assert.AreEqual(Result.Defeat, round.Outcome);
            Assert.IsTrue(round.spent[round.LostLane]);
            var t = round.TimeInWave;
            round.Step(1f/60, Vector3.zero);
            Assert.AreEqual(t, round.TimeInWave);
        }

        [Test]
        public void NormalIncomeCanWinWithOnlyPlantedDefenders()
        {
            round.Sow(generator, 2, 0);
            round.Sow(shooter, 2, 1);
            // Standing between two adjacent generators collects their normal drops.
            Vector3 collect = level.Position(2,0) + new Vector3(1.4f,0,.4f);
            int next=0;
            int[] order={1,3,0,4};
            for (int i=0; i<10800 && round.Outcome==Result.Playing; i++)
            {
                round.Step(1f/60, collect);
                if (round.grid[3,0]==null) round.Sow(generator,3,0);
                else if (next<order.Length && round.Sow(shooter,order[next],1)) next++;
            }
            Assert.AreEqual(4, next);
            Assert.AreEqual(Result.Victory, round.Outcome);
            Assert.AreEqual(24, round.Kills);
            Assert.IsEmpty(round.enemies);
            Assert.AreEqual(2, round.WaveIndex);
        }
    }
}
