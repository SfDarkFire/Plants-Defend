using Daybreak;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using TMPro;
using System.Linq;
using Object=UnityEngine.Object;
using Image=UnityEngine.UI.Image;
using Button=UnityEngine.UI.Button;

public static class DayPanels
{
    static TMP_FontAsset font;
    static Sprite corner;
    static Color C(string value){ ColorUtility.TryParseHtmlString("#"+value,out var c);return c; }
    static readonly Color Ink=C("102F32"), Deep=C("0B2629"), Pine=C("21474A"), Rim=C("417773"),
        Soft=C("B8D9D3"), Mint=C("7CE6B2"), Amber=C("FFCA51"), Coral=C("FF9278"), White=C("FFFDF0");
    static readonly Vector2 Top=new(.5f,1), Bottom=new(.5f,0), Left=new(0,.5f), TL=new(0,1), TR=Vector2.one;
    static DayHud d;
    static YardHud h;
    static Sprite Art(string id)=>AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Portraits/"+id+".png");
    static RectTransform Box(Transform parent,string name,float x,float y,float w,float height,Vector2? anchor=null)
    {
        var t=(RectTransform)new GameObject(name,typeof(RectTransform)).transform;
        t.SetParent(parent,false);
        t.anchorMin=t.anchorMax=anchor??new Vector2(.5f,.5f);
        t.sizeDelta=new Vector2(w,height);
        t.anchoredPosition=new Vector2(x,y);
        return t;
    }
    static Image Tile(Transform p,string id,float x,float y,float w,float height,Color color,Vector2? anchor=null,Sprite icon=null)
    {
        var a=Box(p,id,x,y,w,height,anchor).gameObject.AddComponent<Image>();
        a.raycastTarget=false;
        a.sprite=icon??corner;
        a.type=icon!=null ? Image.Type.Simple:Image.Type.Sliced;
        a.pixelsPerUnitMultiplier=2.2f;
        a.preserveAspect=icon!=null;
        a.color=color;
        return a;
    }
    static Image Pic(Transform p,string id,float x,float y,float size,string sprite,Color color)
        =>Tile(p,id,x,y,size,size,color,null,Art(sprite));
    static TMP_Text Text(Transform p,string str,float x,float y,float w,float size,Color color,bool left=false,bool bold=true,float height=0)
    {
        var t=Box(p,"Label",x,y,w,height>0?height:size*1.52f).gameObject.AddComponent<TextMeshProUGUI>();
        t.font=font;t.text=str;t.color=color;t.fontSize=size;
        t.fontStyle=bold?FontStyles.Bold:FontStyles.Normal;
        t.alignment=left?TextAlignmentOptions.MidlineLeft:TextAlignmentOptions.Center;
        t.textWrappingMode=TextWrappingModes.NoWrap;
        t.raycastTarget=false;
        return t;
    }
    static Button Click(Image a)
    {
        a.raycastTarget=true;
        var b=a.gameObject.AddComponent<Button>();
        b.targetGraphic=a;
        var set=b.colors;
        set.normalColor=Color.white;
        set.highlightedColor=new Color(1.16f,1.18f,1.2f);
        set.selectedColor=Color.white;
        set.pressedColor=new Color(.64f,.82f,.83f);
        set.disabledColor=new Color(.79f,.84f,.84f);
        b.colors=set;
        var nav=b.navigation;
        nav.mode=UnityEngine.UI.Navigation.Mode.None;
        b.navigation=nav;
        return b;
    }
    static Button Action(Transform p,string id,string label,float x,float y,float w,Color color,bool primary=false)
    {
        var a=Tile(p,id,x,y,w,49,color);
        Text(a.transform,label,0,1,w-10,20,primary?Ink:White);
        return Click(a);
    }
    static Transform Sheet(Transform p,string id,float x,float w,float height,Vector2? anchor=null)
    {
        var panel=Box(p,id,x,0,w,height,anchor);
        Tile(panel,"Shadow",0,-6,w+4,height+3,C("08272BA8"));
        Tile(panel,"Binding",0,0,w,height,Rim);
        Tile(panel,"Panel",0,0,w-4,height-4,Ink);
        return panel;
    }
    static void Map(Transform canvas)
    {
        var card=Sheet(canvas,"GardenMap",343,570,488,Left);
        h.title=card.gameObject;
        Pic(card,"Bloom",185,158,138,"Halo",Color.white);
        Pic(card,"Shooter",110,144,122,"Pod",Color.white);
        Text(card,"РОСТКИ", -85,174,320,49,White,true);
        Text(card,"РАССВЕТА",-85,126,320,49,Mint,true);
        Tile(card,"Line",0,81,495,2,Rim);
        Text(card,"Передний двор   •   День",-90,50,315,21,White,true);
        d.cleared=Text(card,"",162,50,178,17,Soft);
        d.levels=new Button[10];d.levelState=new TMP_Text[10];d.levelNumbers=new TMP_Text[10];d.levelMarks=new Image[10];
        for(int i=0;i<10;i++)
        {
            var a=Tile(card,"Day"+(i+1), (i%5-2)*101,-20-i/5*86,91,76,Pine);
            d.levels[i]=Click(a);
            d.levelNumbers[i]=Text(a.transform,(i+1).ToString("00"),-9,11,53,28,White);
            d.levelState[i]=Text(a.transform,"",0,-19,89,14,Soft);
            d.levelMarks[i]=Pic(a.transform,"State",27,14,17,"Lock",Soft);
        }
        h.start=d.levels[0];
        d.helpButton=Action(card,"Instructions","Управление",-125,-192,240,Pine);
        d.hilltop=Action(card,"Hilltop","Главное меню",125,-192,240,Pine);
        var guide=Sheet(canvas,"Help",343,570,488,Left);
        d.controls=guide.gameObject;
        Text(guide,"Как играть",0,185,470,36,Mint,true);
        string[] labels={"WASD","Мышь","1–8","E","F","Esc"};
        string[] descriptions={"Двигаться между грядками","Осмотреться и навести прицел","Выбрать растение","Посадить в выбранную клетку","Выкопать без возврата энергии","Пауза или возврат"};
        for(int i=0;i<labels.Length;i++)
        {
            int y=130-i*40;
            var key=Tile(guide,"Key",-191,y,94,34,Pine);
            Text(key.transform,labels[i],0,0,91,17,Amber);
            Text(guide,descriptions[i],62,y,380,18,White,true,false);
        }
        Text(guide,"Подойдите к солнцу, чтобы собрать энергию.\nФлаги отмечают волны. Косилка спасает линию один раз.",0,-124,502,16,Soft,false,false,54);
        d.closeHelp=Action(guide,"Close","К уровням",0,-192,490,Amber,true);
        guide.gameObject.SetActive(false);
    }
    static void Loadout(Transform canvas)
    {
        var p=Sheet(canvas,"Selection",0,942,664);
        h.choices=p.gameObject;
        d.loadTitle=Text(p,"",-202,278,450,30,White,true);
        d.loadInfo=Text(p,"",222,275,420,17,Mint);
        Text(p,"ВАШИ РАСТЕНИЯ",-175,220,500,17,Soft,true);
        Text(p,"НА ЭТОМ УРОВНЕ",299,220,258,17,Soft,true);
        Tile(p,"Divider",135,0,2,465,Rim);
        h.options=new Button[7];h.numbers=new TMP_Text[7];
        d.portraits=new Image[7];d.costs=new TMP_Text[7];d.rosterText=new TMP_Text[7];
        for(int i=0;i<7;i++)
        {
            var a=Tile(p,"Plant"+i,-163,170-i*60,538,54,Pine);
            h.options[i]=Click(a);
            Tile(a.transform,"Inside",19,0,495,50,Deep);
            h.numbers[i]=Text(a.transform,"",-247,0,36,19,White);
            d.portraits[i]=Pic(a.transform,"Portrait",-198,0,48,"Halo",White);
            d.rosterText[i]=Text(a.transform,"",19,0,369,16,White,true,false);
            d.costs[i]=Text(a.transform,"",231,0,54,19,Amber);
        }
        d.enemies=new Image[5];d.risks=new TMP_Text[5];
        for(int i=0;i<5;i++)
        {
            var row=Box(p,"Foe"+i,301,153-78*i,275,70);
            d.enemies[i]=Pic(row,"Portrait",-101,0,62,"Gardener",White);
            d.risks[i]=Text(row,"",38,0,203,16,White,true,false,65);
        }
        d.help=Text(p,"",-159,-231,590,16,Soft,false,false);
        h.back=Action(p,"Back","К уровням",-322,-282,211,Pine);
        h.deploy=Action(p,"Deploy","Начать бой",275,-282,312,Amber,true);
        p.gameObject.SetActive(false);
    }
    static void BattleHud(Transform canvas)
    {
        var p=Box(canvas,"Combat",0,0,0,0);
        p.anchorMin=Vector2.zero;p.anchorMax=Vector2.one;
        h.play=p.gameObject;
        var counter=Tile(p,"Energy",87,-46,124,44,Deep,TL);
        Pic(counter.transform,"Drop",-35,0,32,"Dew",Amber);
        h.energy=Text(counter.transform,"",14,0,77,25,White);
        var road=Tile(p,"Route",0,-50,457,17,Deep,Top);
        var path=Box(road.transform,"Time",0,0,446,10);
        d.track=Tile(path,"Fill",0,0,1,8,Mint,Left);
        d.track.rectTransform.pivot=Left;
        d.flags=new Image[4];
        for(int i=0;i<4;i++)
        {
            d.flags[i]=Tile(path,"Flag"+i,0,15,32,32,Amber,Left,Art("Pennant"));
            d.flags[i].rectTransform.pivot=new Vector2(.222f,.5f);
            var border=d.flags[i].gameObject.AddComponent<UnityEngine.UI.Outline>();
            border.effectColor=Deep;
            border.effectDistance=new Vector2(1.7f,-1.7f);
            Pic(d.flags[i].transform,"Pin",0,-14,8,"Circle",Amber);
        }
        d.runner=Tile(path,"Now",0,0,15,15,White,Left,Art("Circle"));
        var m=Tile(p,"Mowers",-88,-46,128,40,Deep,TR);
        h.lines=new Image[5];
        for(int j=0;j<5;j++) h.lines[j]=Pic(m.transform,"Lane"+j,22*(j-2),0,13,"Circle",Mint);
        var alarm=Tile(p,"Alert",0,-86,201,32,Deep,Top);
        d.alert=alarm.gameObject;
        d.imminent=Text(alarm.transform,"",0,0,200,16,Amber);
        d.bearing=Pic(alarm.transform,"Direction",-84,0,18,"Arrow",Coral);
        var dot=Pic(p,"Aim",0,0,11,"Circle",Deep);
        Pic(dot.transform,"Target",0,0,6,"Circle",White);
        var tip=Tile(p,"Tip",0,136,208,29,Deep,Bottom);
        d.tip=tip.gameObject;h.hint=Text(tip.transform,"",0,0,203,16,White);
        var label=Tile(p,"SelectionName",0,173,191,32,Ink,Bottom);
        d.label=label.gameObject;d.caption=Text(label.transform,"",0,0,189,17,Mint);
        d.rack=Box(p,"Slots",0,63,730,96,Bottom);
        h.cards=new GameObject[8];h.borders=new Image[8];d.faces=new Image[8];h.prices=new TMP_Text[8];
        for(int i=0;i<8;i++)
        {
            var a=Tile(d.rack,"Slot"+(i+1),0,0,84,93,Pine);
            h.cards[i]=a.gameObject;h.borders[i]=a;
            Tile(a.transform,"Inset",0,0,77,86,Deep);
            d.faces[i]=Pic(a.transform,"Portrait",0,10,64,"Halo",White);
            var key=Pic(a.transform,"Key",26,31,23,"Circle",Rim);
            Text(key.transform,(i+1).ToString(),0,0,22,14,White);
            Pic(a.transform,"Drop",-18,-30,18,"Dew",Amber);
            h.prices[i]=Text(a.transform,"",8,-30,45,17,Amber);
        }
        p.gameObject.SetActive(false);
    }
    static void Overlay(Transform canvas)
    {
        var pause=Sheet(canvas,"Break",0,409,287);
        h.pause=pause.gameObject;
        Text(pause,"Пауза",0,88,354,37,White);
        d.pausedAt=Text(pause,"",0,43,386,18,Mint);
        h.resume=Action(pause,"Resume","Продолжить",0,-21,329,Amber,true);
        h.leave=Action(pause,"Menu","К уровням",0,-83,329,Pine);
        pause.gameObject.SetActive(false);
        var end=Sheet(canvas,"Summary",277,427,393,Left);
        h.result=end.gameObject;
        h.heading=Text(end,"",0,135,407,39,Mint);
        h.outcome=Text(end,"",0,88,371,22,White);
        h.stats=Text(end,"",0,55,379,17,Soft);
        d.prize=Pic(end,"Prize",-122,1,67,"Halo",White);
        d.reward=Text(end,"",20,0,342,17,Amber,false,false,54);
        d.next=Action(end,"Next","Следующий уровень",0,-68,356,Amber,true);
        d.plan=Action(end,"NewHand","Выбрать растения",0,-68,356,Amber,true);
        h.home=Action(end,"Menu","К уровням",92,-133,171,Pine);
        h.retry=Action(end,"Retry","Ещё раз",-92,-133,171,Pine);
        end.gameObject.SetActive(false);
    }
    static void Brackets(GardenCampaign campaign)
    {
        const string matPath="Assets/Art/MintTarget.mat", path="Assets/Art/Brackets.prefab";
        var m=AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if(!m)
        {
            m=new Material(h.free);
            m.SetColor("_BaseColor",C("A2FFE0"));
            AssetDatabase.CreateAsset(m,matPath);
        }
        h.free=m;
        var marker=new GameObject("Brackets");
        foreach(int x in new[]{-1,1})
        foreach(int z in new[]{-1,1})
        foreach(bool side in new[]{true,false})
        {
            var g=GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(g.GetComponent<Collider>());
            g.name=side?"Side":"End";
            g.transform.SetParent(marker.transform,false);
            g.transform.localScale=side?new Vector3(.057f,.031f,.565f):new Vector3(.617f,.031f,.057f);
            g.transform.localPosition=new Vector3(x*(side?1.26f:.98f),.084f,z*(side?.825f:1.079f));
            g.GetComponent<Renderer>().sharedMaterial=m;
            g.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        var prefab=PrefabUtility.SaveAsPrefabAsset(marker,path);
        Object.DestroyImmediate(marker);
        foreach(var level in campaign.levels)
        {
            level.marker=prefab;
            EditorUtility.SetDirty(level);
        }
    }

    static void Fit(Transform t,float x,float y,float width,float height)
    {
        var box=(RectTransform)t;
        box.anchoredPosition=new Vector2(x,y);
        box.sizeDelta=new Vector2(width,height);
    }

    // Expand the two existing uGUI panels without replacing their controls or the HUD.
    static void Chapters(YardGame game)
    {
        var map=h.title.transform;
        var panel=h.choices.transform;
        if(!map.Find("Bloom") || !panel.Find("Divider") || !panel.Find("Foe0") || !h.options[0])
            throw new System.Exception("Unexpected campaign panels");
        var lighting=game.GetComponent<YardLighting>() ?? game.gameObject.AddComponent<YardLighting>();
        lighting.garden=GameObject.Find("GardenBlock").transform;
        lighting.sun=RenderSettings.sun;
        lighting.poolPrefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/PoolGarden.prefab");
        lighting.roofPrefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/RoofAccess.prefab");
        Material Paint(string key)=>AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/"+key+".mat");
        lighting.roofSky=Paint("FlywheelSky"); lighting.moonSky=Paint("MoonSky"); lighting.moonGrass=Paint("MoonTurf");
        lighting.windows=Paint("LitWindows"); lighting.moonTown=Paint("MoonTown");
        game.lighting=lighting;
        d.bloom=map.Find("Bloom").GetComponent<Image>();
        d.shooter=map.Find("Shooter").GetComponent<Image>();
        var label=map.GetChild(8).GetComponent<TMP_Text>();
        label.gameObject.SetActive(false);
        Fit(d.cleared.transform,178,94,152,25);
        Fit(d.bloom.transform,184,167,119,119);
        d.cleared.fontSize=14;
        d.cleared.alignment=TextAlignmentOptions.MidlineRight;
        Fit(d.shooter.transform,95,160,103,103);
        Button Tab(string id,string title,int x)
        {
            var a=Tile(map,id,x,45,87,38,Pine);
            Text(a.transform,title,0,0,86,17,White);
            return Click(a);
        }
        if(!d.dayTab) d.dayTab=Tab("Day","День",-53);
        if(!d.nightTab) d.nightTab=Tab("Night","Ночь",40);
        if(!d.poolTab) d.poolTab=Tab("Pool","Бассейн",48);
        if(!d.mistTab)d.mistTab=Tab("Mist","Туман",120);
        if(!d.roofTab)d.roofTab=Tab("Roof","Крыша",188);
        if(!d.moonTab)d.moonTab=Tab("MoonRoof","Крыша ночью",212);
        var tabs=new[]{d.dayTab,d.nightTab,d.poolTab,d.mistTab,d.roofTab,d.moonTab};
        var captions=new[]{"Двор днём","Двор ночью","Бассейн","Туман","Крыша","Крыша ночью"};
        for(int i=0;i<tabs.Length;i++)
        {
            Fit(tabs[i].transform,-210+84*i,45,81,38);
            var text=tabs[i].GetComponentInChildren<TMP_Text>(true);
            Fit(text.transform,0,0,80,34);
            text.text=captions[i];
            text.fontSize=12;
        }
        if(h.lines.Length<6)
        {
            System.Array.Resize(ref h.lines,6);
            h.lines[5]=Object.Instantiate(h.lines[0],h.lines[0].transform.parent,false);
            h.lines[5].name="Lane5";
        }
        ((RectTransform)h.lines[0].transform.parent).sizeDelta=new Vector2(139,40);
        int start=d.levels.Length;
        System.Array.Resize(ref d.levels,game.campaign.levels.Length);
        System.Array.Resize(ref d.levelMarks,game.campaign.levels.Length);
        System.Array.Resize(ref d.levelState,game.campaign.levels.Length);
        System.Array.Resize(ref d.levelNumbers,game.campaign.levels.Length);
        for(int i=start;i<game.campaign.levels.Length;i++)
        {
            var obj=Object.Instantiate(d.levels[i-10],map,false);
            obj.name=(i<20?"Night":i<30?"Pool":i<40?"Mist":"Roof")+(i+1);
            d.levels[i]=obj;
            d.levelNumbers[i]=obj.transform.GetChild(0).GetComponent<TMP_Text>();
            d.levelNumbers[i].text=(i+1).ToString();
            d.levelState[i]=obj.transform.GetChild(1).GetComponent<TMP_Text>();
            d.levelMarks[i]=obj.transform.GetChild(2).GetComponent<Image>();
            obj.gameObject.SetActive(false);
        }

        Fit(panel,0,0,1144,686);
        Fit(panel.Find("Shadow"),0,-6,1148,689);
        Fit(panel.Find("Binding"),0,0,1144,686);
        Fit(panel.Find("Panel"),0,0,1140,682);
        Fit(d.loadTitle.transform,-284,289,500,49);
        Fit(d.loadInfo.transform,297,289,484,36);
        d.collection=panel.GetChild(5).GetComponent<TMP_Text>();
        Fit(d.collection.transform,-390,235,284,32);
        Fit(panel.GetChild(6),407,235,270,32);
        Fit(panel.Find("Divider"),242,0,2,492);
        if(!d.conditions) d.conditions=Text(panel,"",-10,235,440,17,Amber);
        start=h.options.Length;
        int n=game.campaign.catalog.Length;
        System.Array.Resize(ref h.options,n);
        System.Array.Resize(ref h.numbers,n);
        System.Array.Resize(ref d.portraits,n);
        System.Array.Resize(ref d.rosterText,n);
        System.Array.Resize(ref d.costs,n);
        for(int i=0;i<n;i++)
        {
            if(i>=start)
            {
                var obj=Object.Instantiate(h.options[0],panel,false);
                obj.name="Plant"+i;
                var row=obj.transform;
                h.options[i]=obj;
                h.numbers[i]=row.GetChild(1).GetComponent<TMP_Text>();
                d.portraits[i]=row.Find("Portrait").GetComponent<Image>();
                d.rosterText[i]=row.GetChild(3).GetComponent<TMP_Text>();
                d.costs[i]=row.GetChild(4).GetComponent<TMP_Text>();
            }
            var t=h.options[i].transform;
            Fit(t,-411+i/11*256,191-i%11*39,249,37);
            Fit(t.Find("Inside"),12,0,221,36);
            Fit(h.numbers[i].transform,-112,0,22,28);
            Fit(d.portraits[i].transform,-77,0,36,36);
            Fit(d.rosterText[i].transform,31,0,172,37);
            d.rosterText[i].fontSize=13;
            d.rosterText[i].fontSizeMin=9;
            d.rosterText[i].fontSizeMax=13;
            d.rosterText[i].enableAutoSizing=true;
            d.rosterText[i].textWrappingMode=TextWrappingModes.NoWrap;
            Fit(d.costs[i].transform,103,12,37,19);
            d.costs[i].fontSize=15;
        }
        start=d.enemies.Length;
        System.Array.Resize(ref d.enemies,8);
        System.Array.Resize(ref d.risks,8);
        for(int i=0;i<8;i++)
        {
            if(i>=start)
            {
                var row=Object.Instantiate(panel.Find("Foe0"),panel,false);
                row.name="Foe"+i;
                d.enemies[i]=row.Find("Portrait").GetComponent<Image>();
                d.risks[i]=row.GetChild(1).GetComponent<TMP_Text>();
            }
            Fit(d.enemies[i].transform.parent,404,174-54*i,269,53);
            Fit(d.enemies[i].transform,-109,0,50,50);
            Fit(d.risks[i].transform,25,1,199,49);
            d.risks[i].fontSize=14;
            d.risks[i].textWrappingMode=TextWrappingModes.Normal;
        }
        Fit(d.help.transform,-156,-244,760,28);
        Fit(h.back.transform,-433,-292,199,49);
        Fit(h.deploy.transform,383,-292,312,49);
        if(!d.bossPanel)
        {
            var plaque=Tile(h.play.transform,"Stovemaker",132,-103,214,50,Deep,TL);
            d.bossPanel=plaque.gameObject;
            Pic(plaque.transform,"Portrait",-82,0,42,"Stovemaker",White);
            d.bossName=Text(plaque.transform,"Печник",18,7,153,16,White,true);
            var life=Tile(plaque.transform,"Health",18,-11,151,6,Rim);
            d.bossHealth=Tile(life.transform,"Remaining",0,0,151,6,Coral,Left);
            d.bossHealth.rectTransform.pivot=Left;
            d.bossPanel.SetActive(false);
        }
        d.bossIcon=d.bossPanel.transform.Find("Portrait").GetComponent<Image>();
        d.stove=Art("Stovemaker");
        d.flywheel=Art("Flywheel");
        if(!d.clear) d.clear=Action(panel,"Clear","Сбросить набор",-208,-292,218,Pine);
        EditorUtility.SetDirty(lighting);
        EditorUtility.SetDirty(game);
        EditorUtility.SetDirty(h);
        EditorUtility.SetDirty(d);
    }

    public static string Extend()
    {
        var scene=SceneManager.GetActiveScene();
        if(scene.path!="Assets/Scenes/FrontYardDay.unity" || scene.isDirty || EditorApplication.isPlaying)
            throw new System.Exception("Open the clean campaign scene");
        var game=Object.FindAnyObjectByType<YardGame>();
        h=game.hud;
        d=h.day;
        corner=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Daybreak/Paint/Corner.png");
        font=d.help.font;
        Chapters(game);
        EditorSceneManager.MarkSceneDirty(scene);
        if(!EditorSceneManager.SaveScene(scene)) throw new System.Exception("Save failed");
        return $"{d.levels.Length} levels, {h.options.Length} plants, {d.enemies.Length} enemies";
    }

    public static string Build()
    {
        var scene=SceneManager.GetActiveScene();
        if(scene.path!="Assets/Scenes/FrontYardDay.unity" || scene.isDirty || EditorApplication.isPlaying)
            throw new System.Exception("Expected clean FrontYardDay");
        var game=Object.FindAnyObjectByType<YardGame>();
        h=game.hud;
        if(!h || h.name!="YardCanvas" || !h.GetComponent<Canvas>() ||
           Object.FindObjectsByType<EventSystem>().Length!=1 ||
           !Object.FindAnyObjectByType<InputSystemUIInputModule>()) throw new System.Exception("Check canvas/input");
        var c=h.transform;
        var campaign=AssetDatabase.LoadAssetAtPath<GardenCampaign>("Assets/Daybreak/Data/Campaign/FrontYard.asset");
        corner=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Daybreak/Paint/Corner.png");
        font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Daybreak/Paint/YardSans.asset");
        if(!campaign || !corner || !font || !Art("Dew")) throw new System.Exception("Missing campaign art");
        var previous=new[]{h.title,h.choices,h.pause,h.result,h.play,h.day?h.day.controls:null};
        if(previous.Any(g=>g && g.transform.parent!=c))throw new System.Exception("Unexpected HUD hierarchy");
        game.campaign=campaign;
        game.level=campaign.levels[0];
        d=h.day?h.day:h.gameObject.AddComponent<DayHud>();
        h.day=d;
        d.baseColor=Pine;d.mint=Mint;d.amber=Amber;d.coral=Coral;d.ink=Ink;d.muted=Soft;
        d.lockIcon=Art("Lock");d.checkIcon=Art("Check");
        var scaler=h.GetComponent<UnityEngine.UI.CanvasScaler>();
        scaler.referenceResolution=new Vector2(1600,900);
        scaler.screenMatchMode=UnityEngine.UI.CanvasScaler.ScreenMatchMode.Expand;
        Map(c);Loadout(c);BattleHud(c);Overlay(c);Brackets(campaign);
        foreach(var old in previous) if(old)Object.DestroyImmediate(old);
        if(campaign.levels.Length>=20) Chapters(game);
        h.cardLabels=new TMP_Text[0];
        EditorUtility.SetDirty(game);
        EditorUtility.SetDirty(h);
        EditorUtility.SetDirty(d);
        EditorSceneManager.MarkSceneDirty(scene);
        if(!EditorSceneManager.SaveScene(scene))throw new System.Exception("Save failed");
        var others=EditorBuildSettings.scenes.Where(s=>s.path!=scene.path).ToList();
        int index=others.Count>0 && others[0].path=="Assets/Scenes/Hilltop.unity" ? 1 : 0;
        others.Insert(index,new EditorBuildSettingsScene(scene.path,true));
        EditorBuildSettings.scenes=others.ToArray();
        AssetDatabase.SaveAssets();
        return scene.path+" • "+h.transform.childCount+" screens";
    }
}
