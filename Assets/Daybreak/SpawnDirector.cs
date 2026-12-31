using System;
using UnityEngine;

namespace Daybreak
{
    [Serializable]
    public struct SpawnChoice
    {
        public EnemyType enemy;
        [Min(1)] public int weight;
        [Min(0)] public int afterFlags;
    }

    [Serializable]
    public sealed class SpawnBudget
    {
        [Min(0)] public float firstAt;
        [Tooltip("Points per second before each flag, starting after the opening spawn.")]
        public float[] income;
        [Tooltip("One payment for each flag, including the last one.")]
        public float[] grants;
        public SpawnChoice[] roster;
        public EnemyType finalGuest;
        public bool Contains(EnemyType enemy) => finalGuest==enemy || Array.Exists(roster,c=>c.enemy==enemy);
    }

    // One instance per battle. Only the next order is drawn, never a precomputed spawn list.
    public sealed class SpawnDirector
    {
        readonly YardLevel level;
        readonly SpawnBudget plan;
        readonly float[] flags;
        readonly float multiplier;
        readonly System.Random random;
        readonly int[] lanes, pressure;
        readonly int minimumCost;
        readonly float[] clearAt;
        readonly EnemyType[] lastType;
        readonly Action<Arrival> deploy;
        double clock, balance;
        float readyAt;
        bool guestPending;
        public int Flags {get; private set;}
        public int Unlocked {get; private set;}
        public int Sent {get; private set;}
        public int Lane {get; private set;}
        public EnemyType Pending {get; private set;}
        public bool Finished => !Pending;
        public double Awarded {get; private set;}
        public int Spent {get; private set;}
        public double Points => balance;
        double due;
        public float NextAt => (float)due;
        public float LastSpawn {get; private set;}
        public bool InWave => Flags>Unlocked;
        public float Rate => !InWave && Flags<flags.Length ? plan.income[Flags]*multiplier : 0;
        float NextFlag => Flags<flags.Length ? flags[Flags] : float.PositiveInfinity;

        public SpawnDirector(YardLevel level,int[] lanes,Difficulty difficulty,int seed,Action<Arrival> deploy)
        {
            this.level=level;
            this.lanes=lanes;
            this.deploy=deploy;
            plan=level.schedule.budget;
            flags=level.schedule.flags;
            multiplier=GameDifficulty.Percent(difficulty)*.01f;
            random=new System.Random(seed);
            minimumCost=int.MaxValue;
            foreach(var option in plan.roster)
                minimumCost=Math.Min(minimumCost,option.enemy.spawnCost);
            pressure=new int[level.lanes];
            clearAt=new float[level.lanes];
            lastType=new EnemyType[level.lanes];
            Lane=-1;
            readyAt=plan.firstAt;
            Draw();
            due=plan.firstAt;
        }

        // Draw against the full unlocked pool, even when the balance is zero.
        void Draw()
        {
            if (guestPending)
            {
                Pending=plan.finalGuest;
                guestPending=false;
            }
            else
            {
                int total=0;
                foreach(var choice in plan.roster)
                {
                    if(choice.afterFlags>Unlocked)continue;
                    total+=choice.weight;
                    if(random.Next(total)<choice.weight) Pending=choice.enemy;
                }
            }

            // Prefer a free, less crowded lane. A busy water lane is still valid:
            // reserve it and wait, never replace the selected enemy with a land unit.
            int selected=-1;
            float best=float.PositiveInfinity;
            bool openWater=Sent==0 && level.backyard && random.Next(level.lanes)<level.waterLanes.Length;
            foreach(int lane in lanes)
            {
                if(!Pending.CanEnter(level,lane))continue;
                if(Sent==0)
                {
                    if(selected<0)selected=lane;
                    if(level.IsWater(lane)==openWater) { selected=lane; break; }
                    continue;
                }
                float wait=Mathf.Max(0,clearAt[lane]-(float)clock);
                // Avoid several identical specialists at one entrance in the same burst.
                float repeat=lastType[lane]==Pending && clock<clearAt[lane]+9 ? 4 : 0;
                float score=wait*4+repeat+pressure[lane]+(float)random.NextDouble()*3.2f;
                if(score>=best)continue;
                best=score;
                selected=lane;
            }
            Lane=selected;
            readyAt=Mathf.Max(readyAt,clearAt[Lane]);
        }

        void Award(double points)
        {
            balance+=points;
            Awarded+=points;
        }

        void Accrue(double until)
        {
            Award((until-clock)*Rate);
            clock=until;
        }

        void Forecast()
        {
            double deficit=Pending.spawnCost-balance;
            if(deficit>0)
            {
                // All affordable deployments in this flag have been sent. The waiting
                // order stays locked; only subsequent draws can use the expanded pool.
                Unlocked=Flags;
                if(Flags==flags.Length)
                {
                    Pending=null;
                    Lane=-1;
                    due=double.PositiveInfinity;
                    return;
                }
            }
            double paid=deficit<=0 ? clock : clock+deficit/Rate;
            due=Math.Max(readyAt,Math.Min(NextFlag,paid));
        }

        public void Advance(float time)
        {
            if(Finished || time<plan.firstAt)return;
            if(Sent==0)
            {
                clock=plan.firstAt;
                Award(Pending.spawnCost*multiplier);
            }
            // Account at event boundaries so a long frame cannot skip a payment,
            // grant income after the last flag or change a pending choice.
            while(!Finished)
            {
                if(NextFlag<=time && NextFlag<=due)
                {
                    Accrue(NextFlag);
                    Award(plan.grants[Flags++]*multiplier);
                    guestPending=Flags==flags.Length && plan.finalGuest;
                    Forecast();
                    continue;
                }
                if(due>time)
                {
                    Accrue(time);
                    return;
                }
                Accrue(Math.Max(clock,due));
                int cost=Pending.spawnCost;
                if(balance+1e-5<cost)
                {
                    Forecast();
                    continue;
                }
                balance=Math.Max(0,balance-cost);
                Spent+=cost;
                Sent++;
                LastSpawn=(float)clock;
                deploy(new Arrival {type=Pending,lane=Lane,delay=LastSpawn,count=1});
                pressure[Lane]+=cost;
                lastType[Lane]=Pending;
                clearAt[Lane]=LastSpawn+2.85f;
                readyAt=LastSpawn+.22f;
                if(balance<minimumCost) Unlocked=Flags;
                Draw();
                Forecast();
            }
        }
    }
}
