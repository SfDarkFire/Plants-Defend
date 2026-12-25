using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using Daybreak;
using Object=UnityEngine.Object;

public static class DayContent
{
    const string Data="Assets/Daybreak/Data/Campaign/";
    static string folder=Data;
    const string Icons="Assets/Art/Portraits/";
    const string Art="Assets/Art/";
    static T Asset<T>(string path) where T:Object
    {
        var a=AssetDatabase.LoadAssetAtPath<T>(path);
        if(!a)throw new Exception("Missing "+path);
        return a;
    }
    static T Config<T>(string id) where T:ScriptableObject
    {
        var path=folder+id+".asset";
        var value=AssetDatabase.LoadAssetAtPath<T>(path);
        if(!value)
        {
            value=ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(value,path);
        }
        EditorUtility.SetDirty(value);
        return value;
    }
    static void Write(Texture2D tex,string name)
    {
        var path=Icons+name+".png";
        File.WriteAllBytes(path,tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path);
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType=TextureImporterType.Sprite;
        importer.spriteImportMode=SpriteImportMode.Single;
        importer.alphaIsTransparency=true;
        importer.mipmapEnabled=false;
        importer.textureCompression=TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
    }
    static void Icon(string name,Func<float,float,bool> inside)
    {
        var tex=new Texture2D(96,96,TextureFormat.RGBA32,false);
        for(int y=0;y<96;y++)for(int x=0;x<96;x++)
        {
            float alpha=0;
            for(int i=0;i<4;i++)for(int j=0;j<4;j++)
                if(inside((x+.25f*i)/96,(y+.25f*j)/96)) alpha+=1/16f;
            tex.SetPixel(x,y,new Color(1,1,1,alpha));
        }
        tex.Apply();
        Write(tex,name);
    }
    static bool Ring(float x,float y,float a,float b,float r) => (x-a)*(x-a)+(y-b)*(y-b)<r*r;
    static void Portraits(bool night=false)
    {
        if(!AssetDatabase.IsValidFolder("Assets/Art/Portraits"))AssetDatabase.CreateFolder("Assets/Art","Portraits");
        var tmp=EditorSceneManager.NewPreviewScene();
        var last=RenderTexture.active;
        var rt=RenderTexture.GetTemporary(320,320,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB,4);
        try
        {
            var cam=new GameObject("Portrait").AddComponent<Camera>();
            SceneManager.MoveGameObjectToScene(cam.gameObject,tmp);
            cam.scene=tmp;
            cam.enabled=false;
            cam.orthographic=true;
            cam.clearFlags=CameraClearFlags.SolidColor;
            cam.backgroundColor=Color.clear;
            cam.targetTexture=rt;
            var key=new GameObject("Key").AddComponent<Light>();
            SceneManager.MoveGameObjectToScene(key.gameObject,tmp);
            key.type=LightType.Directional;
            key.transform.eulerAngles=new Vector3(42,27,0);
            void Draw(string id,float center,float size,float yaw)
            {
                var asset=Asset<GameObject>(Art+id+"Actor.prefab");
                var actor=(GameObject)PrefabUtility.InstantiatePrefab(asset,tmp);
                actor.transform.rotation=Quaternion.Euler(0,yaw,0);
                cam.orthographicSize=size;
                cam.transform.rotation=Quaternion.Euler(6,0,0);
                cam.transform.position=new Vector3(0,center,0)-cam.transform.forward*6;
                cam.Render();
                RenderTexture.active=rt;
                var tex=new Texture2D(320,320,TextureFormat.RGBA32,false);
                tex.ReadPixels(new Rect(0,0,320,320),0,0);
                tex.Apply();
                Object.DestroyImmediate(actor);
                Write(tex,id);
            }
            if(night)
            {
                Draw("Mooncap",.78f,.828f,172);
                Draw("Spore",.723f,.744f,162);
                Draw("Inkcap",.751f,.781f,169);
                Draw("Shieldcap",.693f,.77f,167);
                Draw("Floatbud",.313f,.79f,166);
                Draw("Lamplighter",1.635f,.729f,198);
                Draw("Sleepwalker",1.598f,.776f,195);
                Draw("Bellringer",1.578f,.832f,206);
                cam.targetTexture=null;
                return;
            }
            Draw("Halo",1.17f,.8f,164);
            Draw("Pod",.83f,.79f,145);
            Draw("Bastion",.717f,.76f,168);
            Draw("Chime",.934f,.719f,166);
            Draw("Ember",1.01f,.78f,167);
            Draw("Thorn",.51f,.769f,163);
            Draw("Duet",.973f,.78f,172);
            Draw("Gardener",1.67f,.65f,202);
            Draw("Rivets",1.593f,.712f,202);
            Draw("Courier",1.667f,.687f,202);
            Draw("Apiarist",1.61f,.765f,202);
            Draw("Potter",1.807f,.82f,202);
            cam.targetTexture=null;
        }
        finally
        {
            RenderTexture.active=last;
            RenderTexture.ReleaseTemporary(rt);
            EditorSceneManager.ClosePreviewScene(tmp);
        }
        Icon("Pennant",(x,y)=>x>.164f && ((x<.277f && y<.95f) || (x<.927f && Math.Abs(y-.674f)<.303f*(.93f-x)/.68f)));
        Icon("Lock",(x,y)=> (x>.183f && x<.817f && y>.084f && y<.552f) ||
            y>=.49f && Ring(x,y,.5f,.63f,.253f) && !Ring(x,y,.5f,.63f,.132f));
        Icon("Check",(x,y)=> x>.053f && x<.964f && Math.Abs(y-.223f-Math.Abs(x-.364f))<.122f);
        Icon("Dew",(x,y)=>Ring(x,y,.50f,.386f,.334f) ||
            (y>.4f && y<1 && Math.Abs(.5f-x)<.674f*(1-y)));
        Icon("Circle",(x,y)=>Ring(x,y,.5f,.5f,.496f));
    }

