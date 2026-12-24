using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace Daybreak
{
    // One pool for each prefab. Gameplay objects never retain a reference to a recycled view.
    public sealed class YardView
    {
        readonly Dictionary<GameObject, ObjectPool<GameObject>> pools = new();
        readonly Dictionary<Actor, GameObject> live = new();
        readonly List<Actor> stale = new();
        readonly HashSet<Actor> seen = new();
        readonly YardLevel level;
        readonly Transform root;
        readonly Transform[] mowers;
        public readonly GameObject marker;

        public YardView(YardLevel level, Transform root)
        {
            this.root = root;
            this.level = level;
            marker = Object.Instantiate(level.marker, root);
            mowers = new Transform[level.lanes];
            for (int i = 0; i < level.lanes; ++i)
                mowers[i] = Object.Instantiate(level.mower, root).transform;
            Reset();
        }

        public void Reset()
        {
            marker.SetActive(false);
            foreach (var pair in live) pools[pair.Key.Prefab(level)].Release(pair.Value);
            live.Clear();
            seen.Clear();
            stale.Clear();
            for (int i = 0; i < level.lanes; ++i)
            {
                mowers[i].gameObject.SetActive(true);
                mowers[i].position = new Vector3(level.X(i), 0, level.mowerAt - .5f);
            }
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
                        go => go.SetActive(true), go => go.SetActive(false), go => Object.Destroy(go));
                    pools.Add(prefab, pool);
                }
                live.Add(a, item = pool.Get());
            }
            item.transform.SetPositionAndRotation(new Vector3(level.X(a.lane), height, a.z), Quaternion.identity);
            item.transform.localScale = Vector3.one;
            return item;
        }

        public void Draw(Battle round)
        {
            seen.Clear();
            foreach (var e in round.enemies)
            {
                // Spawn is fully concealed. The front veil hides the transition into view.
                if (e.z > level.visibleFrom + 1.6f) continue;
                float swing = Mathf.Sin(e.age * 7.5f);
                var t = Show(e, Mathf.Abs(swing) * .06f).transform;
                t.localRotation = Quaternion.Euler(e.hit > 0 ? 13 : e.biting ? -14 : -4, 0, swing * 4);
                t.Find("LeftFoot").localRotation = Quaternion.Euler(28 * swing, 0, 0);
                t.Find("RightFoot").localRotation = Quaternion.Euler(-28 * swing, 0, 0);
                if (e.type.armor > 0) t.Find("Plates").gameObject.SetActive(e.armor > 0);
            }
            foreach (var p in round.plants)
            {
                var t = Show(p, 0).transform;
                float scale = Mathf.Min(1, .2f + p.age * 4);
                float recoil = Mathf.Max(0, p.timer - p.type.interval + .18f);
                t.localScale = new Vector3(1, 1 + .03f * Mathf.Sin(p.age * 4) - recoil, 1) * scale;
                t.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(p.age * 3) * 3 + (1f - (float)p.hp / p.type.health) * 24);
            }
            foreach (var shot in round.shots) Show(shot, 1.15f);
            foreach (var s in round.drops)
            {
                float fall = s.falling ? Mathf.Max(0, 1.2f - s.age) * 5 : 0;
                var t = Show(s, 1.13f + fall + .14f * Mathf.Sin(3 * s.age)).transform;
                t.localRotation = Quaternion.Euler(0, 60 * s.age, 45);
            }
            stale.Clear();
            foreach (var a in live.Keys) if (!seen.Contains(a)) stale.Add(a);
            foreach (var a in stale)
            {
                pools[a.Prefab(level)].Release(live[a]);
                live.Remove(a);
            }
            for (int i = 0; i < mowers.Length; i++)
            {
                var mower = mowers[i];
                mower.gameObject.SetActive(!round.spent[i] || round.mowerTime[i] > 0);
                if (round.spent[i])
                    mower.position = new Vector3(level.X(i), 0, Mathf.Lerp(level.mowerAt, level.visibleFrom, 1 - round.mowerTime[i] / 2));
            }
        }
    }
}
