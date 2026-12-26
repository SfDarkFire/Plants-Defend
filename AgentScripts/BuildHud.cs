using Daybreak;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using TMPro;
using System.IO;

public static class BuildHud
{
    static Sprite round;
    static TMP_FontAsset font;
    static Color Ink = RGB("122E31"), Pine = RGB("204648"), Paper = RGB("FFF9E8"), Mint = RGB("9DF48C"),
                 Gold = RGB("FFCA47"), Soft = RGB("BAD9CB");
    static Vector2 Left = new Vector2(0,.5f), Center = new Vector2(.5f,.5f), Bottom = new Vector2(.5f,0),
                   Top = new Vector2(.5f,1), NW = new Vector2(0,1), NE = Vector2.one;
    static Color RGB(string hex)
    {
        ColorUtility.TryParseHtmlString("#"+hex,out Color c);
        return c;
    }

    static RectTransform Box(Transform parent,string name,float x,float y,float w,float h,Vector2? anchor=null)
    {
        var t = (RectTransform)new GameObject(name,typeof(RectTransform)).transform;
        t.SetParent(parent,false);
        t.anchorMin=t.anchorMax=anchor??Center;
        t.sizeDelta=new Vector2(w,h);
        t.anchoredPosition=new Vector2(x,y);
        return t;
    }

    static Image Tile(Transform p,string name,float x,float y,float w,float h,Color c,Vector2? align=null)
    {
        var img=Box(p,name,x,y,w,h,align).gameObject.AddComponent<Image>();
        img.sprite=round;
        img.type=Image.Type.Sliced;
        img.color=c;
        img.raycastTarget=false;
        return img;
    }

    static TMP_Text Text(Transform p,string value,float x,float y,float w,float size,Color c,bool bold=true,
        TextAlignmentOptions align=TextAlignmentOptions.Center)
    {
        var t=Box(p,"Label",x,y,w,size*1.6f).gameObject.AddComponent<TextMeshProUGUI>();
        t.font=font;
        t.fontSize=size;
        t.color=c;
        t.fontStyle=bold?FontStyles.Bold:FontStyles.Normal;
        t.alignment=align;
        t.textWrappingMode=TextWrappingModes.NoWrap;
        t.text=value;
        t.raycastTarget=false;
        return t;
    }

    static Button Action(Transform p,string name,string text,float y, Color fill,bool dark=true)
    {
        var img=Tile(p,name,0,y,420,72,fill);
        img.raycastTarget=true;
        var b=img.gameObject.AddComponent<Button>();
        b.targetGraphic=img;
        var colors=b.colors;
        colors.highlightedColor=new Color(.91f,1,.78f);
        colors.pressedColor=new Color(.7f,.85f,.63f);
        b.colors=colors;
        Text(img.transform,text,0,1,396,28,dark?Ink:Paper);
        return b;
    }

    static void Emblem(Transform p,float x,float y)
    {
        var sun=Tile(p,"Sun",x,y,42,42,Gold).transform;
        sun.localEulerAngles=Vector3.forward*45;
        Tile(sun,"Core",0,0,20,20,Paper);
        for(int i=0;i<4;i++)
        {
            var a=Quaternion.Euler(0,0,i*90)*Vector3.up*30;
            Tile(sun,"Ray",a.x,a.y,9,9,Gold);
        }
    }

    static Transform Panel(Transform parent,string name,float height)
    {
        var bg=Tile(parent,name,320,0,506,height,Ink,Left);
        Tile(bg.transform,"Rule",0,height/2-3,405,6,Mint);
        return bg.transform;
    }

    static void Assets()
    {
        const string path="Assets/Daybreak/Paint/Corner.png";
        var texture=new Texture2D(48,48,TextureFormat.RGBA32,false);
        for(int x=0;x<48;x++)
        for(int y=0;y<48;y++)
        {
            float a=Mathf.Clamp01(20-Vector2.Distance(new Vector2(x,y),new Vector2(Mathf.Clamp(x,19,28),Mathf.Clamp(y,19,28))));
            texture.SetPixel(x,y,new Color(1,1,1,a));
        }
        texture.Apply();
        File.WriteAllBytes(path,texture.EncodeToPNG());
        Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(path);
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType=TextureImporterType.Sprite;
        importer.spriteImportMode=SpriteImportMode.Single;
        importer.spriteBorder=Vector4.one*21;
        importer.mipmapEnabled=false;
        importer.textureCompression=TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        round=AssetDatabase.LoadAssetAtPath<Sprite>(path);
        var face=AssetDatabase.LoadAssetAtPath<Font>("Assets/TextMesh Pro/Fonts/LiberationSans.ttf");
        font=TMP_FontAsset.CreateFontAsset(face,72,8,UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA,1024,1024);
        font.name="YardSans";
        AssetDatabase.CreateAsset(font,"Assets/Daybreak/Paint/YardSans.asset");
        AssetDatabase.AddObjectToAsset(font.atlasTexture,font);
        AssetDatabase.AddObjectToAsset(font.material,font);
        Bake(font,face);
        AssetDatabase.SaveAssets();
    }

