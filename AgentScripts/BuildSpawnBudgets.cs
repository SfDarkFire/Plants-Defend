using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
using Daybreak;

// One-time conversion of the legacy timelines. Re-run only to reset the hand-tunable budgets.
public static class BuildSpawnBudgets
{
    static int Price(Trait t) => t switch
    {
        Trait.Gardener or Trait.Courier => 2,
        Trait.Armour or Trait.Lamp or Trait.Row or Trait.Sweep or Trait.Apiarist => 3,
        Trait.Diver or Trait.Sleeper or Trait.Net or Trait.Bobber or Trait.Brewer or Trait.Riveter => 4,
        Trait.Potter or Trait.Bell or Trait.Organist or Trait.Roofer or Trait.Signalman => 5,
        Trait.Stovemaker => 18,
        _ => throw new ArgumentOutOfRangeException(nameof(t))
    };

    static int Unlock(EnemyType e,int stage,int flags)
    {
        // Later maps in each garden allow a wider opening pool.
        int tier=e.trait switch
        {
            Trait.Gardener or Trait.Courier => 0,
            Trait.Armour or Trait.Lamp or Trait.Row or Trait.Roofer => 1,
            Trait.Potter or Trait.Organist or Trait.Bell or Trait.Net or Trait.Signalman => 3,
            _ => 2
        };
        if(stage>=7) tier--;
        if(stage>=9 && tier>0 && e.spawnCost<=4) tier--;
        return Mathf.Clamp(tier,0,flags-1);
    }

    static SpawnBudget Convert(Wave wave,int stage)
    {
        var baseline=wave.Timeline();
        int n=wave.flags.Length;
        var pool=baseline.Where(a=>a.type.trait!=Trait.Stovemaker).ToArray();
        var plan=new SpawnBudget
        {
            firstAt=baseline[0].delay,
            roster=pool.GroupBy(a=>a.type).Select(g=>new SpawnChoice
            {
                enemy=g.Key, weight=g.Count(), afterFlags=Unlock(g.Key,stage,n)
            }).ToArray(),
            finalGuest=baseline.FirstOrDefault(a=>a.type.trait==Trait.Stovemaker).type,
            grants=new float[n],income=new float[n]
        };
        if(!plan.roster.Any(c=>c.afterFlags==0))throw new Exception(wave.name);
        float mean=pool.Average(a=>(float)a.type.spawnCost);
        float firstMean=pool.Where(a=>Unlock(a.type,stage,n)==0).Average(a=>(float)a.type.spawnCost);
        float firstRate=firstMean*2.38f/(wave.flags[0]-plan.firstAt);
        // In dense encounters shift a larger share into patrols between flags.
        float growth=.62f+.48f*Mathf.InverseLerp(42,94,pool.Length);
        float duration=0;
        for(int i=0;i<n;i++)
            duration+=(1+i*growth)*(wave.flags[i]-(i==0?plan.firstAt:wave.flags[i-1]));
        firstRate=Mathf.Min(firstRate,pool.Length*mean*.39f/duration);
        float flow=0;
        for(int i=0;i<n;i++)
        {
            plan.income[i]=firstRate*(1+i*growth);
            flow+=plan.income[i]*(wave.flags[i]-(i==0?plan.firstAt:wave.flags[i-1]));
        }

        // Match expected head count as the mean price rises with each unlock.
        float normal=0;
        for(int i=0;i<n;i++)
        {
            var unlocked=plan.roster.Where(c=>c.afterFlags<=i).ToArray();
            float price=unlocked.Sum(c=>c.enemy.spawnCost*c.weight)/(float)unlocked.Sum(c=>c.weight);
            normal+=price*Mathf.Lerp(.63f,1.37f,(float)i/(n-1))/n;
        }
        float grants=normal*(pool.Length-.55f-flow/mean);
        for(int i=0;i<n;i++) plan.grants[i]=grants*Mathf.Lerp(.63f,1.37f,(float)i/(n-1))/n;
        if(plan.finalGuest) plan.grants[n-1]+=plan.finalGuest.spawnCost;
        return plan;
    }

    public static string Create()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException();
        var campaign=AssetDatabase.LoadAssetAtPath<GardenCampaign>("Assets/Daybreak/Data/Campaign/FrontYard.asset");
        foreach(var type in campaign.enemies)
        {
            type.spawnCost=Price(type.trait);
            EditorUtility.SetDirty(type);
            AssetDatabase.SaveAssetIfDirty(type);
        }
        int count=0;
        for(int i=0;i<campaign.levels.Length;i++)
        {
            var level=campaign.levels[i];
            if(level.finale)continue;
            var wave=level.schedule;
            wave.budget=Convert(wave,i%10+1);
            EditorUtility.SetDirty(wave);
            AssetDatabase.SaveAssetIfDirty(wave);
            count++;
        }
        return count+" levels, "+campaign.enemies.Length+" enemy prices";
    }
}