    static PlantType Plant(string id,string name,string desc,Botany ability,int cost,int hp,int power,float rate,
                           float radius=0,float duration=0,float factor=1)
    {
        var p=Config<PlantType>(id);
        p.title=name;p.description=desc;p.ability=ability;
        p.prefab=Asset<GameObject>(Art+id+"Actor.prefab");
        p.portrait=Asset<Sprite>(Icons+id+".png");
        p.price=cost;p.health=hp;p.damage=power;p.interval=rate;
        p.radius=radius;p.duration=duration;p.factor=factor;p.firstProduction=12;
        return p;
    }
    static EnemyType Enemy(string id,string name,string desc,Trait trait,int hp,int armour,float speed,int bite,
                            float boost=1,float range=0,int splash=0)
    {
        var e=Config<EnemyType>(id);
        e.title=name;e.description=desc;e.trait=trait;
        e.prefab=Asset<GameObject>(Art+id+"Actor.prefab");
        e.portrait=Asset<Sprite>(Icons+id+".png");
        e.health=hp;e.armor=armour;e.speed=speed;e.bite=bite;e.biteDelay=.95f;e.reach=1.62f;
        e.boost=boost;e.radius=range;e.splash=splash;
        return e;
    }

    // Five columns per event. A star marks a flag. Slash separates ranks in a group.
    // D gardener, R plated, C courier, A apiarist, P potter.
    static readonly string[] scores={
        "12:..D.. 29:..D.. 46:.D... 63*:.DD../..D.. 81:...D. 94:.D... 111*:.DDD./.D.D.",
        "12:..D.. 28:.D... 44:..R.. 61*:.DDD./..D.. 74:...D. 90:.R... 105:..D.. 122*:.DRD./.D.D.",
        "12:..D.. 26:.D... 41:...D. 55*:.DRD./.D... 74:D.... 88:....D 104*:DD.DD/..R.. 121:.D... 137*:DRDDD/..D.D",
        "12:..D.. 25:..C.. 39:...D. 56*:.DCR./..D.. 71:.D... 84:....C 98*:D.RDD/.C.D. 114:D.... 128:..C.. 143*:DRDCD/..R.D",
        "11:..D.. 23:.D... 37:...C. 51*:.DRD./.D.C. 67:D.... 79:....D 94*:CDRDC/.D.D. 112:..R.. 124:D.... 139*:DRDRD/CD.DC 151:...C. 166*:R.D.R/.DCD.",
        "11:..D.. 22:.C... 36:...D. 51*:.RCD./..D.D 66:D.... 78:..C.. 91*:RDDCR/.C.D. 104:.D... 119:...R. 132*:DCRCD/RD.DR 149:....C 162:..D.. 177*:CRDRC/DDCDD",
        "12:..D.. 23:.D... 36:...C. 49*:.DAD./..D.D 64:D.... 76:.R... 89*:CDADR/..DD. 105:...C. 116:....D 132*:ADRDC/DR.CD 144:..R.. 157:.C... 172*:RCAAR/DDDDD/..C..",
        "11:..D.. 23:...C. 36:.D... 49*:D.RA./.DDC. 63:....C 76:D.... 91*:ADCRD/DD.AR 106:..C.. 118:R.... 133*:CRARC/DDCDD 146:.D... 158:...C. 169:....A 182*:RADAR/DCDCD/.R.R.",
        "10:..D.. 21:.C... 33:...D. 47*:.RAR./.DDD. 61:....C 73:D.... 86*:ADRDA/DD.CD/.C... 99:..R.. 110:...C. 125*:CCARC/DRDDD/.D.R. 138:....D 149:A.... 162:.C... 176*:RARAR/DDCDD/CR.RC",
        "11:..D.. 22:...C. 35:.D... 51*:.DPD./.D.C. 67:D.... 78:....C 91*:ADCDA/DRPRD 106:.C... 117:...A. 132*:PRARP/DDDCD/.C.C. 148:..R.. 158:....C 170:A.... 185*:APCPA/DDADD/RDPRD/.C.C."
    };
    public static string DataOnly()
    {
        Icon("Arrow",(x,y)=> y<.98f && Mathf.Abs(x-.5f)<.54f*(.98f-y) && y>.303f-.57f*Mathf.Abs(x-.5f));
        if(!AssetDatabase.IsValidFolder("Assets/Daybreak/Data/Campaign"))
            AssetDatabase.CreateFolder("Assets/Daybreak/Data","Campaign");
        var c=Config<GardenCampaign>("FrontYard");
        var nightsInstalled=c.levels!=null && c.levels.Length==20;
        c.saveKey="Daybreak.FrontYard.1";
        var plants=new[]{
            Plant("Halo","Златоцвет","Даёт 20 энергии каждые 18 с",Botany.Light,40,65,0,18),
            Plant("Pod","Стручок","Стреляет раз в 2 с",Botany.Seed,60,90,20,2),
            Plant("Bastion","Каштан-страж","Сдерживает врагов на линии",Botany.Guard,40,420,0,1),
            Plant("Chime","Звонница","Замедляет цель на 3 с",Botany.Frost,80,85,18,2.4f,0,3,.48f),
            Plant("Ember","Искринка","Бьёт по группе на линии",Botany.Flare,100,80,36,3.2f,3.8f),
            Plant("Thorn","Колючник","Колет всех вблизи",Botany.Thorns,60,170,26,1.05f,3.35f),
            Plant("Duet","Сливовая пара","Два семени за залп",Botany.Twins,100,100,20,1.8f)
        };
        c.starters=plants.Take(2).ToArray();
        c.enemies=new[]{
            Enemy("Gardener","Садовник","Идёт по прямой",Trait.Gardener,60,0,1.32f,18),
            Enemy("Rivets","Латник","Сначала теряет броню",Trait.Armour,60,90,1.12f,18),
            Enemy("Courier","Почтальон","Бежит до попадания",Trait.Courier,55,0,1.86f,14,1.49f),
            Enemy("Apiarist","Пасечник","Ускоряет соседей",Trait.Apiarist,90,0,1.19f,20,1.34f,4.6f),
            Enemy("Potter","Гончар","Бьёт по двум клеткам",Trait.Potter,135,125,.93f,34,1,0,16)
        };
        var titles=new[]{"Первая грядка","Железный жилет","От края до края","Срочная почта","С двух сторон",
            "Двойная смена","Гул за оградой","Рой на дороге","Час пик","Глиняная гвардия"};
        var kit=Asset<YardLevel>("Assets/Daybreak/Data/Day/FrontYardDay.asset");
        c.levels=new YardLevel[10];
        for(int i=0;i<10;i++)
        {
            string key=(i+1).ToString("00");
            var l=c.levels[i]=Config<YardLevel>("Day"+key);
            l.title=titles[i];l.plants=plants;l.mower=kit.mower;l.sun=kit.sun;l.shot=kit.shot;
            l.marker=AssetDatabase.LoadAssetAtPath<GameObject>(Art+"Brackets.prefab") ?? kit.marker;
            l.startEnergy=100;l.firstSky=10;l.skyPeriod=12;l.lifetime=10;
            l.reward=i%2==1?plants[2+i/2]:null;
            var schedule=l.schedule=Config<Wave>("Spawns"+key);
            var events=new List<Arrival>();
            var flags=new List<float>();
            // Double the opening wait without compressing the rest of the encounter.
            int extraSetup=int.Parse(scores[i].Split(':')[0]);
            foreach(string item in scores[i].Split(' '))
            {
                var parts=item.Split(':');
                int time=int.Parse(parts[0].TrimEnd('*'));
                // Leave room to cover the outer lanes before the first boosted group.
                if(i>=6 && time>=38) time+=6;
                time+=extraSetup;
                if(parts[0].EndsWith("*")) flags.Add(time);
                int rank=0;
                foreach(var formation in parts[1].Split('/'))
                {
                    if(formation.Length!=5)throw new Exception(item);
                    for(int j=0;j<5;j++)
                    {
                        if(formation[j]=='.') continue;
                        var type=c.enemies["DRCAP".IndexOf(formation[j])];
                        events.Add(new Arrival{delay=time+rank*2.85f,lane=j,type=type,count=1});
                    }
                    rank++;
                }
            }
            schedule.arrivals=events.ToArray();schedule.flags=flags.ToArray();
        }
        if(nightsInstalled) return NightData();
        AssetDatabase.SaveAssets();
        return string.Join(", ",c.levels.Select(l=>l.title+" "+l.schedule.arrivals.Length));
    }
    // Each column is a formation lane. The five lanes are remapped independently
    // of the asset on each attempt. L lamp, S sleeper, B bell.
    static readonly string[] nights={
        "26:..D.. 42:.D... 56:...D. 70*:.DRD./..D.. 84:D.... 97:....D 111*:DDDDD/.C.D. 128:..R.. 144*:RCDDR/D.D.D",
        "26:..D.. 41:...D. 55:.D... 69*:.RCD./.D.D. 86:....D 99:D.... 113*:DRDRD/.DCD. 128:....C 140:.R... 153*:RDRCR/CD.DD",
        "25:..D.. 39:.D... 53:...C. 68*:.DRR./.DCD. 83:D.... 96:....D 111*:DRARD/DCD.D 125:.C... 137:..R.. 149:....C 164*:RDACR/DRDRD/.C.D.",
        "26:..L.. 40:...D. 54:.D... 68*:.RLD./.D.C. 81:....C 94:D.... 108*:LRDCL/DR.DD 121:..R.. 134:.L... 149*:DCLRD/RDDLD 161:....C 175*:RLRDL/DCCDD",
        "25:..D.. 39:.L... 53:...C. 67*:.LDR./.RCD. 81:D.... 93:....L 107*:RLDRL/DACDD 119:..C.. 131:.R... 145*:DALRD/RC.DL/..C.. 158:....A 171*:LRARL/DDCCD/.L.R.",
        "25:..D.. 38:...C. 51:.L... 65*:.RLR./.CDC. 79:D.... 92:....L 105*:LDRCL/RADDD/.D.C. 117:.L... 130:..P.. 144*:RLDPR/DCRDD/..L.. 158:A.... 172:....C 186*:LRAPL/RDRDR/D.C.D",
        "24:..D.. 38:.S... 51:...D. 65*:.LSD./.DCR. 77:....C 90:S.... 103*:SRDCL/DRLDS/.D.D. 116:..R.. 129:.S... 142*:LSDRS/RDALD/.DCD. 155:....L 167:A.... 180*:LSRSL/DRLRD/CCDCC",
        "24:..L.. 37:...D. 49:.C... 64*:.SLR./.DRS. 77:....S 89:D.... 103*:DLSRA/SRDLD/D.C.C 115:.R... 127:..P.. 141*:SPARS/RDCLD/C.D.C 153:L.... 166:....S 179*:ALSLP/RDSDR/DDADD/.C.C.",
        "24:..D.. 37:.L... 49:...S. 63*:.RSL./.LDC./..D.. 76:C.... 88:....S 104*:LRASR/DLSRD/.D.D. 118:..P.. 131:.A... 145*:SPRPL/RALAS/DS.DD 158:....C 170:S.... 182:...L. 196*:PSLSP/RARAR/SLDLS/CC.CC",
        "26:..B.. 39:...L. 52:.S... 66*:.LBR./.DSC./.D.D. 79:D.... 91:....S 106*:RBSBL/DRALD/.C.C. 120:..P.. 133:....B 147*:SPLPR/BLADD/RDSRD/.C.C. 161:....S 174:A.... 185:..B.. 201*:BLPLB/RSASR/SLBLS/DRDRD/.C.C."
    };
    public static string NightData()
    {
        if(EditorApplication.isPlaying || SceneManager.GetActiveScene().isDirty) throw new Exception("Clean editor required");
        Portraits(true);
        var c=Config<GardenCampaign>("FrontYard");
        var day=c.levels.Take(10).ToArray();
        var kit=day[0];
        folder="Assets/Daybreak/Data/Night/";
        try
        {
            var moon=Plant("Mooncap","Лунник","10 энергии, через 50 с даёт 30",Botany.Light,40,65,0,18);
            moon.matureAfter=50;
            var spore=Plant("Spore","Споромёт","Три споры в пределах 8 м",Botany.Spore,50,80,16,2.1f,8);
            spore.secondDelay=.15f;
            var ink=Plant("Inkcap","Чернильник","Метка на 5 с, урон +50%",Botany.Ink,70,80,12,2.75f,0,5,1.5f);
            var shield=Plant("Shieldcap","Щитовик","Щит на 3 с каждые 9 с",Botany.Shield,60,345,0,9,0,3);
            var pad=Plant("Floatbud","Плавунок","Опора для посадки на воде",Botany.Float,20,110,0,1);
            var rewards=new[]{moon,spore,ink,shield,pad};
            c.catalog=kit.plants.Concat(rewards).ToArray();
            var lamp=Enemy("Lamplighter","Фонарщик","Гасит первый удар",Trait.Lamp,95,0,1.34f,19);
            var sleeper=Enemy("Sleepwalker","Лунатик","Рывок без подушки",Trait.Sleeper,90,60,1.12f,22,2.65f);
            sleeper.duration=2.2f;
            var bell=Enemy("Bellringer","Звонарь","Прерывает атаку",Trait.Bell,245,0,.98f,26,1,7.5f);
            bell.duration=2.1f;
            bell.ringInterval=6;
            c.enemies=c.enemies.Take(5).Concat(new[]{lamp,sleeper,bell}).ToArray();
            var titles=new[]{"Первые сумерки","Лунная роса","Бархатная тропа","Огонёк за оградой","Цепочка огней",
                "Тени на траве","Сонный гость","Тихий час","До рассвета","Последний звон"};
            var levels=new List<YardLevel>(day);
            for(int i=0;i<10;i++)
            {
                var l=Config<YardLevel>("Night"+(11+i));
                levels.Add(l);
                l.night=true;
                l.title=titles[i];
                l.mower=kit.mower;l.shot=kit.shot;l.marker=kit.marker;l.sun=kit.sun;
                l.skyPeriod=0;l.firstSky=0;l.lifetime=10;
                l.startEnergy=i<2 ? 180 : i<6 ? 200 : i<8 ? 220 : i==8 ? 240 : 260;
                l.reward=i%2==1 ? rewards[i/2] : null;
                // Keep both generators and a long-range starter in the suggested hand.
                l.plants=new[]{0,1,7,8,9,10,6,3,2,4,5}.Select(j=>c.catalog[j]).ToArray();
                var table=l.schedule=Config<Wave>("Spawns"+(11+i));
                var list=new List<Arrival>();
                var flags=new List<float>();
                foreach(string entry in nights[i].Split(' '))
                {
                    var pair=entry.Split(':');
                    int at=int.Parse(pair[0].TrimEnd('*'));
                    if(pair[0].EndsWith("*")) flags.Add(at);
                    int rank=0;
                    foreach(string line in pair[1].Split('/'))
                    {
                        if(line.Length!=5)throw new Exception(entry);
                        for(int lane=0;lane<5;lane++)
                        {
                            if(line[lane]=='.') continue;
                            var foe=c.enemies["DRCAPLSB".IndexOf(line[lane])];
                            list.Add(new Arrival{delay=at+2.85f*rank,lane=lane,type=foe,count=1});
                        }
                        rank++;
                    }
                }
                table.flags=flags.ToArray();
                table.arrivals=list.ToArray();
            }
            c.levels=levels.ToArray();
            AssetDatabase.SaveAssets();
            return string.Join(", ",c.levels.Skip(10).Select(l=>l.title+" "+l.schedule.arrivals.Length));
        }
        finally { folder=Data; }
    }

    public static string Bake()
    {
        if(EditorApplication.isPlaying || SceneManager.GetActiveScene().isDirty) throw new Exception("Clean editor required");
        Portraits();
        return DataOnly();
    }
}