    // Keep existing font, material and texture file IDs used by the scenes.
    // Rebuild this atlas when the game's supported alphabet changes.
    public static string BakeYardSans()
    {
        if(EditorApplication.isPlaying || EditorApplication.isCompiling)
            throw new System.InvalidOperationException("Run the font bake in Edit Mode.");
        var target=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Daybreak/Paint/YardSans.asset");
        var face=AssetDatabase.LoadAssetAtPath<Font>("Assets/TextMesh Pro/Fonts/LiberationSans.ttf");
        Bake(target,face);
        AssetDatabase.SaveAssetIfDirty(target);
        return $"{target.name}: {target.characterTable.Count} characters, {target.atlasTexture.width} x {target.atlasTexture.height}";
    }

    static void Bake(TMP_FontAsset target,Font face)
    {
        const string ru="АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюя";
        string characters=ru+"×•–—«»…№±°";
        for(char c=' ';c<='~';c++) characters+=c;
        var data=new SerializedObject(target);
        data.FindProperty("m_SourceFontFile").objectReferenceValue=face;
        data.FindProperty("m_ClearDynamicDataOnBuild").boolValue=false;
        data.ApplyModifiedPropertiesWithoutUndo();
        target.atlasPopulationMode=AtlasPopulationMode.Dynamic;
        target.isMultiAtlasTexturesEnabled=false;
        target.ClearFontAssetData(true);
        target.ReadFontAssetDefinition();
        if(!target.TryAddCharacters(characters,out string missing,true))
            throw new System.Exception("Incomplete YardSans atlas: "+missing);
        target.atlasPopulationMode=AtlasPopulationMode.Static;
        target.ReadFontAssetDefinition();
        target.material.mainTexture=target.atlasTexture;
        EditorUtility.SetDirty(target.atlasTexture);
        EditorUtility.SetDirty(target.material);
        EditorUtility.SetDirty(target);
    }

