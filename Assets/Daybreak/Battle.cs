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
        public float timer, echo, recoil;
        public int remaining, fallen;
        public float light;
        public bool charged;
        public float silenced, shield, gust, rest, recovery;
        public PlantType type;
        public override GameObject Prefab(YardLevel level) => type.prefab;
    }

    public sealed class Walker : Actor
    {
        public int hp, armor;
        public float cooldown, hit, frost, haste, slowFactor=1, stride=1;
        public float mark, multiplier, dash, ringDelay, ringTime, windup;
        public bool crossing,lit;
        public float dew, sonar, vent, cloud, music, charge;
        public bool vented, rushed, rushReady;
        public float trapped,diving,diveWait,depth,stroke,catchTime;
        public int nets, tiles;
        public float tileHit, hammer;
        public Plant hammerTarget;
        public bool sliding, braked, sticky;
        public bool Open => hammer>0 && hammer>=type.openAt && hammer<type.closeAt;
        public int plates, addedArmor;
        public bool plated;
        public Walker recipient;
        public float action, nextAction, accelerated, signalBoost;
        public EnemyType plating;
        public bool extinguished;
        public bool biting;
        public EnemyType type;
        public override GameObject Prefab(YardLevel level) => type.prefab;
    }

    public sealed class Pellet : Actor
    {
        public int damage;
        public PlantType source;
        public float offset;
        public float limit;
        public Walker pierced, target;
        public float flight, origin, rise, aim;
        public float endpoint, arc;
        public bool bounced, boss;
        public override GameObject Prefab(YardLevel level) => source && source.projectile ? source.projectile : level.shot;
    }

    public sealed class Spark : Actor
    {
        public GameObject nectar;
        public bool falling;
        public int value;
        public override GameObject Prefab(YardLevel level) => nectar ? nectar : level.sun;
    }

    // One instance per round. World distances are measured along +Z from the house.
    public sealed partial class Battle
    {
        public readonly YardLevel level;
        public readonly List<Walker> enemies = new();
        public readonly List<Plant> plants = new();
        public readonly List<Pellet> shots = new();
        public readonly List<Spark> drops = new();
        public readonly Plant[,] grid;
        // A pad occupies the cell until another plant is placed on top.
        readonly Plant[,] pads;
        public bool OnPad(Plant p) => pads[p.lane,p.row]!=null && pads[p.lane,p.row]!=p;
        public readonly bool[] spent;
        public readonly float[] mowerTime;
        public int Energy { get; private set; }
        public int WaveIndex { get; private set; }
        public int Kills { get; private set; }
        public float TimeInWave { get; private set; }
        public Result Outcome { get; private set; }
        public int LostLane { get; private set; } = -1;
        public IReadOnlyList<int> LaneOrder { get; }
        readonly Arrival[] timed;
        Arrival[] Queue => timed ?? level.waves[WaveIndex].arrivals;
        public SpawnDirector Spawner { get; }
        public int NextLane => Spawner?.Lane ?? (arrival < Queue.Length ? Queue[arrival].lane : -1);
        public float NextAt => Spawner?.NextAt ?? (arrival < Queue.Length ? Queue[arrival].delay : float.PositiveInfinity);
        public int Sent => level.finale ? Deployed : Spawner?.Sent ?? arrival;
        public int Total => level.finale || Spawner!=null ? Sent : Queue.Length;
        public float EndAt => Spawner!=null ? level.schedule.flags[^1] : Queue.Length>0 ? Queue[^1].delay : 0;
        public int FlagsPassed { get; private set; }
        public float Progress => level.finale ? 1-(float)BossHP/level.finale.health :
            Spawner!=null ? Mathf.Clamp01(TimeInWave/EndAt) : arrival==Queue.Length ? 1 :
            Mathf.Clamp01(TimeInWave / Mathf.Max(.001f,EndAt));
        int arrival, skyIndex;
        float skyTimer = 1;

        // Randomize the opening lane and tie order. The finale uses the full rotation.
        static int[] ShuffleLanes(int count, IReadOnlyList<int> previous)
        {
            bool retry = previous != null && previous.Count == count;
            var lanes = new int[count];
            for (int i = 0; i < count; i++) lanes[i] = retry ? previous[i] : i;
            for (int i = count - 1; i > 0; i--)
            {
                int j = Random.Range(0, retry ? i : i + 1);
                (lanes[i], lanes[j]) = (lanes[j], lanes[i]);
            }
            return lanes;
        }

        public Battle(YardLevel level, IReadOnlyList<int> previousLanes = null, Difficulty difficulty = Difficulty.Normal)
        {
            this.level = level;
            Energy = level.startEnergy;
            grid = new Plant[level.lanes, level.cells];
            pads = new Plant[level.lanes, level.cells];
            spent = new bool[level.lanes];
            mowerTime = new float[level.lanes];
            if (level.schedule)
            {
                var order = level.backyard ? TerrainOrder(level,previousLanes) : ShuffleLanes(level.lanes,previousLanes);
                LaneOrder = order;
                if (!level.finale && level.schedule.UsesBudget)
                    Spawner=new SpawnDirector(level,order,difficulty,Random.Range(0,int.MaxValue),Spawn);
                else
                {
                    timed = level.schedule.Timeline();
                    for (int i = 0; i < timed.Length; i++) timed[i].lane = LaneOrder[timed[i].lane];
                }
            }
            else TimeInWave=-level.waves[0].preparation;
            skyTimer=level.firstSky;
            if(level.initialPot)
                for(int lane=0;lane<level.lanes;lane++)
                    for(int row=0;row<level.potRows;row++)
                        Place(level.initialPot,lane,row).age=1;
            if(level.finale)BossHP=level.finale.health;
        }

        public string Blocked(PlantType kind, int lane, int row)
        {
            if (Outcome != Result.Playing || lane < 0 || lane >= level.lanes ||
                row < 0 || row >= level.cells) return "Наведите на грядку";
            bool water=level.IsWater(lane);
            if(kind.ability==Botany.Rootpot && water) return "Нужна земля";
            if(kind.Aquatic && !water) return "Нужна вода";
            if(grid[lane,row]!=null && (kind.Aquatic || kind.Support || grid[lane,row]!=pads[lane,row])) return "Клетка занята";
            if(!kind.Aquatic && water && pads[lane,row]==null) return "Нужен Плавунок";
            if(level.roof && row<5 && !kind.Support && kind.ability!=Botany.Houseleek && pads[lane,row]==null)
                return "Нужен Корневик";
            if (kind.price > Energy) return "Соберите энергию";
            foreach (var e in enemies)
                if (e.lane == lane && Mathf.Abs(e.z - level.Z(row)) < .7f) return "Путь занят";
            return null;
        }

        public bool Sow(PlantType kind, int lane, int row)
        {
            if (Blocked(kind, lane, row) != null) return false;
            Place(kind,lane,row);
            Energy -= kind.price;
            return true;
        }

        Plant Place(PlantType kind,int lane,int row)
        {
            var p = new Plant { type = kind, hp = kind.health, lane = lane, row = row,
                z = level.Z(row), timer = kind.IsGenerator ? kind.firstProduction : 0 };
            grid[lane, row] = p;
            if(kind.Support) pads[lane,row]=p;
            else if(OnPad(p)) pads[lane,row].recoil=.7f;
            plants.Add(p);
            return p;
        }

        public bool Dig(int lane, int row)
        {
            if (Outcome != Result.Playing || lane < 0 || lane >= level.lanes ||
                row < 0 || row >= level.cells || grid[lane, row] == null) return false;
            RemovePlant(grid[lane, row]);
            return true;
        }

        void RemovePlant(Plant plant)
        {
            if(pads[plant.lane,plant.row]==plant) pads[plant.lane,plant.row]=null;
            grid[plant.lane,plant.row]=pads[plant.lane,plant.row];
            plants.Remove(plant);
        }

        void Spawn(Arrival a)
        {
            enemies.Add(new Walker { lane = a.lane, z = level.spawn, type = a.type,
                hp = a.type.health, armor = a.type.armor, crossing=level.backyard || level.roof,
                tiles=a.type.trait==Trait.Roofer ? 3 : 0,
                nets=a.type.catches,diveWait=a.type.firstDive });
        }

        public void Step(float dt, Vector3 player)
        {
            if (Outcome != Result.Playing) return;
            TimeInWave += dt;
            for (int i = 0; i < mowerTime.Length; i++)
                mowerTime[i] = Mathf.Max(0, mowerTime[i] - dt);

            if(Spawner!=null)
            {
                Spawner.Advance(TimeInWave);
                FlagsPassed=Spawner.Flags;
                WaveIndex=Mathf.Max(0,FlagsPassed-1);
            }
            else
            {
                if(timed!=null)
                {
                    var flags=level.schedule.flags;
                    while(FlagsPassed<flags.Length && TimeInWave>=flags[FlagsPassed]) FlagsPassed++;
                    WaveIndex=Mathf.Max(0,FlagsPassed-1);
                }
                if(level.finale)TickRobot(dt);
                while (!level.finale && arrival < Queue.Length && TimeInWave >= Queue[arrival].delay)
                    Spawn(Queue[arrival++]);
            }

            for(int i=links.Count-1;i>=0;i--)
            {
                var link=links[i];
                link.life-=dt;
                if(link.life<=0) links.RemoveAt(i);
                else links[i]=link;
            }
            if(level.backyard) Reveal();
            DecayMist(dt);
            DecayRoof(dt);
            Produce(dt, player);
            Fire(dt);
            Advance(dt);
            if (Outcome != Result.Playing || enemies.Count != 0 || (Spawner!=null ? !Spawner.Finished : arrival < Queue.Length) ||
                (level.finale && !ShutdownComplete)) return;
            if (level.schedule || WaveIndex + 1 == level.waves.Length)
            {
                shots.Clear();
                Outcome = Result.Victory;
            }
            else
            {
                WaveIndex++;
                arrival = 0;
                TimeInWave = -level.waves[WaveIndex].preparation;
            }
        }

        void Produce(float dt, Vector3 player)
        {
            if (level.skyPeriod > 0 && (skyTimer -= dt) <= 0)
            {
                skyTimer += level.skyPeriod;
                // Distribute daylight across the yard, starting near the porch.
                int lane = (level.lanes / 2 + skyIndex * (level.lanes==6?5:3)) % level.lanes;
                int row = (skyIndex * 3) % level.cells;
                drops.Add(new Spark { lane = lane, z = level.Z(row), falling = true, value = level.pickupValue });
                skyIndex++;
            }
            for (int i = drops.Count - 1; i >= 0; --i)
            {
                var s = drops[i];
                s.age += dt;
                float ready=s.falling ? 1.2f : 0;
                if (s.age < ready) continue;
                if (s.age >= (!level.schedule ? 24 : level.lifetime+ready))
                {
                    drops.RemoveAt(i);
                    continue;
                }
                float dx = level.X(s.lane) - player.x, dz = s.z - player.z;
                if (dx * dx + dz * dz < level.pickupRange * level.pickupRange)
                    Energy += s.value;
                else continue;
                drops.RemoveAt(i);
            }
        }

        Walker First(int lane, float from, PlantType source=null, Walker skip=null,Walker skipOther=null)
        {
            Walker first = null;
            foreach (var e in enemies)
                if (e!=skip && e!=skipOther && !e.crossing && e.lane==lane && e.z>=from && e.z<=level.visibleFrom &&
                    (e.diving<=0 || e.lit || (source && source.ability==Botany.Bubble)) &&
                    (first == null || e.z < first.z)) first = e;
            return first;
        }

        void Damage(Walker e,int amount,PlantType source)
        {
            e.hit=.12f;
            if(e.type.trait==Trait.Lamp && !e.extinguished)
            {
                e.extinguished=true;
                return;
            }
            if(e.mark>0) amount=Mathf.RoundToInt(amount*e.multiplier);
            if(e.Open)amount*=2;
            if(e.addedArmor>0)
            {
                int spentPlate=Mathf.Min(e.addedArmor,source && source.ability==Botany.Thistle?
                    Mathf.RoundToInt(amount*source.factor):amount);
                e.addedArmor-=spentPlate;
                amount-=source && source.ability==Botany.Thistle?Mathf.CeilToInt(spentPlate/source.factor):spentPlate;
                if(amount<=0)return;
            }
            if(e.type.trait==Trait.Roofer && e.armor>0)
            {
                if(source && !source.Lobbed && source.ability!=Botany.Thorns)
                {
                    int old=e.tiles;
                    e.armor=Mathf.Max(0,e.armor-amount);
                    e.tiles=Mathf.CeilToInt((float)e.armor/e.type.tileHealth);
                    if(e.tiles<old)e.tileHit=.43f;
                    return;
                }
                // The tile shield covers the front, not the top of the walker.
                e.hp-=amount;
                if(e.hp<=0)Defeat(e);
                return;
            }
            if(source && source.ability==Botany.Thistle && e.armor>0)
            {
                // Split the attack at the armour boundary. Only the part used to
                // break the armour gets the multiplier.
                int armourCost=Mathf.CeilToInt(e.armor/source.factor);
                int normal=Mathf.Max(0,amount-armourCost);
                amount=Mathf.Min(e.armor,Mathf.RoundToInt(amount*source.factor))+normal;
            }
            int absorbed=Mathf.Min(e.armor,amount);
            e.armor-=absorbed;
            e.hp-=amount-absorbed;
            if(absorbed>0 && e.armor==0 && e.type.trait==Trait.Sleeper)
                e.dash=e.type.duration;
            if(source && source.ability==Botany.Ink)
            {
                e.mark=source.duration;
                e.multiplier=source.factor;
            }
            if(source && source.ability==Botany.Frost)
            {
                e.frost=source.duration;
                e.slowFactor=source.factor;
            }
            if(e.hp<=0)Defeat(e);
        }

        void Burst(int lane,float center,float radius,PlantType source)
        {
            for(int j=enemies.Count-1;j>=0;j--)
            {
                var other=enemies[j];
                if(!other.crossing && (other.diving<=0 || other.lit) && other.lane==lane && other.z<=level.visibleFrom && Mathf.Abs(other.z-center)<=radius)
                    Damage(other,source.damage,source);
            }
        }

        void Launch(Plant p,float offset)
        {
            float limit=p.type.ability==Botany.Spore ? Mathf.Min(level.visibleFrom,p.z+p.type.radius) : level.visibleFrom;
            var target=level.roof?First(p.lane,p.z,p.type):null;
            float start=level.Surface(p.z)+SupportHeight(p)+Muzzle(p.type.ability);
            if(level.roof && target==null){ShootRobot(p,offset,start);return;}
            if(level.roof && !HasLine(p,target))return;
            shots.Add(new Pellet{lane=p.lane,z=p.z,damage=p.type.damage,source=p.type,offset=offset,limit=limit,
                origin=p.z,rise=start,endpoint=target?.z??0,aim=target==null?0:level.Surface(target.z)+1});
        }

        void Fire(float dt)
        {
            Ignite();
            foreach(var p in plants)
            {
                p.age+=dt;
                p.recoil=Mathf.Max(0,p.recoil-dt);
                p.shield=Mathf.Max(0,p.shield-dt);
                p.silenced=Mathf.Max(0,p.silenced-dt);
                if(p.silenced>0) continue;
                if(p.type.ability==Botany.Starleaf && !p.charged)
                {
                    if(First(p.lane,p.z,p.type)==null && !AimRobot(p))p.light+=dt;
                    else p.light=0;
                    if(p.light>=p.type.duration)p.charged=true;
                }
                if(p.remaining>0 && (p.echo-=dt)<=0)
                {
                    if(p.type.ability==Botany.Lungwort)
                        drops.Add(new Spark{lane=p.lane,z=p.z+.48f,value=p.type.healing,nectar=p.type.projectile});
                    else if(p.type.Lobbed) Lob(p);
                    else Launch(p,p.type.ability==Botany.Twins ? .32f : 0);
                    p.remaining--;
                    p.echo=p.remaining>0 ? p.type.secondDelay : 0;
                }
                p.timer=Mathf.Max(0,p.timer-dt);
                if(p.type.ability==Botany.Lungwort)
                {
                    if(p.fallen>=3 && p.timer<=0)
                    {
                        p.fallen-=3;
                        p.timer=p.type.interval;
                        p.remaining=1;
                        p.echo=p.type.secondDelay;
                    }
                    continue;
                }
                if(p.type.ability is Botany.Sparkcone or Botany.Parasol)continue;
                if(p.type.ability==Botany.Houseleek){Regrow(p,dt);continue;}
                if(p.timer>0 || p.type.Support || p.type.ability is Botany.Guard or Botany.Shield) continue;
                if(p.type.ability==Botany.Cattail) Pulse(p);
                else if(p.type.ability==Botany.Wind) Gust(p);
                else if(p.type.ability==Botany.Nectar)
                {
                    if(!Restore(p)) continue;
                }
                else if(p.type.ability==Botany.Beacon)
                {
                    // The lens also works as a passive revealer between pulses.
                    if(!enemies.Exists(e=>e.lit && e.diving>0 && Mathf.Abs(e.lane-p.lane)<=1 &&
                        e.z>=p.z && e.z-p.z<=p.type.radius)) continue;
                }
                else if(p.type.IsGenerator)
                    drops.Add(new Spark {lane=p.lane,z=p.z+.45f,value=p.type.YieldAt(p.age,level.pickupValue)});
                else
                {
                    var first=First(p.lane,p.z,p.type);
                    if(first==null ? !AimRobot(p) : !HasLine(p,first)) continue;
                    if(p.type.Lobbed || p.type.ability==Botany.Sundew)
                    {
                        p.remaining=p.type.ability==Botany.Rowan?3:1;
                        p.echo=p.type.ability==Botany.Rowan?.4f:p.type.secondDelay;
                    }
                    else if(p.type.ability==Botany.Thunder) Shock(p,first);
                    else if(p.type.ability==Botany.Thorns)
                    {
                        if(first.z-p.z>p.type.radius) continue;
                        Burst(p.lane,p.z,p.type.radius,p.type);
                    }
                    else if(p.type.ability is Botany.Twins or Botany.Spore)
                    {
                        bool spores=p.type.ability==Botany.Spore;
                        if(spores && first.z-p.z>p.type.radius) continue;
                        Launch(p,spores ? 0 : -.32f);
                        p.remaining=spores ? 2 : 1;
                        p.echo=p.type.secondDelay;
                    }
                    else Launch(p,0);
                }
                p.timer=p.type.interval;
            }
            for(int i=shots.Count-1;i>=0;i--)
            {
                var s=shots[i];
                s.age+=dt;
                if(s.boss){if(!FlyToRobot(s))shots.RemoveAt(i);continue;}
                if(s.target!=null)
                {
                    if(!FlyNut(s)) shots.RemoveAt(i);
                    continue;
                }
                Walker e=First(s.lane,s.z-.35f,s.source,s.pierced);
                s.z+=dt*level.shotSpeed*(s.source && s.source.ability==Botany.Bubble ? .55f : 1);
                float limit=s.limit>0 ? s.limit : level.visibleFrom;
                if(level.roof && s.z<=limit && ShotHeight(s)<level.Surface(s.z)+.06f)
                {
                    shots.RemoveAt(i);
                    continue;
                }
                if(e!=null && e.z<=limit && s.z>=e.z-.35f)
                {
                    if(Contact(s,e)) continue;
                }
                else if(s.z<=limit) continue;
                shots.RemoveAt(i);
            }
        }

        void Bite(Plant target,int damage)
        {
            if(target.type.ability==Botany.Shield)
            {
                if(target.shield>0) return;
                if(target.timer<=0)
                {
                    target.shield=target.type.duration;
                    target.timer=target.type.interval;
                    return;
                }
            }
            if(target.type.ability==Botany.Houseleek)
            {
                target.rest=0;
                target.recovery=0;
                target.recoil=.7f;
            }
            target.hp-=damage;
            if(target.type.ability is Botany.Guard or Botany.Rootpot or Botany.Parasol) target.recoil=.62f;
            if(target.hp<=0) RemovePlant(target);
        }

        // The clapper hits halfway through the attack clip. Resolve the closest
        // surviving attacker at contact so digging during the wind-up is safe.
        void Ring(Walker bell)
        {
            Plant nearest=null;
            foreach(var p in plants)
                if(p.lane==bell.lane && p.type.damage>0 && p.z<=bell.z &&
                    bell.z-p.z<=bell.type.radius && (nearest==null || p.z>nearest.z)) nearest=p;
            if(nearest==null) return;
            nearest.silenced=Mathf.Max(nearest.silenced,bell.type.duration);
            nearest.remaining=0;
            nearest.echo=0;
        }

        void Advance(float dt)
        {
            foreach(var e in enemies)
            {
                e.accelerated=Mathf.Max(0,e.accelerated-dt);
                e.haste=e.accelerated>0 ? e.signalBoost : 1;
            }
            foreach(var keeper in enemies)
            {
                if(keeper.type.trait!=Trait.Apiarist || keeper.z>level.visibleFrom) continue;
                foreach(var e in enemies)
                    if(e!=keeper && e.lane==keeper.lane && e.z<=level.visibleFrom &&
                       Mathf.Abs(e.z-keeper.z)<=keeper.type.radius)
                        e.haste=Mathf.Max(e.haste,keeper.type.boost);
            }
            foreach(var e in enemies)
            {
                e.age+=dt;
                if(e.crossing)
                {
                    if(level.roof)
                    {
                        e.z=RoofRoute.Climb(level,e).z;
                        e.crossing=e.age<RoofRoute.Duration(e);
                        continue;
                    }
                    e.z=FenceRoute.Position(0,e.age).z;
                    e.crossing=e.age<FenceRoute.Ground;
                    continue;
                }
                e.catchTime=Mathf.Max(0,e.catchTime-dt);
                e.trapped=Mathf.Max(0,e.trapped-dt);
                e.hit=Mathf.Max(0,e.hit-dt);
                e.mark=Mathf.Max(0,e.mark-dt);
                e.dash=Mathf.Max(0,e.dash-dt);
                if(e.type.trait==Trait.Bell)
                {
                    e.ringTime=Mathf.Max(0,e.ringTime-dt);
                    e.ringDelay-=dt;
                    if(e.windup>0 && (e.windup-=dt)<=0) Ring(e);
                    if(e.ringDelay<=0 && e.z<=level.visibleFrom && plants.Exists(p=>p.lane==e.lane &&
                        p.z<=e.z && e.z-p.z<=e.type.radius))
                    {
                        e.ringTime=.94f;
                        e.windup=.46f;
                        e.ringDelay=e.type.ringInterval;
                    }
                }
                e.frost=Mathf.Max(0,e.frost-dt);
                e.cooldown-=dt;
                e.stride=e.haste*(e.frost>0 ? e.slowFactor : 1);
                if(e.type.trait==Trait.Courier && e.hp==e.type.health) e.stride*=e.type.boost;
                if(e.dash>0) e.stride*=e.type.boost;
                Plant target=null;
                foreach(var p in plants)
                    if(p.lane==e.lane && grid[p.lane,p.row]==p && e.z>=p.z && e.z<=p.z+e.type.reach &&
                       (target==null || p.z>target.z)) target=p;
                if(CrewAction(e,target,dt))continue;
                if(RoofMotion(e,target,dt))continue;
                if(level.backyard) WaterMotion(e,dt,target);
                if(MistAction(e,target,dt)) continue;
                if(e.trapped>0 || (target!=null && e.depth>0))
                {
                    e.biting=false;
                    e.stride=0;
                    continue;
                }
                e.biting=target!=null;
                if(e.ringTime>0) continue;
                if(!e.biting)
                {
                    float next=e.z-dt*e.type.speed*e.stride;
                    // Stop just inside bite range. Storing the exact sum in a float
                    // can round it past reach and leave the swimmer stuck forever.
                    if(e.rushReady || e.sliding)
                        foreach(var p in plants)
                            if(p.lane==e.lane && p.z<=e.z && next<p.z+e.type.reach)
                                next=p.z+e.type.reach-.0001f;
                    e.z=next;
                }
                else if(e.cooldown<=0)
                {
                    Bite(target,e.type.bite+(e.rushReady?e.type.splash:0));
                    e.rushReady=false;
                    if(e.type.trait==Trait.Potter && target.row>0 &&
                       grid[target.lane,target.row-1] is Plant behind)
                        Bite(behind,e.type.splash);
                    e.cooldown=e.type.biteDelay;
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
                if (spent[lane])
                    for(int j=enemies.Count-1;j>=0;j--)
                        if(enemies[j].lane==lane)Defeat(enemies[j]);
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
