using UnityEngine;

namespace Daybreak
{
    public sealed partial class Battle
    {
        void Defeat(Walker victim)
        {
            if(!enemies.Remove(victim))return;
            Kills++;
            foreach(var p in plants)
                if(p.type.ability==Botany.Lungwort && p.lane==victim.lane)p.fallen++;
        }

        void Ignite()
        {
            for(int i=plants.Count-1;i>=0;i--)
            {
                var p=plants[i];
                if(p.type.ability!=Botany.Sparkcone || p.age<p.type.preparation)continue;
                Area(p.lane,p.row,p.type);
                RemovePlant(p);
            }
        }

        void Area(int lane,int row,PlantType source)
        {
            patches.Add(new RoofEffect{source=source,lane=lane,z=level.Z(row),time=source.duration});
            for(int i=enemies.Count-1;i>=0;i--)
            {
                var e=enemies[i];
                if(e.crossing || e.z>level.visibleFrom)continue;
                int distance=Mathf.Max(Mathf.Abs(e.lane-lane),Mathf.Abs(RowAt(e.z)-row));
                if(distance>1)continue;
                if(source.ability==Botany.Sparkcone)Defeat(e);
                else Damage(e,distance==0?source.damage:Mathf.RoundToInt(source.damage*source.factor),source);
            }
        }

        bool CrewAction(Walker e,Plant target,float dt)
        {
            bool smith=e.type.trait==Trait.Riveter;
            if(!smith && e.type.trait!=Trait.Signalman)return false;
            if(e.action<=0)
            {
                if(e.age<e.nextAction || target!=null || e.trapped>0)return false;
                if(smith)
                {
                    if(e.plates>=e.type.catches)return false;
                    Walker closest=null;
                    foreach(var w in enemies)
                        if(!w.plated && w.lane==e.lane && !w.crossing && w.z<e.z &&
                           e.z-w.z<=e.type.radius*level.spacing && (closest==null || w.z>closest.z))closest=w;
                    if(closest==null)return false;
                    e.recipient=closest;
                }
                else if(!enemies.Exists(w=>w!=e && !w.crossing))return false;
                e.nextAction=e.age+e.type.ringInterval;
                e.biting=false;
            }
            float before=e.action;
            e.action+=dt;
            e.stride=0;
            if(before<e.type.preparation && e.action>=e.type.preparation)
            {
                if(smith)
                {
                    var w=e.recipient;
                    if(w!=null && enemies.Contains(w) && !w.plated && w.z<e.z && e.z-w.z<=level.spacing*e.type.radius)
                    {
                        w.plated=true;
                        w.plating=e.type;
                        w.addedArmor=e.type.tileHealth;
                        e.plates++;
                    }
                    e.recipient=null;
                }
                else foreach(var w in enemies)
                    if(w!=e)
                    {
                        w.accelerated=e.type.duration;
                        w.signalBoost=e.type.boost;
                    }
            }
            if(e.action>=(smith?1.5f:1.9f))e.action=0;
            return true;
        }

        public int BossHP {get; private set;}
        public int Deployed {get; private set;}
        public int DamageStage {get; private set;}
        public int CargoLane {get; private set;}
        public int CargoRow {get; private set;}
        public int DropLane {get; private set;}
        public EnemyType Passenger {get; private set;}
        public string Motion {get; private set;}="Wake";
        public float MotionTime {get; private set;}
        public float HitFlash {get; private set;}
        public bool ShutdownComplete {get; private set;}
        public float Warning => Motion=="Hurl" ? level.finale.impact-MotionTime : -1;
        public bool Marked(int lane,int row)=>lane>=CargoLane && lane<CargoLane+2 && row>=CargoRow && row<CargoRow+3;
        float nextLift,nextCar;
        bool LaneClear(int lane)
        {
            foreach(var e in enemies)if(e.lane==lane)return false;
            return true;
        }

        bool AimRobot(Plant p)
        {
            if(!level.finale || BossHP<=0 || !LaneClear(p.lane))return false;
            if(p.type.ability is Botany.Spore or Botany.Thorns or Botany.Thunder)return false;
            return p.type.Lobbed || level.ClearLine(p.z,level.Surface(p.z)+SupportHeight(p)+Muzzle(p.type.ability),
                level.finale.targetZ,level.finale.targetHeight);
        }

        void ShootRobot(Plant p,float offset,float rise,float origin=0,int power=0)
        {
            if(!AimRobot(p))return;
            float end=level.finale.targetZ;
            if(!p.type.Lobbed)origin=p.z;
            shots.Add(new Pellet{boss=true,lane=p.lane,source=p.type,damage=power>0?power:p.type.damage,
                origin=origin,z=origin,offset=offset,rise=rise,endpoint=end,aim=level.finale.targetHeight,
                arc=p.type.Lobbed?4.7f:0,flight=(end-origin)/level.shotSpeed});
        }

