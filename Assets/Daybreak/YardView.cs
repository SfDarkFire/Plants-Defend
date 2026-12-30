using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace Daybreak
{
    // One pool for each prefab. Gameplay objects never retain a reference to a recycled view.
    public sealed partial class YardView
    {
        readonly Dictionary<GameObject, ObjectPool<GameObject>> pools = new();
        readonly Dictionary<Actor, GameObject> live = new();
        readonly List<Actor> stale = new();
        readonly HashSet<Actor> seen = new();
        readonly List<(ActorSkin skin, GameObject prefab, float remaining)> fading = new();
        YardLevel level;
        readonly MaterialPropertyBlock pelletColor=new();
        static readonly int Pigment=Shader.PropertyToID("_BaseColor");
        readonly Transform root;
        Transform[] mowers;
        public readonly GameObject marker;
        readonly Material signalPaint;
        PoolMist mist;

        public YardView(YardLevel level, Transform root)
        {
            this.root = root;
            this.level = level;
            marker = Object.Instantiate(level.marker, root);
            signalPaint=marker.GetComponentInChildren<Renderer>(true).sharedMaterial;
            mowers = new Transform[level.lanes];
            for (int i = 0; i < level.lanes; ++i)
                mowers[i] = Object.Instantiate(level.mower, root).transform;
            Reset();
        }

        static int State(string id)=>Animator.StringToHash("Base Layer."+id);
        static readonly int[] rivets={State("Rivet1"),State("Rivet2"),State("Rivet3")};
        static readonly int whistle=State("Whistle"),burst=State("Burst"),charge=State("Charge"),open=State("Open");
        FlywheelReview robot;
        public void BeginRobot(Camera eye)
        {
            robot=new GameObject("Маховик").AddComponent<FlywheelReview>();
            robot.Bind(eye,level);
        }

        public void Reset(YardLevel next=null)
        {
            if(robot)
            {
                robot.gameObject.SetActive(false);
                Object.Destroy(robot.gameObject);
                robot=null;
            }
            marker.SetActive(false);
            foreach (var pair in live) pools[pair.Key.Prefab(level)].Release(pair.Value);
            foreach (var item in fading) pools[item.prefab].Release(item.skin.gameObject);
            fading.Clear();
            live.Clear();
            seen.Clear();
            stale.Clear();
            ClearEffects();
            HideRoofEffects();
            Prepare(next?next:level);
        }

        public void Prepare(YardLevel next)
        {
            level=next;
            if(next.Foggy && next.mist && !mist)mist=PoolMist.Create(root);
            if(mist)mist.Prepare(next);
            if(mowers.Length<level.lanes)
            {
                int count=mowers.Length;
                System.Array.Resize(ref mowers,level.lanes);
                for(int i=count;i<mowers.Length;i++) mowers[i]=Object.Instantiate(level.mower,root).transform;
            }
            for(int i=level.lanes;i<mowers.Length;i++) mowers[i].gameObject.SetActive(false);
            for (int i = 0; i < level.lanes; ++i)
            {
                mowers[i].gameObject.SetActive(true);
                MoveMower(i,level.mowerAt-.5f);
            }
        }

        public void SetPaused(bool paused)
        {
            float speed = paused ? 0 : 1;
            foreach (var item in live.Values)
                if (item.TryGetComponent<ActorSkin>(out var skin)) skin.animator.speed = speed;
            foreach (var item in fading) item.skin.animator.speed = speed;
        }

        GameObject Show(Actor a, float height)
        {
            seen.Add(a);
            if (!live.TryGetValue(a, out var item))
            {
                GameObject prefab = a.Prefab(level);
                if (!pools.TryGetValue(prefab, out var pool))
                {
                    pool = new ObjectPool<GameObject>(() => Object.Instantiate(prefab, root),
                        go => go.SetActive(true), go => go.SetActive(false), go =>
                        {
                            // Unity also clears pools after leaving Play Mode. Scene teardown owns those children.
                            if (Application.isPlaying && go) Object.Destroy(go);
                        });
                    pools.Add(prefab, pool);
                }
                live.Add(a, item = pool.Get());
            }
            item.transform.SetPositionAndRotation(new Vector3(level.X(a.lane), height, a.z), Quaternion.identity);
            item.transform.localScale = Vector3.one;
            return item;
        }

        // The last enemy can fall after the results screen has already opened.
        public void FinishDeaths()
        {
            for (int i = fading.Count - 1; i >= 0; --i)
            {
                var death = fading[i];
                death.remaining -= Time.deltaTime;
                if (death.remaining > 0) { fading[i] = death; continue; }
                pools[death.prefab].Release(death.skin.gameObject);
                fading.RemoveAt(i);
            }
        }

        public void Draw(Battle round)
        {
            FinishDeaths();
            seen.Clear();
            if(level.Foggy && mist)mist.Render(level,round);
            DrawEffects(round);
            DrawRoofEffects(round);
            if(robot)robot.RenderBattle(round);
            foreach (var e in round.enemies)
            {
                // Spawn is fully concealed. The front veil hides the transition into view.
                if (!level.backyard && !level.roof && e.z > level.visibleFrom + 1.6f) continue;
                float visibility=round.Visibility(e);
                if(visibility<=0)continue;
                var actor = Show(e, Height(e));
                if (actor.TryGetComponent<ActorSkin>(out var skin))
                {
                    actor.transform.localRotation = level.Tilt(e.z)*Quaternion.Euler(e.hit > 0 && e.type.trait!=Trait.Stovemaker ? 6 : 0, 180, 0);
                    if (skin.plates) skin.plates.enabled = e.type.trait==Trait.Net ? e.nets>0 || e.catchTime>.24f : e.armor>0;
                    skin.Emerge(level.backyard || level.roof ? visibility : (level.visibleFrom + 1.6f - e.z) / 1.6f,
                        e.sonar>0 || e.dew>0 ? 6 : e.charge>0 ? 7 : e.lit ? 2 : e.mark>0 ? 3 :
                        e.sticky?7:e.frost>0 ? 1 : e.haste>1 || e.dash>0 ? 2 : 0);
                    if(e.type.trait==Trait.Lamp) skin.Lamp(!e.extinguished);
                    bool toll=e.ringTime>0;
                    if(e.type.trait==Trait.Bobber)skin.Flash(e.charge>0?1-e.charge/e.type.preparation:-1);
                    if(e.trapped>0) skin.Signal(signalPaint,1,.69f);
                    else if(toll && e.windup<=0)
                        skin.Signal(signalPaint,1.7f,.28f+(.48f-e.ringTime)*2);
                    else if(e.dew>0 || e.sonar>0)skin.Signal(signalPaint,2.38f,.16f,true,true);
                    else if(e.music>0)skin.Signal(signalPaint,.24f,1.08f+.25f*Mathf.Sin(7*e.music),false,true);
                    else if(e.mark>0) skin.Signal(signalPaint,2.52f,.14f,true);
                    else skin.Signal(null);
                    if(e.plated)skin.WearPlate(e);
                    if(e.type.trait==Trait.Riveter)skin.Stock(e.plates);
                    if(e.action>0)
                    {
                        bool smith=e.type.trait==Trait.Riveter;
                        int index=e.plates-(smith && e.action>=e.type.preparation && e.recipient==null?1:0);
                        skin.Sample(smith?rivets[Mathf.Clamp(index,0,2)]:whistle,e.action/(smith?1.5f:1.9f));
                        continue;
                    }
                    if(level.roof && RoofPose(skin,e))continue;
                    if(level.backyard && PoolPose(skin,e)) continue;
                    skin.animator.speed=e.biting || toll ? 1 : e.type.speed*e.stride/(e.dash>0 ? 2.31f : 1.32f);
                    bool attacking = e.cooldown > e.type.biteDelay - skin.AttackDuration;
                    skin.Play(toll ? ActorSkin.Attack : !e.biting ? (e.dash>0 ? ActorSkin.Dash : ActorSkin.Walk)
                        : attacking ? ActorSkin.Attack : ActorSkin.Idle);
                    continue;
                }
                float swing = Mathf.Sin(e.age * 7.5f);
                var t = actor.transform;
                t.localPosition += Vector3.up * (Mathf.Abs(swing) * .06f);
                t.localRotation = Quaternion.Euler(e.hit > 0 ? 13 : e.biting ? -14 : -4, 0, swing * 4);
                t.Find("LeftFoot").localRotation = Quaternion.Euler(28 * swing, 0, 0);
                t.Find("RightFoot").localRotation = Quaternion.Euler(-28 * swing, 0, 0);
                if (e.type.armor > 0) t.Find("Plates").gameObject.SetActive(e.armor > 0);
            }
            for(int i=used;i<beads.Count;i++)beads[i].gameObject.SetActive(false);
            foreach (var p in round.plants)
            {
                var t = Show(p,level.Surface(p.z)+(level.IsWater(p.lane)?.025f:0)+round.SupportHeight(p)).transform;
                if(level.roof)
                {
                    if(p.type.Support || p.type.ability==Botany.Houseleek)t.rotation=level.Tilt(p.z);
                    if(round.OnPad(p))t.position=level.Position(p.lane,p.row)+level.Tilt(p.z)*Vector3.up*round.SupportHeight(p);
                }
                float scale = Mathf.Min(1, .2f + p.age * 4) * p.type.SizeAt(p.age);
                if (t.TryGetComponent<ActorSkin>(out var skin))
                {
                    t.localScale = Vector3.one * scale;
                    if(p.type.ability is Botany.Beacon or Botany.Thunder) skin.Charge(.65f+.35f*Mathf.Sin(3*p.age));
                    if (p.type.IsGenerator)
                    {
                        skin.Charge(1 - p.timer / 2f);
                    }
                    skin.Emerge(1,p.silenced>0 ? 4 : p.shield>0 ? 5 : 0);
                    if(p.silenced>0) skin.Signal(signalPaint,1.58f,.33f+.07f*Mathf.Sin(10*p.silenced));
                    else if(p.gust>0)skin.Signal(signalPaint,.37f,.79f+.13f*Mathf.Sin(7*p.gust),false,true);
                    else if(p.type.ability==Botany.Cattail && p.timer>p.type.interval-p.type.duration)
                        skin.Signal(signalPaint,.04f,.59f+Mathf.Repeat(p.type.interval-p.timer,1.08f)*1.44f,false,true);
                    else skin.Signal(null);
                    if(p.shield>0)
                    {
                        skin.Guard(p.shield,p.type.duration);
                        continue;
                    }
                    skin.animator.speed=1;
                    if(p.type.ability==Botany.Sparkcone)
                    {
                        skin.Sample(burst,p.age/1.2f);
                        continue;
                    }
                    if(p.type.ability==Botany.Parasol && round.Warning is >=0 and <1.0f && round.Marked(p.lane,p.row))
                    {
                        skin.Sample(open,(1-round.Warning)/1.5f);
                        continue;
                    }
                    if(p.type.ability==Botany.Starleaf && p.light>0 && p.timer<=p.type.interval-skin.AttackDuration)
                    {
                        skin.Sample(charge,Mathf.Min(.5f,p.light/(2*p.type.duration)));
                        if(p.charged)skin.Signal(signalPaint,1.64f,.37f,false,true);
                        continue;
                    }
                    if(p.recovery>0)
                    {
                        skin.Sample(Recover,1-p.recovery/p.type.duration);
                        continue;
                    }
                    if(p.type.Lobbed && p.type.ability!=Botany.Hazel && p.silenced<=0 &&
                        p.timer>p.type.interval-skin.AttackDuration)
                    {
                        skin.Sample(ActorSkin.Attack,(p.type.interval-p.timer)/skin.AttackDuration);
                        continue;
                    }
                    bool action=p.type.Support || p.type.ability is Botany.Guard or Botany.Houseleek or Botany.Parasol ? p.recoil>0 :
                        p.timer>p.type.interval-skin.AttackDuration;
                    skin.Play(action && p.silenced<=0 ? ActorSkin.Attack : ActorSkin.Idle);
                    continue;
                }
                float recoil = Mathf.Max(0, p.timer - p.type.interval + .18f);
                t.localScale = new Vector3(1, 1 + .03f * Mathf.Sin(p.age * 4) - recoil, 1) * scale;
                t.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(p.age * 3) * 3 + (1f - (float)p.hp / p.type.health) * 24);
            }
            foreach (var shot in round.shots)
            {
                var kind=shot.source ? shot.source.ability : Botany.Seed;
                var go=Show(shot,kind==Botany.Twins ? 1.04f : kind==Botany.Spore ? .61f : kind==Botany.Arrow ? .69f : .79f);
                if(shot.target!=null || shot.boss)
                {
                    float f=Mathf.Clamp01(shot.age/shot.flight);
                    go.transform.position=new Vector3(level.X(shot.lane)+shot.offset*(1-f),round.ShotHeight(shot),shot.z);
                    go.transform.rotation=kind==Botany.Starleaf?Quaternion.Euler(0,176*f,540*f):Quaternion.Euler(360*f,0,65*f);
                    continue;
                }
                if(level.roof)go.transform.position=new Vector3(level.X(shot.lane),round.ShotHeight(shot),shot.z);
                if(kind==Botany.Sundew)
                {
                    go.transform.position+=Vector3.up*((level.roof?0:.42f)+.18f*Mathf.Sin(shot.age*5));
                    continue;
                }
                if(kind==Botany.Arrow) { go.transform.position+=Vector3.left*.29f; continue; }
                if(kind==Botany.Bubble) { go.transform.localScale=Vector3.one*.64f; continue; }
                if(!level.schedule) continue;
                go.transform.position+=Vector3.right*shot.offset;
                Color pigment=kind switch
                {
                    Botany.Frost => new Color(.06f,.94f,13),
                    Botany.Flare => new Color(3,.19f,.04f),
                    Botany.Twins => new Color(1.31f,.08f,12),
                    Botany.Spore => new Color(.025f,3.5f,5.4f),
                    Botany.Ink => new Color(3.9f,.06f,8),
                    _ => Color.white
                };
                pelletColor.SetColor(Pigment,pigment);
                go.GetComponent<Renderer>().SetPropertyBlock(pelletColor);
            }
            foreach (var s in round.drops)
            {
                float fall = s.falling ? Mathf.Max(0, 1.2f - s.age) * 5 : 0;
                var t = Show(s, level.Surface(s.z)+1.13f + fall + .14f * Mathf.Sin(3 * s.age)).transform;
                if(s.nectar){t.localScale=Vector3.one*2.6f;continue;}
                t.localScale=Vector3.one*(s.value<level.pickupValue ? .78f : s.value>level.pickupValue ? 1.2f : 1);
                t.localRotation = Quaternion.Euler(0, 60 * s.age, 45);
            }
            stale.Clear();
            foreach (var a in live.Keys) if (!seen.Contains(a)) stale.Add(a);
            foreach (var a in stale)
            {
                var go = live[a];
                var prefab = a.Prefab(level);
                // A dug-up plant leaves its cell immediately, even when replanted next frame.
                if ((a is Plant { hp: <= 0 } || (a is Walker gone && !round.enemies.Contains(gone))) && go.TryGetComponent<ActorSkin>(out var skin))
                {
                    if(a is Walker dead && dead.type.trait==Trait.Lamp) skin.Lamp(false);
                    skin.Signal(null);
                    skin.Flash(-1);
                    skin.Play(ActorSkin.Death);
                    skin.animator.speed=1;
                    fading.Add((skin, prefab, skin.deathDuration));
                }
                else pools[prefab].Release(go);
                live.Remove(a);
            }
            for (int i = 0; i < level.lanes; i++)
            {
                var mower = mowers[i];
                mower.gameObject.SetActive(!round.spent[i] || round.mowerTime[i] > 0);
                if (round.spent[i])
                    MoveMower(i,Mathf.Lerp(level.mowerAt, level.visibleFrom, 1 - round.mowerTime[i] / 2));
            }
        }
    }
}
