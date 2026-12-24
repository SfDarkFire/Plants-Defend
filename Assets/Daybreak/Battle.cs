using System.Collections.Generic;
using UnityEngine;

namespace Daybreak
{
    public enum Result { Playing, Victory, Defeat }

    public abstract class Actor
    {
        public int lane;
        public float z, age;
        public abstract GameObject Prefab(YardLevel level);
    }

    public sealed class Plant : Actor
    {
        public int hp, row;
        public float timer;
        public PlantType type;
        public override GameObject Prefab(YardLevel level) => type.prefab;
    }

    public sealed class Walker : Actor
    {
        public int hp, armor;
        public float cooldown, hit;
        public bool biting;
        public EnemyType type;
        public override GameObject Prefab(YardLevel level) => type.prefab;
    }

    public sealed class Pellet : Actor
    {
        public int damage;
        public override GameObject Prefab(YardLevel level) => level.shot;
    }

    public sealed class Spark : Actor
    {
        public bool falling;
        public override GameObject Prefab(YardLevel level) => level.sun;
    }

    // One instance per round. World distances are measured along +Z from the house.
    public sealed class Battle
    {
        public readonly YardLevel level;
        public readonly List<Walker> enemies = new();
        public readonly List<Plant> plants = new();
        public readonly List<Pellet> shots = new();
        public readonly List<Spark> drops = new();
        public readonly Plant[,] grid;
        public readonly bool[] spent;
        public readonly float[] mowerTime;
        public int Energy { get; private set; }
        public int WaveIndex { get; private set; }
        public int Kills { get; private set; }
        public float TimeInWave { get; private set; }
        public Result Outcome { get; private set; }
        public int LostLane { get; private set; } = -1;
        public int NextLane => arrival < Current.arrivals.Length ? Current.arrivals[arrival].lane : -1;
        Wave Current => level.waves[WaveIndex];
        int arrival, skyIndex;
        float skyTimer = 1;

        public Battle(YardLevel level)
        {
            this.level = level;
            Energy = level.startEnergy;
            grid = new Plant[level.lanes, level.cells];
            spent = new bool[level.lanes];
            mowerTime = new float[level.lanes];
            TimeInWave = -Current.preparation;
        }

        public string Blocked(PlantType kind, int lane, int row)
        {
            if (Outcome != Result.Playing || lane < 0 || lane >= level.lanes ||
                row < 0 || row >= level.cells) return "Наведите на грядку";
            if (grid[lane, row] != null) return "Клетка занята";
            if (kind.price > Energy) return "Соберите энергию";
            foreach (var e in enemies)
                if (e.lane == lane && Mathf.Abs(e.z - level.Z(row)) < .7f) return "Путь занят";
            return null;
        }

        public bool Sow(PlantType kind, int lane, int row)
        {
            if (Blocked(kind, lane, row) != null) return false;
            var p = new Plant { type = kind, hp = kind.health, lane = lane, row = row,
                z = level.Z(row), timer = kind.IsGenerator ? 3f : 0 };
            grid[lane, row] = p;
            plants.Add(p);
            Energy -= kind.price;
            return true;
        }

        public void Step(float dt, Vector3 player)
        {
            if (Outcome != Result.Playing) return;
            TimeInWave += dt;
            for (int i = 0; i < mowerTime.Length; i++)
                mowerTime[i] = Mathf.Max(0, mowerTime[i] - dt);

            while (arrival < Current.arrivals.Length && TimeInWave >= Current.arrivals[arrival].delay)
            {
                Arrival a = Current.arrivals[arrival++];
                enemies.Add(new Walker { lane = a.lane, z = level.spawn, type = a.type,
                    hp = a.type.health, armor = a.type.armor });
            }

            Produce(dt, player);
            Fire(dt);
            Advance(dt);
            if (Outcome != Result.Playing || enemies.Count != 0 || arrival < Current.arrivals.Length) return;
            if (WaveIndex + 1 == level.waves.Length) Outcome = Result.Victory;
            else
            {
                WaveIndex++;
                arrival = 0;
                TimeInWave = -Current.preparation;
            }
        }