        bool FlyToRobot(Pellet s)
        {
            if(BossHP<=0)return false;
            s.z=Mathf.Lerp(s.origin,s.endpoint,s.age/s.flight);
            if(s.age<s.flight)return true;
            if(LaneClear(s.lane))
            {
                BossHP=Mathf.Max(0,BossHP-s.damage);
                HitFlash=.12f;
            }
            return false;
        }

        void BeginMove(string id){Motion=id;MotionTime=0;}
        void TickRobot(float dt)
        {
            var plan=level.finale;
            HitFlash=Mathf.Max(0,HitFlash-dt);
            float before=MotionTime;
            MotionTime+=dt;
            if(BossHP==0 && Motion!="Shutdown")
            {
                Passenger=null;
                BeginMove("Shutdown");
            }
            switch(Motion)
            {
                case "Shutdown":
                    ShutdownComplete=MotionTime>=plan.shutdown;
                    return;
                case "Wake":
                    if(MotionTime<plan.wake)return;
                    nextLift=plan.firstLift;
                    nextCar=plan.firstCar;
                    break;
                case "DeployL":case "DeployR":
                    if(before<plan.release && MotionTime>=plan.release)
                    {
                        var type=Passenger;
                        enemies.Add(new Walker{type=type,lane=DropLane,z=plan.dropZ,hp=type.health,armor=type.armor,
                            tiles=type.trait==Trait.Roofer?3:0});
                        Deployed++;
                        Passenger=null;
                    }
                    if(MotionTime<plan.lift)return;
                    nextLift=TimeInWave+plan.betweenLifts*(1-DamageStage/4f);
                    break;
                case "Hurl":
                    if(before<plan.impact && MotionTime>=plan.impact)Crush();
                    if(MotionTime<plan.hurl)return;
                    nextCar=TimeInWave+plan.betweenCars;
                    break;
                case "BreakR":case "BreakL":case "Breach":
                    if(MotionTime<(Motion=="Breach"?plan.breach:plan.breakPanel))return;
                    DamageStage++;
                    break;
            }
            if(Motion!="Idle")BeginMove("Idle");
            if(DamageStage<3 && BossHP*4<=plan.health*(3-DamageStage))
                BeginMove(DamageStage==0?"BreakR":DamageStage==1?"BreakL":"Breach");
            else if(TimeInWave>=nextCar)
            {
                PickLanding();
                BeginMove("Hurl");
            }
            else if(TimeInWave>=nextLift)
            {
                DropLane=LaneOrder[Deployed%level.lanes];
                Passenger=plan.crew[Deployed%plan.crew.Length];
                BeginMove(DropLane<=1 || (DropLane==2 && Deployed%2==0)?"DeployR":"DeployL");
            }
        }

        int previousX=-3,previousY=-4;
        void PickLanding()
        {
            int best=-1,ties=0;
            for(int x=0;x<level.lanes-1;x++)
                for(int y=0;y<level.cells-2;y++)
                {
                    int score=0;
                    for(int i=x;i<x+2;i++)
                        for(int j=y;j<y+3;j++)
                            if(grid[i,j] is Plant plant)score+=plant.type.Support?1:3;
                    if(x==previousX && y==previousY)score=Mathf.Max(0,score-5);
                    if(score<best)continue;
                    if(score==best && Random.Range(0,++ties)!=0)continue;
                    if(score>best)ties=1;
                    best=score;CargoLane=x;CargoRow=y;
                }
            previousX=CargoLane;
            previousY=CargoRow;
        }

        bool Umbrella(int lane,int row)=>Marked(lane,row) && grid[lane,row]?.type.ability==Botany.Parasol;

        void Crush()
        {
            // Determine protection before the first umbrella or pot is removed.
            int protectedCells=0;
            for(int i=0;i<6;i++)
            {
                int x=CargoLane+i/3,y=CargoRow+i%3;
                if(!Umbrella(x,y) && (Umbrella(x-1,y)||Umbrella(x+1,y)||Umbrella(x,y-1)||Umbrella(x,y+1)))
                    protectedCells|=1<<i;
            }
            for(int i=0;i<6;i++)
            {
                if((protectedCells&(1<<i))!=0)continue;
                int x=CargoLane+i/3,y=CargoRow+i%3;
                while(grid[x,y] is Plant plant)
                {
                    plant.hp=0;
                    RemovePlant(plant);
                }
            }
        }
    }
}