    public static string Create()
    {
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        var game=Object.FindAnyObjectByType<YardGame>();
        if(!game || game.hud || scene.isDirty || Object.FindAnyObjectByType<Canvas>()) throw new System.Exception("Expected clean yard without HUD.");
        Assets();
        var canvas=new GameObject("YardCanvas",typeof(RectTransform)).AddComponent<Canvas>();
        canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        var scaler=canvas.gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution=new Vector2(1600,900);
        scaler.matchWidthOrHeight=.5f;
        canvas.gameObject.AddComponent<GraphicRaycaster>();
        var input=new GameObject("Events",typeof(EventSystem)).AddComponent<InputSystemUIInputModule>();
        input.AssignDefaultActions();
        var h=canvas.gameObject.AddComponent<YardHud>();
        game.hud=h;
        var c=canvas.transform;
        var title=Panel(c,"Title",562);
        h.title=title.gameObject;
        Emblem(title,0,208);
        Text(title,"РОСТКИ",0,108,464,76,Paper);
        Text(title,"РАССВЕТА",0,32,464,76,Mint);
        Text(title,"Передний двор    •    День",0,-64,452,28,Paper,false);
        Text(title,"5 линий      /      3 волны",0,-108,442,22,Soft);
        h.start=Action(title,"Choose","Выбрать растения",-198,Gold);

        var choices=Panel(c,"Loadout",678);
        h.choices=choices.gameObject;
        Text(choices,"ВАШ НАБОР",0,270,430,45,Mint);
        Text(choices,"Нажмите, чтобы изменить порядок",0,213,460,23,Paper,false);
        int n=game.level.plants.Length;
        h.numbers=new TMP_Text[n];
        h.options=new Button[n];
        for(int i=0;i<n;i++)
        {
            var p=game.level.plants[i];
            var rim=Tile(choices,"Pick"+i,0,117-i*112,424,102,Mint);
            rim.raycastTarget=true;
            var button=rim.gameObject.AddComponent<Button>();
            button.targetGraphic=rim;
            h.options[i]=button;
            var row=Tile(rim.transform,"Inside",0,0,416,94,Pine).transform;
            var slot=Tile(row,"Slot",-163,0,53,53,Mint);
            h.numbers[i]=Text(slot.transform,(i+1).ToString(),0,0,46,26,Ink);
            Text(row,p.title,7,17,243,29,Paper,true,TextAlignmentOptions.Left);
            Text(row,p.IsGenerator?"Даёт энергию":"Стреляет по линии",7,-17,243,21,Soft,false,TextAlignmentOptions.Left);
            Text(row,p.price.ToString(),162,0,67,30,Gold);
        }
        Text(choices,"Враги    •    Обычный и в броне",0,-91,435,23,Soft);
        h.deploy=Action(choices,"Deploy","Начать оборону",-176,Gold);
        h.back=Action(choices,"Back","Назад",-263,Pine,false);
        choices.gameObject.SetActive(false);

        var pause=Panel(c,"Pause",446);
        h.pause=pause.gameObject;
        Text(pause,"ПАУЗА",0,145,440,48,Mint);
        Text(pause,"WASD   Ходить      1–8   Выбрать",0,74,430,23,Paper,false);
        Text(pause,"E   Посадить       Esc   Вернуться",0,34,430,23,Paper,false);
        h.resume=Action(pause,"Resume","Продолжить",-58,Gold);
        h.leave=Action(pause,"Leave","В меню",-143,Pine,false);
        pause.gameObject.SetActive(false);

        var end=Panel(c,"Result",484);
        h.result=end.gameObject;
        h.heading=Text(end,"Победа!",0,147,456,65,Mint);
        h.outcome=Text(end,"Дом в безопасности",0,65,451,32,Paper);
        h.stats=Text(end,"",0,12,460,24,Soft,false);
        h.retry=Action(end,"Retry","Ещё раз",-79,Gold);
        h.home=Action(end,"Menu","В меню",-163,Pine,false);
        end.gameObject.SetActive(false);

        var play=Box(c,"HUD",0,0,0,0);
        play.anchorMin=Vector2.zero;
        play.anchorMax=Vector2.one;
        h.play=play.gameObject;
        var wallet=Tile(play,"Energy",131,-75,202,91,Ink,NW).transform;
        Emblem(wallet,-48,0);
        h.energy=Text(wallet,"100",36,0,110,40,Gold);
        var bar=Tile(play,"Wave",0,-73,306,96,Ink,Top).transform;
        h.wave=Text(bar,"",0,17,292,29,Paper);
        h.countdown=Text(bar,"",0,-19,292,22,Mint,false);
        var status=Tile(play,"Lanes",-162,-78,262,102,Ink,NE).transform;
        h.warning=Text(status,"КОСИЛКИ",0,24,248,22,Paper);
        h.lines=new Image[game.level.lanes];
        for(int i=0;i<h.lines.Length;i++)
        {
            var line=Tile(status,"Lane"+i,(i-2)*46,-15,38,38,Mint);
            Text(line.transform,(i+1).ToString(),0,0,32,21,Ink);
            h.lines[i]=line;
        }
        h.cards=new GameObject[n];
        h.borders=new Image[n];
        h.cardLabels=new TMP_Text[n];
        h.prices=new TMP_Text[n];
        for(int i=0;i<n;i++)
        {
            var rim=Tile(play,"Seed"+i,(i-.5f)*286,76,276,88,Ink,Bottom);
            h.cards[i]=rim.gameObject;
            h.borders[i]=rim;
            var info=Tile(rim.transform,"Inside",0,0,266,78,Ink).transform;
            var badge=Tile(info,"Key",-97,0,43,43,Pine);
            Text(badge.transform,(i+1).ToString(),0,0,38,24,Paper);
            h.cardLabels[i]=Text(info,"",1,1,147,24,Paper);
            h.prices[i]=Text(info,"",99,0,62,26,Gold);
        }
        Tile(play,"Dot",0,0,16,16,Ink);
        Tile(play,"Point",0,0,10,10,Paper);
        var tip=Tile(play,"Hint",0,-61,328,47,Ink);
        h.hint=Text(tip.transform,"",0,0,306,22,Mint);
        var help=Tile(play,"Controls",0,156,564,42,Ink,Bottom);
        Text(help.transform,"WASD   Ходить      •      E   Посадить      •      Esc   Пауза",0,0,546,20,Paper,false);
        h.free=AssetDatabase.LoadAssetAtPath<Material>("Assets/Daybreak/Paint/BrightEEFF64.mat");
        h.blocked=AssetDatabase.LoadAssetAtPath<Material>("Assets/Daybreak/Paint/BrightFF614B.mat");
        play.gameObject.SetActive(false);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        return scene.path;
    }
}