        void Produce(float dt, Vector3 player)
        {
            if (level.skyPeriod > 0 && (skyTimer -= dt) <= 0)
            {
                skyTimer += level.skyPeriod;
                // Distribute daylight across the yard, starting near the porch.
                int lane = (level.lanes / 2 + skyIndex * 3) % level.lanes;
                int row = (skyIndex * 3) % level.cells;
                drops.Add(new Spark { lane = lane, z = level.Z(row), falling = true });
                skyIndex++;
            }
            for (int i = drops.Count - 1; i >= 0; --i)
            {
                var s = drops[i];
                s.age += dt;
                if (s.falling && s.age < 1.2f) continue;
                float dx = level.X(s.lane) - player.x, dz = s.z - player.z;
                if (dx * dx + dz * dz < level.pickupRange * level.pickupRange)
                    Energy += level.pickupValue;
                else if (s.age < 24) continue;
                drops.RemoveAt(i);
            }
        }

        Walker First(int lane, float from)
        {
            Walker first = null;
            foreach (var e in enemies)
                if (e.lane == lane && e.z >= from && e.z <= level.visibleFrom &&
                    (first == null || e.z < first.z)) first = e;
            return first;
        }

        void Fire(float dt)
        {
            foreach (var p in plants)
            {
                p.age += dt;
                if ((p.timer -= dt) > 0) continue;
                if (p.type.IsGenerator)
                    drops.Add(new Spark { lane = p.lane, z = p.z + .45f });
                else if (First(p.lane, p.z) != null)
                    shots.Add(new Pellet { lane = p.lane, z = p.z, damage = p.type.damage });
                else continue;
                p.timer = p.type.interval;
            }
            for (int i = shots.Count - 1; i >= 0; --i)
            {
                var s = shots[i];
                s.age += dt;
                Walker e = First(s.lane, s.z - .35f);
                s.z += dt * level.shotSpeed;
                if (e != null && s.z >= e.z - .35f)
                {
                    int absorbed = Mathf.Min(e.armor, s.damage);
                    e.armor -= absorbed;
                    e.hp -= s.damage - absorbed;
                    e.hit = .12f;
                    if (e.hp <= 0) { enemies.Remove(e); Kills++; }
                }
                else if (s.z <= level.visibleFrom) continue;
                shots.RemoveAt(i);
            }
        }

        void Advance(float dt)
        {
            foreach (var e in enemies)
            {
                e.age += dt;
                e.hit = Mathf.Max(0, e.hit - dt);
                e.cooldown -= dt;
                Plant target = null;
                foreach (var p in plants)
                    if (p.lane == e.lane && e.z >= p.z && e.z - p.z <= e.type.reach &&
                        (target == null || p.z > target.z)) target = p;
                e.biting = target != null;
                if (!e.biting) e.z -= dt * e.type.speed;
                else if (e.cooldown <= 0)
                {
                    target.hp -= e.type.bite;
                    e.cooldown = e.type.biteDelay;
                    if (target.hp <= 0)
                    {
                        grid[target.lane, target.row] = null;
                        plants.Remove(target);
                    }
                }
            }

            for (int lane = 0; lane < level.lanes; lane++)
            {
                if (spent[lane]) continue;
                foreach (var e in enemies)
                {
                    if (e.lane != lane || e.z > level.mowerAt) continue;
                    spent[lane] = true;
                    mowerTime[lane] = 2f;
                    break;
                }
                if (spent[lane]) Kills += enemies.RemoveAll(e => e.lane == lane);
            }
            foreach (var e in enemies)
                if (e.z <= level.home)
                {
                    LostLane = e.lane;
                    Outcome = Result.Defeat;
                    return;
                }
        }
    }
}
