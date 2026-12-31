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
    // Use the prefabs referenced by the approved room. Resolve once in the editor,
    // never load the review scene or search for assets on the player's machine.
    static readonly Lazy<Dictionary<string,GameObject>> cast=new(()=>AssetDatabase
        .GetDependencies("Assets/Scenes/DaylightReview.unity")
        .Where(p=>p.EndsWith("Actor.prefab")).Select(p=>Asset<GameObject>(p))
        .ToDictionary(g=>g.name));
    static GameObject Actor(string id)=>cast.Value[id+"Actor"];
    const string Props=Art+"CampaignProps/";

    public static string AdoptGallery()
    {
        if(EditorApplication.isPlaying || SceneManager.GetActiveScene().isDirty)throw new Exception("Clean editor required");
        var c=Asset<GardenCampaign>(Data+"FrontYard.asset");
        var kinds=c.catalog.Cast<ScriptableObject>().Concat(c.enemies).ToArray();
        if(kinds.Length!=cast.Value.Count || kinds.Distinct().Count()!=kinds.Length ||
            kinds.Any(k=>EditorUtility.IsDirty(k) || !Actor(k.name).GetComponent<ActorSkin>().animator))
            throw new Exception("Check campaign, gallery and unsaved asset changes");
        if(!AssetDatabase.IsValidFolder(Props.TrimEnd('/')))AssetDatabase.CreateFolder("Assets/Art","CampaignProps");
        CrossingClips(c.enemies.Take(5));
        foreach(var p in c.catalog)
        {
            p.prefab=Actor(p.name);
            if(p.Lobbed)
            {
                string joint=p.ability switch {Botany.Rowan=>"Berry0",Botany.Hazel=>"Nut",_=>"Shot"};
                p.projectile=Payload(p.prefab,p.name,joint,"Shot",Props);
                ReleasePoints(p);
            }
            if(p.ability==Botany.Sundew)p.projectile=Payload(p.prefab,p.name,"Dew","Shot",Props);
            if(p.ability==Botany.Lungwort)p.projectile=Payload(p.prefab,p.name,"Nectar","Drop",Props);
            EditorUtility.SetDirty(p);
            AssetDatabase.SaveAssetIfDirty(p);
        }
        foreach(var e in c.enemies)
        {
            e.prefab=Actor(e.name);
            if(e.trait==Trait.Riveter)e.plate=Payload(e.prefab,e.name,"Plate2","Plate",Props);
            EditorUtility.SetDirty(e);
            AssetDatabase.SaveAssetIfDirty(e);
        }
        return $"{c.catalog.Length} plants, {c.enemies.Length} enemies, {c.levels.Length} levels";
    }

    public static void GalleryPortraits()
    {
        if(EditorApplication.isPlaying || SceneManager.GetActiveScene().isDirty)throw new Exception("Clean editor required");
        Portraits(charactersOnly:true);
        Portraits(night:true);
        Portraits(pool:true);
        Portraits(mist:true);
        Portraits(roof:true);
        Portraits(moon:true);
    }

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
    static void Portraits(bool night=false,bool pool=false,bool mist=false,bool roof=false,bool moon=false,bool charactersOnly=false)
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
                var asset=Actor(id);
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
            if(moon)
            {
                Draw("Starleaf",.922f,1.022f,174);
                Draw("Sparkcone",.79f,.908f,170);
                Draw("Pomegranate",.939f,1.05f,167);
                Draw("Parasol",.77f,.947f,171);
                Draw("Lungwort",.762f,.904f,178);
                Draw("Riveter",1.56f,.89f,159);
                Draw("Signalman",1.52f,.83f,162);
                // The boss keeps his original portrait.
                cam.targetTexture=null;
                return;
            }
            if(roof)
            {
                Draw("Rowan",.81f,.902f,171);
                Draw("ResinPine",.886f,.981f,168);
                Draw("Houseleek",.336f,.82f,169);
                Draw("Thistle",1.015f,1.125f,176);
                Draw("Firepoppy",.843f,.964f,168);
                Draw("Roofer",1.56f,.76f,159);
                Draw("Sweep",1.585f,.808f,191);
                Draw("Stovemaker",2.91f,1.577f,165);
                cam.targetTexture=null;
                return;
            }
            if(mist)
            {
                Draw("Sundew",.759f,.886f,170);
                Draw("Cattail",.733f,.958f,176);
                Draw("Windflower",.974f,1.052f,172);
                Draw("Hazel",.764f,.842f,161);
                Draw("Rootpot",.324f,.953f,178);
                Draw("MistBrewer",1.56f,.793f,145);
                Draw("Bobber",1.54f,.838f,191);
                Draw("Organist",1.486f,.812f,158);
                cam.targetTexture=null;
                return;
            }
            if(pool)
            {
                Draw("Arrowleaf",.83f,1.03f,155);
                Draw("Bladderwort",.796f,.937f,166);
                Draw("Pitcher",.75f,.89f,195);
                Draw("Thunderpear",.907f,1.021f,176);
                Draw("Physalis",.858f,.95f,160);
                Draw("Oarsman",1.635f,.873f,197);
                Draw("Diver",1.631f,.88f,198);
                Draw("Skimmer",1.61f,.929f,163);
                cam.targetTexture=null;
                return;
            }
            if(night)
            {
                Draw("Mooncap",.78f,.828f,172);
                Draw("Spore",.822f,.988f,162);
                Draw("Inkcap",.79f,.89f,169);
                Draw("Shieldcap",.746f,.836f,167);
                Draw("Floatbud",.313f,.841f,166);
                Draw("Lamplighter",1.676f,.79f,198);
                Draw("Sleepwalker",1.657f,.864f,195);
                Draw("Bellringer",1.612f,.935f,206);
                cam.targetTexture=null;
                return;
            }
            Draw("Halo",1.04f,1.092f,164);
            Draw("Pod",.80f,.92f,145);
            Draw("Bastion",.75f,.82f,168);
            Draw("Chime",.85f,.935f,166);
            Draw("Ember",.928f,1.018f,167);
            Draw("Thorn",.53f,.928f,163);
            Draw("Duet",.925f,.89f,172);
            Draw("Gardener",1.72f,.731f,202);
            Draw("Rivets",1.649f,.767f,202);
            Draw("Courier",1.667f,.687f,202);
            Draw("Apiarist",1.65f,.786f,202);
            Draw("Potter",1.87f,.9f,202);
            cam.targetTexture=null;
        }
        finally
        {
            RenderTexture.active=last;
            RenderTexture.ReleaseTemporary(rt);
            EditorSceneManager.ClosePreviewScene(tmp);
        }
        if(charactersOnly)return;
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
        p.prefab=Actor(id);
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
        e.prefab=Actor(id);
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
        var poolInstalled=c.levels!=null && c.levels.Length>=30;
        var nightsInstalled=c.levels!=null && c.levels.Length>=20;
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
        if(poolInstalled) { NightData();return PoolData(); }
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
        bool poolInstalled=c.levels.Length>=30;
        var day=c.levels.Take(10).ToArray();
        var kit=day[0];
        folder="Assets/Daybreak/Data/Night/";
        try
        {
            var moon=Plant("Mooncap","Лунник","10 энергии, через 50 с даёт 30",Botany.Light,40,65,0,18);
            moon.matureAfter=50;
            var spore=Plant("Spore","Споромёт","Три споры на 8 м",Botany.Spore,50,80,16,2.1f,8);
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
            if(poolInstalled) { folder=Data;return PoolData(); }
            return string.Join(", ",c.levels.Skip(10).Select(l=>l.title+" "+l.schedule.arrivals.Length));
        }
        finally { folder=Data; }
    }

    // Slots 3 and 4 are water. O oarsman, V diver, N net. A slash separates ranks.
    static readonly string[] poolScores={
        "26:..D... 40:....D. 53:.D.... 68*:D.DD.D/.D..D. 83:...D.. 95:....R. 111*:DDDDDD/..DD.. 126:.....C 141:.R.... 154*:DRDDRD/DDD.DD",
        "26:...D.. 38:.....C 51:R..... 66*:DRDD.D/.D..RD 79:..D... 91:.C.... 106*:DDDDRD/R.DD.C 120:....A. 132:...D.. 145:D..... 159*:DRDDRC/DDDDDD/..DD..",
        "26:.C.... 37:..D... 49:....R. 63*:CDDDRD/R.DD.D 77:...D.. 90:A..... 103*:DRDDRC/ACDDDD 116:.C.... 131:....R. 142:.....A 157*:RDDDDR/CADDDC/DRDDRD",
        "25:..O... 38:R..... 49:...D.. 68*:.CDORD/DDD.DD 81:....C. 91:...O.. 104*:DDODRA/RDDDDC 116:.O.... 127*:RDOOCD/CCDDDR 140:..D... 152:.....R 167*:RCDOAD/DDODRR/..DD..",
        "25:...O.. 37:.A.... 53:....C. 71*:DRODDC/R.DD.R 84:..O... 96:.....C 109*:CAOORR/RDDDDC/..D... 122:R..... 136*:RDOOCA/CDDDDR 148:.O.... 160:...O.. 175*:AROORC/CRDDCD/RDOODR",
        "25:....A. 36:..O... 51:.....C 69*:RCOODD/DDDDRR 82:.R.... 93:...D.. 105*:CAOORD/RDDDCA/..DO.. 117:.....P 132*:RDOOAR/CCDDRD/..OD.. 146:.C.... 157:..O... 171*:PADOCP/RCOODR/DRDDAC/..DO..",
        "25:..V... 36:.....R 50:.C.... 68*:DCOVAD/RDDDRC 81:...V.. 94:....P. 106*:PRVODA/ACDORC/D.DD.D 121:.A.... 135*:RDOVRP/CDDDAR/.DVO.D 149:..V... 161:C..... 177*:RCVOPR/AROVCD/PDODRC/.CDD.D",
        "24:...V.. 35:R..... 50:....A. 68*:CAVORD/RDODRC/..DD.. 81:..O... 94:.P.... 107*:RPVVAR/ACOOCR/DRDDDD 123:.....A 137*:APOVCR/RCVORD/RDDDDC 152:..V... 164:.C.... 181*:PRVOPA/RCOVAR/ACVDCP/RDODRC",
        "24:..V... 34:.C.... 52:.....P 72*:RCVORA/APDDRC/.DODD. 84:...O.. 97:....R. 110*:APVVCR/RCVORP/CAOODR/.DDD.. 125:.P.... 140*:RCVOPA/PAOVCR/RRVODD/..DD.. 155:...V.. 167:A..... 184*:PAVVCR/AROVCP/PCVORA/CRDORD/.DODD.",
        "24:.N.... 35:..V... 55:....C. 78*:NRVORC/APOVCR/DRDDND 91:...O.. 104:.....N 117*:APVVNR/NCOOAP/RCVDRD/CDDDDC 133:.P.... 148*:RNVOPA/PCOVNR/ARVVDC/DRDDRD 163:...V.. 175:N..... 192*:PNVVNP/AROVCA/CPVONR/NRDVPC/CROODR"
    };

    static GameObject PoolProjectile(string name,bool bubble)
    {
        GameObject item;
        if(bubble)
        {
            item=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Object.DestroyImmediate(item.GetComponent<Collider>());
        }
        else
        {
            item=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));
            item.GetComponent<MeshFilter>().sharedMesh=Asset<GameObject>(Art+"Neighborhood/WaterDart.fbx")
                .GetComponentInChildren<MeshFilter>().sharedMesh;
        }
        item.name=name;
        item.GetComponent<Renderer>().sharedMaterial=Asset<Material>(Art+(bubble?"DewBubble":"Orchard")+".mat");
        item.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        var prefab=PrefabUtility.SaveAsPrefabAsset(item,Art+name+".prefab");
        Object.DestroyImmediate(item);
        return prefab;
    }

    // The oar reaches the floor before a boot on part of the climb. Bake the vertical
    // correction once using the common boots of the five walkers, without the oar.
    static void GroundSteps(Animator source,AnimationClip clip)
    {
        var scene=EditorSceneManager.NewPreviewScene();
        var mesh=new Mesh();
        try
        {
            var obj=(GameObject)PrefabUtility.InstantiatePrefab(source.transform.root.gameObject,scene);
            var body=obj.GetComponentsInChildren<SkinnedMeshRenderer>().Single(r=>r.name!="Plates");
            var animator=obj.GetComponent<ActorSkin>().animator;
            var root=animator.transform.Find("Rig/Root");
            int frames=Mathf.RoundToInt(clip.length*clip.frameRate);
            var keys=new Keyframe[frames+1];
            for(int i=0;i<=frames;i++)
            {
                float t=i/clip.frameRate;
                clip.SampleAnimation(animator.gameObject,t);
                body.BakeMesh(mesh);
                var matrix=body.transform.localToWorldMatrix;
                float floor=mesh.vertices.Min(v=>matrix.MultiplyPoint3x4(v).y);
                float rise=root.parent.InverseTransformVector(Vector3.up*floor).z;
                keys[i]=new Keyframe(t,root.localPosition.z-rise);
            }
            var curve=new AnimationCurve(keys);
            for(int i=0;i<keys.Length;i++)
            {
                AnimationUtility.SetKeyLeftTangentMode(curve,i,AnimationUtility.TangentMode.ClampedAuto);
                AnimationUtility.SetKeyRightTangentMode(curve,i,AnimationUtility.TangentMode.ClampedAuto);
            }
            AnimationUtility.SetEditorCurve(clip,EditorCurveBinding.FloatCurve("Rig/Root",typeof(Transform),"m_LocalPosition.z"),curve);
        }
        finally { Object.DestroyImmediate(mesh);EditorSceneManager.ClosePreviewScene(scene); }
    }

    // The daylight crew has the same lower-body rig. Only copy shared bones, never
    // the oarsman's arm/prop translations. Keep these clips on the five controllers.
    static void CrossingClips(IEnumerable<EnemyType> enemies)
    {
        var clips=Actor("Oarsman").GetComponent<ActorSkin>().animator.runtimeAnimatorController.animationClips;
        var crew=enemies.Select(e=>Actor(e.name).GetComponent<ActorSkin>().animator).ToArray();
        foreach(var name in new[]{"Climb","Descend"})
        {
            var original=clips.Single(c=>c.name==name);
            var path=Art+"Daylight/"+name+".anim";
            var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if(!clip) AssetDatabase.CreateAsset(clip=new AnimationClip(),path);
            clip.ClearCurves();
            clip.frameRate=original.frameRate;
            var bindings=AnimationUtility.GetCurveBindings(original)
                .Where(b=>crew.All(a=>a.transform.Find(b.path)))
                .Where(b=>!b.path.Contains("/Arm_") || b.propertyName.Contains("Rotation")).ToArray();
            AnimationUtility.SetEditorCurves(clip,bindings,bindings.Select(b=>AnimationUtility.GetEditorCurve(original,b)).ToArray());
            GroundSteps(crew[0],clip);
            var settings=AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime=true;
            AnimationUtility.SetAnimationClipSettings(clip,settings);
            EditorUtility.SetDirty(clip);
            AssetDatabase.SaveAssetIfDirty(clip);
            foreach(var a in crew)
            {
                var ctrl=(UnityEditor.Animations.AnimatorController)a.runtimeAnimatorController;
                var sm=ctrl.layers[0].stateMachine;
                var state=sm.states.Select(s=>s.state).FirstOrDefault(s=>s.name==name) ??
                    sm.AddState(name,new Vector3(535,name=="Climb"?50:130,0));
                state.motion=clip;
                EditorUtility.SetDirty(ctrl);
                AssetDatabase.SaveAssetIfDirty(ctrl);
            }
        }
    }

    public static string PoolData()
    {
        if(EditorApplication.isPlaying || SceneManager.GetActiveScene().isDirty) throw new Exception("Clean editor required");
        Portraits(pool:true);
        var c=Config<GardenCampaign>("FrontYard");
        if(c.levels.Length<20)throw new Exception("Install night chapter first");
        if(!AssetDatabase.IsValidFolder("Assets/Daybreak/Data/Pool")) AssetDatabase.CreateFolder("Assets/Daybreak/Data","Pool");
        folder="Assets/Daybreak/Data/Pool/";
        try
        {
            var arrow=Plant("Arrowleaf","Стрелолист","Вода. Пробивает две цели",Botany.Arrow,80,105,34,2.1f,0,0,.62f);
            arrow.projectile=PoolProjectile("WaterDart",false);
            var bubble=Plant("Bladderwort","Пузырчатка","Вода. Поднимает и держит 2 с",Botany.Bubble,60,95,12,5,0,2);
            bubble.projectile=PoolProjectile("AirPocket",true);
            var jug=Plant("Pitcher","Кувшинчик","Лечит соседа на 35",Botany.Nectar,60,110,0,5);
            jug.healing=35;
            var pear=Plant("Thunderpear","Громогруша","До 3 целей сквозь сачок",Botany.Thunder,120,105,40,2.35f,4.6f,0,.75f);
            var lamp=Plant("Physalis","Физалис","Освещает воду впереди",Botany.Beacon,40,95,0,3,14);
            var rewards=new[]{arrow,bubble,jug,pear,lamp};
            c.catalog=c.catalog.Take(12).Concat(rewards).ToArray();
            var row=Enemy("Oarsman","Гребец","Ускоряется при гребке",Trait.Row,125,0,1.04f,19,2.27f);
            row.waterPeriod=1.2f;
            row.duration=.54f;
            var diver=Enemy("Diver","Водолаз","Ныряет до укуса",Trait.Diver,112,0,1.38f,22);
            diver.duration=3.45f;
            diver.waterPeriod=2.7f;
            diver.firstDive=1.16f;
            var net=Enemy("Skimmer","Чистильщик","Ловит три снаряда",Trait.Net,145,0,1.15f,25);
            net.catches=3;
            c.enemies=c.enemies.Take(8).Concat(new[]{row,diver,net}).ToArray();
            CrossingClips(c.enemies.Take(5));
            var levels=c.levels.Take(20).ToList();
            var kit=levels[0];
            var titles=new[]{"Кромка воды","Солнечные блики","Две дорожки","Первый гребок","Быстрая вода",
                "Тёплое течение","Под поверхностью","Глубокий заплыв","Встречная волна","Последний заплыв"};
            for(int i=0;i<poolScores.Length;i++)
            {
                var l=Config<YardLevel>("Pool"+(21+i));
                levels.Add(l);
                l.backyard=true;
                l.night=false;
                l.lanes=6;
                l.waterLanes=new[]{2,3};
                l.spawn=FenceRoute.Spawn;
                l.visibleFrom=FenceRoute.Landing;
                l.title=titles[i];
                l.mower=kit.mower;l.shot=kit.shot;l.marker=kit.marker;l.sun=kit.sun;
                l.air=bubble.projectile;
                l.skyPeriod=12;l.firstSky=10;l.lifetime=10;
                l.startEnergy=new[]{180,180,180,240,220,220,240,260,280,300}[i];
                l.reward=i%2==1 ? rewards[i/2] : null;
                l.plants=new[]{0,11,1,6,12,13,15,10,14,8,2,3}.Select(j=>c.catalog[j]).ToArray();
                var table=l.schedule=Config<Wave>("Spawns"+(21+i));
                var list=new List<Arrival>();
                var flags=new List<float>();
                foreach(string entry in poolScores[i].Split(' '))
                {
                    var pair=entry.Split(':');
                    int at=int.Parse(pair[0].TrimEnd('*'));
                    if(pair[0].EndsWith("*")) flags.Add(at);
                    int rank=0;
                    foreach(string line in pair[1].Split('/'))
                    {
                        if(line.Length!=6)throw new Exception(line);
                        for(int lane=0;lane<6;lane++)
                        {
                            if(line[lane]=='.') continue;
                            var foe=c.enemies["DRCAPLSBOVN".IndexOf(line[lane])];
                            if(foe.trait==Trait.Diver && !l.IsWater(lane))throw new Exception(line);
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
            return string.Join(", ",levels.Skip(20).Select(l=>l.title+" "+l.schedule.arrivals.Length));
        }
        finally {folder=Data;}
    }

    // M = brewer, F = bobber, H = organist. Water columns are 3 and 4.
    static readonly string[] mistScores={
        "28:..D... 40:....D. 52:C..... 82*:DRODDC/..D.D. 95:.D.... 106:...O.. 120*:R.DDCD/DDOO.D 139:....R. 151:..D... 168*:DCOORD/RDDDRC/D.D.D.",
        "28:...O.. 39:D..... 51:....C. 81*:CDODDR/DR..DC 94:..O... 106:.R.... 120*:RDDOCA/CROODD/..D..D 138:.....A 152:...O.. 169*:ADOODR/RCDDCD/DC..RA",
        "27:.D.... 38:..V... 50:....D. 80*:RDVODC/DROODD 93:...V.. 107:C..... 121*:CDOVRA/RDDOCD/D.V.D. 139:....A. 153:.R.... 171*:RDVVAR/ACOODD/CRDDCD/..DO..",
        "27:....M. 36:....D. 50:..V... 80*:MDOVRD/RDDODC 94:M..... 106:...V.. 122*:DMVORC/RDOOCR/CDDODD 140:....R. 153:.....M 172*:MRVOMC/RCOVRD/DCOOCR/R.D..D",
        "27:...V.. 37:.M.... 51:.....N 81*:NRVOMC/CDOODR 94:..O... 108:D..... 122*:MDVVRN/RCODCR/DROODD/R.D.D. 141:....M. 155:..V... 174*:NMOOMD/RDOVRC/CRVORD/RDOOCR",
        "26:N..... 37:..O... 52:.....M 82*:CDVOMN/DRDDCR/R.O.D. 95:.M.... 109:...V.. 122*:MNVVDC/RDOORR/DDOVCM 139:....C. 153*:RNOVMC/CDVORD/D.D.D. 167:..O... 181:.....N 197*:MNOVRM/RRVORD/CCOODR/..VD..",
        "26:..F... 39:....M. 52:.R.... 84*:DRFOCD/MDOVRM/R.DD.D 98:...V.. 114*:MRVFRD/DCFODR/RDOOCD 126:C..... 146:..F... 162*:DRFVMC/RCVOMR/CDOODD 175:.....R 188:.M.... 205*:MRFFRM/RCVODC/RDOVCD/DCDODD",
        "26:...F.. 38:N..... 52:....R. 85*:RNFOMR/DROVDD/RDFORD 99:.M.... 113*:NRVFRM/DRFOCN/RDOOCD 126:..F... 144:.....N 161*:MNFVRD/RDOVRN/CDOFCM/..OD.. 175:...V.. 190:....M. 207*:NMFFRN/RCVVDR/DMOOCD/RROFDM",
        "25:.M.... 36:..F... 50:.....P 85*:PRVFNM/RDOORD/DDOVRD 98:....R. 114*:NRFFDP/MRVODN/RDOODD/..FV.. 127:...V.. 145:P..... 162*:MNFVRP/PRVOMD/RDOFNR/DROORD 178:..F... 191:.....N 209*:MRFFPN/NDVVRM/PRFORD/RDOVRD/R.DD.D",
        "25:H..... 36:..F... 49:.M.... 86*:MRFVHN/RNOORD/DRVOHD 101:...V.. 117*:NHFFRM/RDOVRD/DRVFHN/MDOODR 135:....H. 148:..O... 165*:HRVFNM/NRFVRH/RDOOMR/MDVFRD 181:.....N 196:...F.. 215*:NMFFHN/HRVVRM/RDFOHR/MDOVRD/RRFFRN"
    };

    // Preserve the actual painted bead and the ridges of the nut in flight.
    static GameObject Payload(PlantType kind,string bone) => Payload(kind.prefab,kind.name,bone,"Shot",Props);

    public static string RoofShots()
    {
        if(EditorApplication.isPlaying || SceneManager.GetActiveScene().isDirty)throw new Exception("Clean editor required");
        string result="";
        foreach(var name in new[]{"ResinPine","Thistle","Firepoppy"})
        {
            var actor=AssetDatabase.LoadAssetAtPath<GameObject>(Art+name+"Actor.prefab");
            result+=AssetDatabase.GetAssetPath(Payload(actor,name,"Shot"))+" ";
        }
        AssetDatabase.SaveAssets();
        return result;
    }

    public static string MoonRoofCastProps()
    {
        if(EditorApplication.isPlaying || SceneManager.GetActiveScene().isDirty)throw new Exception("Clean editor required");
        var star=Payload(Asset<GameObject>(Art+"StarleafActor.prefab"),"Starleaf","Shot");
        var nectar=Payload(Asset<GameObject>(Art+"LungwortActor.prefab"),"Lungwort","Nectar","Drop");
        foreach(var item in new[]{star,nectar})AssetDatabase.SaveAssetIfDirty(item.GetComponent<MeshFilter>().sharedMesh);
        return AssetDatabase.GetAssetPath(star)+" "+AssetDatabase.GetAssetPath(nectar);
    }

    public static string MoonRoofProps()
    {
        if(EditorApplication.isPlaying || SceneManager.GetActiveScene().isDirty)throw new Exception("Clean editor required");
        var actor=AssetDatabase.LoadAssetAtPath<GameObject>(Art+"PomegranateActor.prefab");
        var shot=Payload(actor,"Pomegranate","Shot");
        var riveter=AssetDatabase.LoadAssetAtPath<GameObject>(Art+"RiveterActor.prefab");
        var plate=Payload(riveter,"Riveter","Plate2","Plate");
        AssetDatabase.SaveAssets();
        return AssetDatabase.GetAssetPath(shot)+" "+AssetDatabase.GetAssetPath(plate);
    }

    public static string RowanShot()
    {
        if(EditorApplication.isPlaying || SceneManager.GetActiveScene().isDirty)throw new Exception("Clean editor required");
        var actor=AssetDatabase.LoadAssetAtPath<GameObject>(Art+"RowanActor.prefab");
        var berry=Payload(actor,"Rowan","Berry0");
        AssetDatabase.SaveAssets();
        return AssetDatabase.GetAssetPath(berry);
    }

    static GameObject Payload(GameObject actor,string species,string bone,string suffix="Shot",string folderPath=Art)
    {
        var skin=actor.GetComponentInChildren<SkinnedMeshRenderer>();
        var source=skin.sharedMesh;
        int joint=Array.FindIndex(skin.bones,b=>b.name==bone);
        if(joint<0)throw new Exception(bone);
        var weights=source.boneWeights;
        var ids=Enumerable.Range(0,weights.Length).Where(i=>weights[i].boneIndex0==joint).ToArray();
        var lookup=ids.Select((v,i)=>(v,i)).ToDictionary(pair=>pair.v,pair=>pair.i);
        string name=species+suffix, path=folderPath+name+".asset";
        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if(!mesh) {mesh=new Mesh{name=name};AssetDatabase.CreateAsset(mesh,path);}
        mesh.Clear();
        var vertices=source.vertices;
        var normals=source.normals;
        var colors=source.colors32;
        var points=ids.Select(i=>skin.transform.TransformPoint(vertices[i])-skin.bones[joint].position).ToArray();
        mesh.vertices=points;
        mesh.normals=ids.Select(i=>skin.transform.TransformDirection(normals[i])).ToArray();
        mesh.colors32=ids.Select(i=>colors[i]).ToArray();
        mesh.triangles=source.triangles.Where(lookup.ContainsKey).Select(i=>lookup[i]).ToArray();
        if(mesh.bounds.size.y<.2f || mesh.bounds.size.y>(species=="Pomegranate" ? .8f : species=="Starleaf" ? .69f : .6f)) throw new Exception(name+" "+mesh.bounds);
        EditorUtility.SetDirty(mesh);
        AssetDatabase.SaveAssetIfDirty(mesh);
        var sandbox=EditorSceneManager.NewPreviewScene();
        try
        {
            var item=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));
            SceneManager.MoveGameObjectToScene(item,sandbox);
            item.GetComponent<MeshFilter>().sharedMesh=mesh;
            item.GetComponent<MeshRenderer>().sharedMaterial=skin.sharedMaterial;
            return PrefabUtility.SaveAsPrefabAsset(item,folderPath+name+".prefab");
        }
        finally { EditorSceneManager.ClosePreviewScene(sandbox); }
    }

    public static string MistData()
    {
        if(EditorApplication.isPlaying || SceneManager.GetActiveScene().isDirty)throw new Exception("Clean editor required");
        var c=Config<GardenCampaign>("FrontYard");
        if(c.levels.Length<30 || c.levels.Length>40)throw new Exception("Expected three complete chapters");
        Portraits(mist:true);
        if(!AssetDatabase.IsValidFolder("Assets/Daybreak/Data/Mist"))AssetDatabase.CreateFolder("Assets/Daybreak/Data","Mist");
        folder="Assets/Daybreak/Data/Mist/";
        try
        {
            var shader=Asset<Shader>(Art+"PoolMist.shader");
            if(ShaderUtil.ShaderHasError(shader))throw new Exception("Pool mist shader");
            var fog=AssetDatabase.LoadAssetAtPath<Material>(Art+"PoolMist.mat");
            if(!fog)AssetDatabase.CreateAsset(fog=new Material(shader),Art+"PoolMist.mat");
            var dew=Plant("Sundew","Росянка","Метка видна в тумане 5 с",Botany.Sundew,75,95,28,2.1f,0,5);
            dew.secondDelay=10f/30;
            dew.projectile=Payload(dew,"Dew");
            var reed=Plant("Cattail","Рогоз","Вода. Эхо срывает рывок",Botany.Cattail,55,115,0,5.5f,0,3.2f);
            var wind=Plant("Windflower","Ветреница","Разгоняет туман на 3 линиях",Botany.Wind,70,95,0,10,1.65f,6);
            var nut=Plant("Hazel","Лещина","Орех. Отскок в 35% случаев",Botany.Hazel,110,110,48,2.55f);
            nut.secondDelay=.3f;
            nut.bounceChance=.35f;
            nut.projectile=Payload(nut,"Nut");
            ReleasePoints(nut);
            var pot=Plant("Rootpot","Корневик","Опора на земле. Запас прочности",Botany.Rootpot,45,250,0,1);
            var rewards=new[]{dew,reed,wind,nut,pot};
            c.catalog=c.catalog.Take(17).Concat(rewards).ToArray();
            c.catalog[16].description="Свет и поиск Водолаза на 3 линиях";
            EditorUtility.SetDirty(c.catalog[16]);
            var brew=Enemy("MistBrewer","Тумановар","Прячет себя и идущего следом",Trait.Brewer,145,0,1.14f,23,1,5);
            brew.duration=4.5f;brew.preparation=1.4f;
            var bobber=Enemy("Bobber","Поплавочник","Рывок и сильный первый укус",Trait.Bobber,135,0,1.24f,23,3.75f,12.4f,34);
            bobber.preparation=1.7f;bobber.reach=1.26f;
            var music=Enemy("Organist","Шарманщик","Лечит союзников в зоне 3 × 3",Trait.Organist,185,0,1.02f,19);
            music.healing=28;music.ringInterval=7;music.duration=1.2f;
            c.enemies=c.enemies.Take(11).Concat(new[]{brew,bobber,music}).ToArray();
            var levels=c.levels.Take(30).ToList();
            var kit=levels[20];
            string[] titles={"Лунная дорожка","Сиреневая дымка","Капли росы","Медный котёл","На слух",
                "Тихая заводь","Красный поплавок","Встречный ветер","Ореховый дождь","Ночная серенада"};
            for(int i=0;i<mistScores.Length;i++)
            {
                var l=Config<YardLevel>("Mist"+(31+i));
                levels.Add(l);
                l.backyard=l.night=true;
                l.mist=fog;
                l.lanes=6; l.cells=8;
                l.waterLanes=new[]{2,3};
                l.spawn=FenceRoute.Spawn;
                l.visibleFrom=FenceRoute.Landing;
                l.title=titles[i];
                l.mower=kit.mower;l.shot=kit.shot;l.marker=kit.marker;l.sun=kit.sun;l.air=kit.air;
                l.skyPeriod=0;l.firstSky=0;l.lifetime=10;
                l.startEnergy=new[]{360,380,440,500,560,580,580,640,700,700}[i];
                l.reward=i%2==1 ? rewards[i/2] : null;
                l.plants=new[]{0,11,12,i>=8?20:6,i>=6?19:16,i>=2?17:1,15,i>=4?18:13}
                    .Select(j=>c.catalog[j]).ToArray();
                var table=l.schedule=Config<Wave>("Spawns"+(31+i));
                var list=new List<Arrival>();
                var flags=new List<float>();
                foreach(string entry in mistScores[i].Split(' '))
                {
                    var pair=entry.Split(':');
                    int at=int.Parse(pair[0].TrimEnd('*'));
                    if(pair[0].EndsWith("*"))flags.Add(at);
                    int rank=0;
                    foreach(string line in pair[1].Split('/'))
                    {
                        if(line.Length!=6)throw new Exception(line);
                        for(int lane=0;lane<6;lane++)
                        {
                            if(line[lane]=='.')continue;
                            var foe=c.enemies["DRCAPLSBOVNMFH".IndexOf(line[lane])];
                            if((foe.trait==Trait.Diver || foe.trait==Trait.Bobber) && !l.IsWater(lane))throw new Exception(line);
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
            return string.Join(", ",levels.Skip(30).Select(l=>l.title+" "+l.schedule.arrivals.Length));
        }
        finally {folder=Data;}
    }

    // D gardener, R rivets, C courier, A apiarist, P potter, T roof tiles, S sweep, B boss.
    static readonly string[] roofs={
        "28:..D.. 40:.D... 54:....C 71*:DD.DD/..R.. 84:...D. 96:R.... 112*:DRDCD/.D.D. 128:..C.. 142:....R 160*:RDDDR/CDDDC/.R.R.",
        "28:.R... 39:...C. 51:D.... 69*:DRDRD/..C.. 80:....D 93:..R.. 109*:DCRCD/RDDDR 124:.C... 137:...R. 157*:RDDRR/DCRCD/DRDRD",
        "27:..C.. 38:...R. 50:.A... 68*:RCDDR/D.D.D 83:....C 96:R.... 110*:RDADR/CDRDC/.D.D. 123:..C.. 138:.R... 156*:DRRDR/CADAC/RCDCR/D...D",
        "27:..T.. 39:D.... 50:...C. 67*:RDTDR/DR.RD 79:.T... 94:....R 109*:TDCDT/DCACD/.R.R. 124:..T.. 138:C.... 157*:RTDTR/ACDCA/TRCRT/DRDRD",
        "26:....T 37:.C... 52:..R.. 68*:TDADT/DRCRD 80:...T. 93:R.... 107*:RTCTR/DADAD/CRDRC 122:..C.. 135:.T... 155*:TADAT/RTRTR/CDADC/TRDRT/.C.C.",
        "26:.T... 38:....C 51:A.... 66*:RTDTR/TCDCT 78:..P.. 92:...T. 106*:TPRPT/RADAR/CDTDC/..D.. 119:.C... 132:....T 151*:PATAP/RTCTR/DTDTC/RPCPR/DR.RD",
        "26:..S.. 37:R.... 50:....T 65*:RTSTR/SDCDS 78:...P. 94:.S... 107*:STPTS/DRCRD/RSTSR 119:T.... 132:..S.. 145*:DRTRD/SDCDS 157:....R 170:.C... 185*:TPRPT/RSSSR/DTCTD/SRDRS",
        "25:...S. 36:.T... 49:....A 65*:TASAT/DRCRD/S...S 78:R.... 90:..S.. 106*:SPTPS/RTATR/CSSSC 118:.T... 129:...P. 144*:RCSCR/STATS/.R.R. 157:S.... 169:....C 185*:TPRPT/RSASR/CTSTC/PSDSP/R.D.R",
        "25:..P.. 36:....S 48:.T... 63*:TRPRT/SCACS/R.D.R 75:...A. 88:S.... 104*:PSTSP/RTATR/SDCDS/..R.. 116:....P 130:.S... 145*:TRTRT/PSCSP/RADAR 157:..T.. 169:C.... 184*:PSTSP/RATAR/SCTCS/TPAPT/RSRSR",
        "25:..T.. 36:.S... 48:....P 63*:TRART/SPCPS/RSTSR 76:...A. 90:C.... 105*:PSTSP/RTATR/SCPCS/DR.RD 118:..T.. 131:.P... 145*:STPTS/RARAR/PCTCP/D.S.D 157:S.... 169:....T 185*:PTBTP/RS.SR/TADAT/PC.CP/STRTS/CRDRC"
    };

    static void RoofAccess(YardLevel roof)
    {
        var scene=EditorSceneManager.NewPreviewScene();
        try
        {
            var root=new GameObject("Roof access");
            SceneManager.MoveGameObjectToScene(root,scene);
            var paint=Asset<Material>(Art+"Garden.mat");
            Mesh MeshFor(string name)=>Asset<GameObject>(Art+"Neighborhood/"+name+".fbx")
                .GetComponentInChildren<MeshFilter>().sharedMesh;
            void Place(Transform parent,string name,Mesh mesh,Vector3 position,Quaternion rotation,float scale)
            {
                var obj=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));
                obj.transform.SetParent(parent,false);
                obj.GetComponent<MeshFilter>().sharedMesh=mesh;
                obj.GetComponent<MeshRenderer>().sharedMaterial=paint;
                obj.transform.SetPositionAndRotation(position,rotation);
                obj.transform.localScale=Vector3.one*scale;
            }
            // Three connected sections reach down to the garden. About two metres
            // of rail and the top rungs stick out above each lane's gutter.
            var ladder=MeshFor("PoolLadder");
            var tilt=Quaternion.Euler(33,0,0);
            const float size=.835f;
            Vector3 step=tilt*new Vector3(0,2.68f,-2.39f)*size;
            for(int i=0;i<roof.lanes;i++)
            {
                var rail=new GameObject("Ladder "+(i+1)).transform;
                rail.SetParent(root.transform,false);
                rail.position=new Vector3(roof.X(i),RoofRoute.LadderHeight-roof.roofRise,3*roof.Run+.18f);
                for(int j=1;j<=3;j++)Place(rail,"Rungs",ladder,rail.position-j*step,tilt,size);
            }
            var tree=MeshFor("Grove");
            for(int i=-2;i<=2;i++)
            {
                Place(root.transform,"Canopy",tree,new Vector3(28*i,-10.65f,69+6*(i%2)),
                    Quaternion.Euler(0,180+7*i,0),1.14f);
                Place(root.transform,"Orchard",tree,new Vector3(22*i,-10.65f,49+5*(i%2)),
                    Quaternion.Euler(0,174+15*i,0),.88f);
            }
            if(!PrefabUtility.SaveAsPrefabAsset(root,Art+"RoofAccess.prefab"))throw new Exception("Roof prefab");
        }
        finally {EditorSceneManager.ClosePreviewScene(scene);}
    }

    // Bake release points from the same clips that drive the plant, so a pooled
    // projectile starts at the last visible socket, independent of render FPS.
    static void ReleasePoints(PlantType plant)
    {
        var scene=EditorSceneManager.NewPreviewScene();
        try
        {
            var obj=(GameObject)PrefabUtility.InstantiatePrefab(plant.prefab,scene);
            var animator=obj.GetComponent<ActorSkin>().animator;
            var attack=animator.runtimeAnimatorController.animationClips.Single(c=>c.name=="Attack");
            var bones=obj.GetComponentInChildren<SkinnedMeshRenderer>().bones;
            bool triple=plant.ability==Botany.Rowan;
            plant.releases=new Vector3[triple?3:1];
            for(int i=0;i<plant.releases.Length;i++)
            {
                float t=triple?.4f+plant.secondDelay*i:plant.secondDelay;
                attack.SampleAnimation(animator.gameObject,plant.AttackPhase(t,attack.length)*attack.length);
                plant.releases[i]=bones.Single(b=>b.name==(triple?"Berry"+i:
                    plant.ability==Botany.Hazel?"Nut":"Shot")).position;
            }
        }
        finally {EditorSceneManager.ClosePreviewScene(scene);}
    }

    // D gardener, R armour, C courier, T roofer, S sweep, K riveter, W signalman.
    static readonly string[] moonScores={
        "30:..D.. 44:.D... 58:...R. 74*:D.T.D/.D.D. 89:..C.. 104:....R 119*:RD.DR/..T.. 136:C.... 151:...T. 168*:DRTRD/TD.DT/.C.C.",
        "29:.T... 43:...R. 56:C.... 72*:R.D.T/.DCD. 86:....D 100:..T.. 116*:DRTRD/.C.C./T...T 132:.R... 146:...C. 164*:TRDRT/DCTCD/R.D.R",
        "28:....R 42:.C... 55:..S.. 70*:DTRTD/R.C.R 85:...T. 99:S.... 114*:RCSTR/TD.DT/.R.R. 130:..D.. 145:....S 162*:TRSRT/RDCDR/TT.TT/.C.C.",
        "28:..R.. 31:..K.. 46:T.... 59:...C. 74*:DTRTD/.K.K. 89:....T 103:.R... 118*:RTDTR/K.C.K/DR.RD 132:...K. 147:.D... 163*:TRDRT/K.C.K/DRTRD/T...T",
        "28:.T... 41:...R. 44:...K. 58:C.... 72*:DRTRD/.K.K./..S.. 86:....S 99:..T.. 114*:RTSTR/KD.DK/TC.CT 129:...R. 143:.C... 161*:TDSDT/KR.RK/RCTCR/TRDRT",
        "27:...R. 30:...K. 44:.C... 57:....T 71*:DRTRD/TK.KT/..S.. 84:..S.. 98:T.... 112*:RTCST/KD.DK/TC.CT/.R.R. 127:....R 141:.T... 158*:TDSDT/KR.RK/RCTCR/TRDRT/.S.S.",
        "27:..T.. 40:.D... 53:...W. 68*:DRTRD/.K.W. 83:.S... 98:....R 113*:RTCST/KD.WK/TC.CT 128:..T.. 142:W.... 157*:TDSDT/KR.RK/RCTCR 171:....S 185*:TRWRT/RS.SR/TK.KT/..C..",
        "26:T.... 39:...R. 42:...K. 55:.W... 69*:RCSTR/K.T.K/.W.R. 83:....T 97:..C.. 112*:TDRDT/RK.KR/SCWCS 127:.S... 142:...T. 156*:TRWRT/KT.TK/DRCRD 170:..R.. 185*:RTSTR/TKWKT/CRDRC/TR.RT",
        "26:..S.. 39:.T... 42:.K... 54:....W 68*:RTDTR/K.W.K/TCSCT 82:...R. 96:C.... 111*:TRSRT/KT.TK/DRWRD/.C.C. 125:....T 140:..S.. 155*:TCTCT/RK.KR/SDWDS 169:.C... 184*:TRWRT/KDSDK/RC.TC/TRWRT/SK.KS",
        ""
    };

    public static string MoonData()
    {
        if(EditorApplication.isPlaying || SceneManager.GetActiveScene().isDirty)throw new Exception("Clean editor required");
        var c=Config<GardenCampaign>("FrontYard");
        if(c.levels.Length!=50 && c.levels.Length!=60)throw new Exception("Expected five or six chapters");
        Portraits(moon:true);
        if(!AssetDatabase.IsValidFolder("Assets/Daybreak/Data/MoonRoof"))
            AssetDatabase.CreateFolder("Assets/Daybreak/Data","MoonRoof");
        folder="Assets/Daybreak/Data/MoonRoof/";
        try
        {
            var star=Plant("Starleaf","Звездолист","4 с покоя дают урон ×2",Botany.Starleaf,100,100,46,2.75f,0,4);
            star.secondDelay=21f/30;
            var cone=Plant("Sparkcone","Искрошишка","Взрыв 3 × 3. Одноразовая",Botany.Sparkcone,135,140,1,1.2f,0,.63f);
            cone.preparation=.92f;
            var heavy=Plant("Pomegranate","Гранатник","180 в цель, 70 вокруг",Botany.Pomegranate,205,115,180,6.5f,0,.58f,70f/180);
            heavy.secondDelay=22f/30;
            var cover=Plant("Parasol","Зонтичник","Спасает соседей от машины",Botany.Parasol,85,710,0,1.5f);
            var dew=Plant("Lungwort","Медуница","20 энергии за 3 врагов",Botany.Lungwort,65,90,0,1.6f);
            dew.secondDelay=25f/30;dew.healing=20;
            dew.projectile=Asset<GameObject>(Props+"LungwortDrop.prefab");
            var rewards=new[]{star,cone,heavy,cover,dew};
            foreach(var p in rewards)
            {
                if(p.Lobbed)
                {
                    p.projectile=Asset<GameObject>(Props+p.name+"Shot.prefab");
                    ReleasePoints(p);
                }
                AssetDatabase.SaveAssetIfDirty(p);
            }
            c.catalog=c.catalog.Take(27).Concat(rewards).ToArray();
            var smith=Enemy("Riveter","Клепальщик","Раздаёт 3 пластины брони",Trait.Riveter,195,0,1.19f,28,1,2);
            smith.tileHealth=90;smith.catches=3;smith.ringInterval=3;smith.preparation=.99f;
            smith.plate=Asset<GameObject>(Props+"RiveterPlate.prefab");
            var signal=Enemy("Signalman","Сигнальщик","Все линии быстрее на 30%",Trait.Signalman,162,0,1.21f,25,1.3f);
            signal.preparation=.86f;signal.ringInterval=11;signal.duration=4;
            AssetDatabase.SaveAssetIfDirty(smith);AssetDatabase.SaveAssetIfDirty(signal);
            c.enemies=c.enemies.Take(17).Concat(new[]{smith,signal}).ToArray();
            EnemyType Foe(char key)=>c.enemies["DRCAP.........TSBKW".IndexOf(key)];
            var boss=Config<FlywheelPlan>("Finale");
            boss.prefab=Asset<GameObject>(Art+"FlywheelActor.prefab");
            boss.effects=Asset<Material>(Art+"ForgeLight.mat");
            boss.crew="DRTKSWRTCKSTWR".Select(Foe).ToArray();
            boss.health=12500;boss.firstCar=42;boss.betweenCars=38;
            AssetDatabase.SaveAssetIfDirty(boss);
            var levels=c.levels.Take(50).ToList();
            var roof=levels[40];
            string[] names={"Месяц над домом","Звёздный свет","Тонкий лёд","Латунная заплата","Искры в темноте",
                "Тяжёлый плод","Ночной свисток","Под укрытием","Перед рассветом","Маховик"};
            for(int i=0;i<10;i++)
            {
                var l=Config<YardLevel>("MoonRoof"+(51+i));
                EditorUtility.CopySerialized(roof,l);
                l.name="MoonRoof"+(51+i);
                l.title=names[i];
                l.night=true;l.skyPeriod=0;l.firstSky=0;
                l.potRows=3;l.initialPot=c.catalog[21];
                l.startEnergy=new[]{520,540,570,600,620,650,680,715,760,1150}[i];
                l.reward=i%2==1?rewards[i/2]:null;
                l.finale=i==9?boss:null;
                l.plants=new[]{0,7,i>=2?27:22,23,i>=4?28:25,i>=6?29:26,i>=8?30:24,21}
                    .Select(n=>c.catalog[n]).ToArray();
                var table=l.schedule=Config<Wave>("Spawns"+(51+i));
                var list=new List<Arrival>();
                var flags=new List<float>();
                foreach(string entry in moonScores[i].Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries))
                {
                    var pair=entry.Split(':');
                    int at=int.Parse(pair[0].TrimEnd('*'));
                    if(pair[0].EndsWith("*"))flags.Add(at);
                    int rank=0;
                    foreach(string line in pair[1].Split('/'))
                    {
                        if(line.Length!=5)throw new Exception(line);
                        for(int lane=0;lane<5;lane++)
                            if(line[lane]!='.')list.Add(new Arrival{delay=at+2.7f*rank,lane=lane,type=Foe(line[lane]),count=1});
                        rank++;
                    }
                }
                table.arrivals=list.ToArray();table.flags=flags.ToArray();
                AssetDatabase.SaveAssetIfDirty(table);
                EditorUtility.SetDirty(l);AssetDatabase.SaveAssetIfDirty(l);
                levels.Add(l);
            }
            c.levels=levels.ToArray();
            EditorUtility.SetDirty(c);
            AssetDatabase.SaveAssetIfDirty(c);
            return string.Join(", ",levels.Skip(50).Select(l=>l.title+" "+l.schedule.arrivals.Length));
        }
        finally{folder=Data;}
    }

    public static string RoofData()
    {
        if(EditorApplication.isPlaying || SceneManager.GetActiveScene().isDirty)throw new Exception("Clean editor required");
        var c=Config<GardenCampaign>("FrontYard");
        if(c.levels.Length<40 || c.levels.Length>50)throw new Exception("Expected four complete chapters");
        Portraits(roof:true);
        if(!AssetDatabase.IsValidFolder("Assets/Daybreak/Data/Roof"))AssetDatabase.CreateFolder("Assets/Daybreak/Data","Roof");
        folder="Assets/Daybreak/Data/Roof/";
        try
        {
            var rowan=Plant("Rowan","Рябинка","Три ягоды по очереди",Botany.Rowan,115,105,19,2.7f);
            rowan.secondDelay=.3f;
            var resin=Plant("ResinPine","Смолка","Смола замедляет на 5 с",Botany.Resin,95,115,28,3.8f,0,5,.46f);
            var guard=Plant("Houseleek","Молодило","Без горшка. Отрастает",Botany.Houseleek,65,525,0,7,0,1.6f);
            guard.healing=95;
            var burr=Plant("Thistle","Чертополох","Двойной урон по броне",Botany.Thistle,135,105,53,2.8f,0,0,2);
            var poppy=Plant("Firepoppy","Хлопушка","Семена бьют крестом",Botany.Firepoppy,160,100,92,5.6f,0,.49f,.5f);
            var rewards=new[]{rowan,resin,guard,burr,poppy};
            foreach(var p in rewards.Where(p=>p.Lobbed))
            {
                p.projectile=Asset<GameObject>(Props+p.name+"Shot.prefab");
                if(p!=rowan)p.secondDelay=.6f;
                ReleasePoints(p);
            }
            c.catalog=c.catalog.Take(22).Concat(rewards).ToArray();
            var tile=Enemy("Roofer","Кровельщик","Щит уязвим сверху",Trait.Roofer,120,150,1.06f,24);
            tile.tileHealth=50;
            var sweep=Enemy("Sweep","Трубочист","Смола гасит разгон",Trait.Sweep,108,0,1.55f,24,2.65f);
            sweep.reach=1.13f;
            var boss=Enemy("Stovemaker","Печник","Открытая топка даёт урон ×2",Trait.Stovemaker,2100,0,.61f,280);
            boss.reach=1.44f;boss.biteDelay=3.45f;
            boss.preparation=1.86f;boss.openAt=.53f;boss.closeAt=1.71f;boss.duration=2.6f;
            c.enemies=c.enemies.Take(14).Concat(new[]{tile,sweep,boss}).ToArray();
            var levels=c.levels.Take(40).ToList();
            var kit=levels[0];
            string[] titles={"На черепице","Над коньком","Гроздья рябины","Живая стена","Янтарный след",
                "Тяжёлая кладка","Звон полозьев","Встречный спуск","Колючий град","Печник"};
            for(int i=0;i<roofs.Length;i++)
            {
                var l=Config<YardLevel>("Roof"+(41+i));
                levels.Add(l);
                l.roof=true; l.roofRise=3.616f;
                l.lanes=5;l.cells=10;l.firstRow=l.spacing*.5f;
                l.spawn=3*l.Run+1.38f;l.visibleFrom=3*l.Run-.9f;
                l.mowerAt=.97f;l.home=.025f;
                l.title=titles[i];
                l.mower=kit.mower;l.shot=kit.shot;l.marker=kit.marker;l.sun=kit.sun;
                l.skyPeriod=12;l.firstSky=10;l.lifetime=10;
                l.startEnergy=new[]{340,360,400,440,460,480,540,560,580,700}[i];
                l.reward=i%2==1 ? rewards[i/2] : null;
                l.plants=new[]{0,21,20,i>=2?22:6,i>=4?23:3,i>=6?24:2,i>=8?25:4,1}
                    .Select(j=>c.catalog[j]).ToArray();
                var table=l.schedule=Config<Wave>("Spawns"+(41+i));
                var list=new List<Arrival>();
                var flags=new List<float>();
                foreach(string entry in roofs[i].Split(' '))
                {
                    var pair=entry.Split(':');
                    int at=int.Parse(pair[0].TrimEnd('*'));
                    if(pair[0].EndsWith("*"))flags.Add(at);
                    int rank=0;
                    foreach(string line in pair[1].Split('/'))
                    {
                        if(line.Length!=5)throw new Exception(line);
                        for(int lane=0;lane<5;lane++)
                        {
                            if(line[lane]=='.')continue;
                            int id="DRCAP.........TSB".IndexOf(line[lane]);
                            var foe=c.enemies[id];
                            list.Add(new Arrival{delay=at+3.2f*rank,lane=lane,type=foe,count=1});
                        }
                        rank++;
                    }
                }
                table.flags=flags.ToArray();
                table.arrivals=list.ToArray();
            }
            RoofAccess(levels[40]);
            c.levels=levels.ToArray();
            AssetDatabase.SaveAssets();
            return string.Join(", ",levels.Skip(40).Select(l=>l.title+" "+l.schedule.arrivals.Length));
        }
        finally {folder=Data;}
    }

    public static string Bake()
    {
        if(EditorApplication.isPlaying || SceneManager.GetActiveScene().isDirty) throw new Exception("Clean editor required");
        Portraits();
        return DataOnly();
    }
}
