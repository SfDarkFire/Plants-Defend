using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem.UI;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using Daybreak;
using TMPro;
using Object=UnityEngine.Object;

// Run from the Unity CLI with script run --file AgentScripts/BuildHilltop.cs --entry BuildHilltop.Create
public static class BuildHilltop
{
    const string Art="Assets/Art/", Folder=Art+"Hilltop/", ScenePath="Assets/Scenes/Hilltop.unity";
    static readonly Dictionary<string,Mesh> kit=new();
    static Dictionary<string,Mesh> carving;
    static Material paint,turf,stone;
    static Transform group;
    static System.Random dice;
    static float R(float a,float b) => a+(b-a)*(float)dice.NextDouble();
    static T Asset<T>(string path) where T:Object
    {
        T a=AssetDatabase.LoadAssetAtPath<T>(path);
        if (!a) throw new Exception(path);
        return a;
    }
    static Material Surface(string name,string shader)
    {
        var path=Folder+name+".mat";
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!m)
        {
            m=new Material(Shader.Find("Daybreak/"+shader));
            AssetDatabase.CreateAsset(m,path);
        }
        return m;
    }
    static Transform Group(string name) => group=new GameObject(name).transform;
    static MeshRenderer MeshAt(string name,Mesh mesh,Transform parent,Material mat,Vector3 position,float yaw,Vector3 scale)
    {
        var go=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));
        go.transform.SetParent(parent,false);
        go.transform.localPosition=position;
        go.transform.localRotation=Quaternion.Euler(0,yaw,0);
        go.transform.localScale=scale;
        go.GetComponent<MeshFilter>().sharedMesh=mesh;
        var r=go.GetComponent<MeshRenderer>();
        r.sharedMaterial=mat;
        return r;
    }
    static MeshRenderer Place(string id,float x,float y,float z,float yaw=0,float scale=1,Vector3? size=null,Material mat=null)
    {
        if (!kit.TryGetValue(id,out var mesh))
        {
            mesh=Asset<GameObject>(Art+"Neighborhood/"+id+".fbx").GetComponentInChildren<MeshFilter>().sharedMesh;
            kit.Add(id,mesh);
        }
        return MeshAt(id,mesh,group,mat?mat:paint,new Vector3(x,y,z),yaw,size??Vector3.one*scale);
    }
    static MeshRenderer Detail(string id,Material mat=null) =>
        MeshAt(id,carving[id],group,mat?mat:paint,Vector3.zero,0,Vector3.one);

    static void Crest(HilltopMenu menu)
    {
        Group("Crest").rotation=Quaternion.Euler(0,180,0);
        Detail("Hillside",turf);
        Detail("Trail",stone);
        Detail("Lanes");
        menu.stone=Group("Wayside monument");
        menu.stone.SetPositionAndRotation(new Vector3(1.73f,0,4.59f),Quaternion.Euler(0,221,0));
        Detail("Monument",stone);
        menu.adventure=Detail("Adventure",stone);
        menu.exit=Detail("Leave",stone);
        foreach (var id in new[]{"Solstice","AdventureType","LeaveType","Almanac","Creeper","Porcelain","Daisies","Preferences","RoadKeys"})
            Detail(id);
        Group("Wildflowers");
        for (int k=-1;k<=1;k+=2)
        {
            for(int j=0;j<4;j++)
            {
                Place("Granite",k*R(3.92f,4.86f),-.176f,-3.66f+j*2.087f,R(0,360),R(.74f,1.3f));
                Place("Hedge",k*R(4.21f,4.86f),-.039f,-2.61f+j*1.94f,R(0,360),R(1.18f,2.1f));
            }
            for(int i=0;i<60;i++)
            {
                float z=R(-5.4f,3.8f);
                float x=k*R(1.31f,4.45f);
                if (k==-1 && z>1) x-=1.33f;
                if(z>1.3f && k==1 && x<3.36f) continue;
                Place("Tufts",x,0,z,R(0,360),R(.66f,1.31f));
                if(i%5==0 && Mathf.Abs(x)>2.98f)
                    Place(i%3==0?"Marigolds":"Daisies",x,0,z,R(0,360),R(.43f,.85f));
            }
            Place("Oak",k*6.41f,-.2f,-1.23f,15*k,1.04f);
            Place("Cypress",k*5.19f,0,-4.15f,0,.91f);
            Place("Linden",k*8.6f,-.33f,-2.71f,180,1.44f);
        }
        Place("Oak",-5.94f,-.35f,4.79f,52,1.173f);
        Place("Granite",-4.61f,-.26f,3.49f,78,1.238f);
        Place("Linden",5.34f,-.21f,3.92f,23,1.15f);
        Place("Picket",-3.983f,-.06f,4.1f,0,.71f);
        Place("Picket",4.54f,-.06f,3.891f,18,.72f);
        for(int i=0;i<7;i++)
        {
            float x=-2.796f-i*.342f;
            Place(i%3==1?"Marigolds":"Daisies",x,0,3.67f-R(0,.64f),i*67,R(.412f,.772f));
        }
        for(int i=0;i<13;i++)
        {
            float a=i*.33f;
            float x=3.36f+Mathf.Sin(a)*.59f;
            Place(i%4==0?"Hedge":"Daisies",x,-.077f,2.87f+Mathf.Cos(a)*1.12f,36*i,R(.45f,.878f));
        }
        Place("Daisies",2.936f,-.139f,2.16f,52,.766f);
        Place("Marigolds",2.547f,-.09f,2.341f,-21,.572f);
        Place("Tufts",2.426f,.012f,2.32f,58,1.072f);
        Place("Daisies",-.39f,-.121f,4.11f,45,.673f);
        Place("Marigolds",-.292f,-.08f,3.97f,217,.471f);
    }

    static void Churchyard()
    {
        const float gate=-5.97f;
        Group("Sun gate").position=new Vector3(0,0,gate);
        Detail("Gate");
        Detail("Pillars",stone);
        Group("Boundary");
        for(int k=-1;k<=1;k+=2)
        {
            for(int j=0;j<5;j++)
            {
                float x=k*(3.289f+j*2.51f);
                Place("Wall",x,-.079f,gate,0,size:new Vector3(1,2.05f,1.04f),mat:stone);
                Place("Column",k*(4.54f+j*2.51f),-.08f,gate,0,1.05f);
                Place("Cypress",k*(4.863f+j*2.48f),0,gate-1.06f,25,R(.86f,1.49f));
            }
            for(int j=0;j<8;j++)
            {
                float z=gate-1.07f-j*2.42f;
                Place("Wall",k*14.77f,Mathf.Max(0,Ground(z))-.557f,z,90,size:new Vector3(1,2.54f,1),mat:stone);
            }
            for(int j=0;j<10;j++)
            {
                float x=k*(2.142f+j*.613f);
                Place(j%3==1?"Hedge":"Hydrangea",x,-.085f,gate+R(.667f,1.112f),R(0,350),R(.66f,1.06f));
                Place("Tufts",x,0,gate+1.462f,R(0,350),1.33f);
                Place("Daisies",x-.23f*k,-.05f,gate+R(1.22f,1.55f),0,R(.42f,.629f));
            }
        }
        Group("Burial terraces");
        float Ground(float z) => (-z-6.8f)*.413f;
        string[] stones={"Cross","Memorial","OldStone","Memorial","Cross"};
        for(int j=0;j<8;j++)
        {
            for(int i=-7;i<=7;i++)
            {
                float x=i*2.01f+(j%2)*.89f+R(-.26f,.26f);
                if (Mathf.Abs(x)<1.14f || Mathf.Abs(x)>13.69f || (j>=5 && Mathf.Abs(x+5.33f)<3.29f)) continue;
                float z=-8.14f-j*2.23f+R(-.27f,.27f);
                Place(stones[dice.Next(stones.Length)],x,Ground(z)-.118f,z,R(-22,22),R(.94f,1.65f));
            }
        }
        Place("Chapel",-5.33f,Ground(-22)-1.12f,-22,19,.832f);
        Place("Oak",5.51f,Ground(-18)-.45f,-18,-42,1.43f);
        for(int j=-6;j<=6;j++)
        {
            Place("Wall",j*2.514f,Ground(-25)-.2f,-25,0,size:new Vector3(1,1.89f,1));
            if(j%2==0) Place("Cypress",j*2.51f,Ground(-25),-25.83f,0,R(.73f,1.16f));
        }
        Group("Violet drifting fog");
        var violet=Surface("Violet","GardenMist");
        violet.SetFloat("_Density",.87f);
        EditorUtility.SetDirty(violet);
        AssetDatabase.SaveAssetIfDirty(violet);
        for(int i=-2;i<11;i++)
        {
            float z=i<0?-6.65f+i*.55f:-6.46f-i*1.977f;
            var quad=GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.DestroyImmediate(quad.GetComponent<Collider>());
            quad.name="Veil "+i;
            quad.transform.SetParent(group,false);
            quad.transform.position=new Vector3(0,Ground(z)+(i<0?.46f:1.04f),z);
            quad.transform.localScale=new Vector3(49,i<0?3.5f:5.48f,1);
            var r=quad.GetComponent<MeshRenderer>();
            r.sharedMaterial=i<0?violet:Asset<Material>(Art+"MistBank"+(i==0?1:2)+".mat");
            r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows=false;
        }
    }

    static void Valley()
    {
        Group("Lower town");
        string[] homes={"Cottage","Porch","Villa","Cottage","Villa"};
        const float floor=-4.74f;
        for(int j=0;j<4;j++)
        {
            float z=18.41f+11.95f*j;
            float yard=floor+1.85f*j;
            for(int i=-5;i<=5;i++)
            {
                float x=i*9.561f+j%2*4.731f;
                if(j==0 && i==0) continue;
                float scale=R(.676f,.805f);
                Place(j==2 && i==-2?"Chapel":homes[(15+i+2*j)%5],x,yard,z,180,scale);
                for(int side=-1;side<=1;side+=2)
                {
                    Place("Picket",x+side*2.983f,yard,z-(j==0?4.582f:5.087f),side<0?180:0,
                        size:new Vector3(1.288f,.73f,.78f));
                }
                Place("Pavers",x,yard+.04f,z-4.773f,0,size:new Vector3(1.49f,1,1.66f));
                Place((i+j)%3==0 || (j==0 && i==-1)?"Cypress":"Oak",x+4.687f+(j==0 && i==-1?-.82f:0),yard,z-R(.09f,2.95f),R(0,360),R(.45f,.749f));
                Place("Hedge",x+1.93f,yard,z-4.477f,0,1.48f);
            }
        }
        for(int k=-1;k<=1;k+=2)
        {
            for(int j=0;j<5;j++)
            {
                if (j<2) Place(homes[j],k*19.85f,floor,-.46f+j*7.493f,-90*k,.692f);
                if (j<2) Place("Linden",k*16.873f,floor,2.52f+j*7.493f,11*j,.91f);
                Place("Oak",k*(7.95f+j*2.323f),-2.45f-j*.671f,9.186f+.781f*j,R(0,360),R(.65f,.91f));
            }
        }
        Group("Town gardens");
        for (int k=-1;k<=1;k+=2)
        {
            Place("StreetLamp",k*2.08f,floor,20.56f,0,.81f);
            Place("Oak",k*3.58f,floor,19.04f,k*38,.568f);
            for (int i=0;i<5;i++)
            {
                Place("Hedge",k*(2.34f+.856f*i),floor,21.14f,0,1.062f);
                Place(i%2==0?"Lavender":"Marigolds",k*(2.524f+.829f*i),floor,20.48f,32*i,.759f);
            }
            Place("Picket",k*4.78f,floor,14.972f,90*k,.82f);
            Place("Picket",k*4.78f,floor,17.267f,90*k,.82f);
        }
        Group("Farmland");
        for(int j=0;j<21;j++)
        {
            float t=(j-10)*.207f;
            float radius=Mathf.Abs(t)<.894f?74:58;
            Place("Hill",radius*Mathf.Sin(t),R(-3.85f,-.656f),radius*Mathf.Cos(t),R(0,360),
                size:new Vector3(4,R(6.4f,11.86f),2.71f));
        }
    }

    static void Overlay(HilltopMenu menu)
    {
        var canvas=new GameObject("Interaction",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        canvas.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
        var scaler=canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution=new Vector2(1600,900);
        scaler.matchWidthOrHeight=.5f;
        var font=Asset<TMP_FontAsset>("Assets/Daybreak/Paint/YardSans.asset");
        var pine=new Color32(16,44,47,242);
        var cream=new Color32(255,244,214,255);
        var amber=new Color32(255,201,97,255);
        RectTransform Box(Transform root,string name,int w,int h,int x,int y,Color color,float anchor=.5f)
        {
            var obj=new GameObject(name,typeof(RectTransform),typeof(UnityEngine.UI.Image));
            var tr=(RectTransform)obj.transform;
            tr.SetParent(root,false);
            tr.anchorMin=tr.anchorMax=new Vector2(.5f,anchor);
            tr.sizeDelta=new Vector2(w,h);
            tr.anchoredPosition=new Vector2(x,y);
            var img=obj.GetComponent<UnityEngine.UI.Image>();
            img.color=color;
            img.raycastTarget=false;
            return tr;
        }
        TMP_Text Text(RectTransform parent,string name,string caption,int size,int x,int y,int width,Color color)
        {
            var go=new GameObject(name,typeof(RectTransform));
            go.transform.SetParent(parent,false);
            var tmp=go.AddComponent<TextMeshProUGUI>();
            tmp.rectTransform.sizeDelta=new Vector2(width,size+13);
            tmp.rectTransform.anchoredPosition=new Vector2(x,y);
            tmp.font=font;
            tmp.text=caption;
            tmp.fontSize=size;
            tmp.color=color;
            tmp.raycastTarget=false;
            tmp.alignment=TextAlignmentOptions.Center;
            return tmp;
        }
        var dot=Box(canvas.transform,"Aim",7,7,0,0,pine);
        Box(dot,"Center",4,4,0,0,cream);
        menu.reticle=dot.gameObject;
        var hint=Box(canvas.transform,"Action",279,57,0,65,pine,0);
        var key=Box(hint,"Keycap",37,35,-109,0,amber);
        Text(key,"Key","E",24,0,1,33,pine);
        menu.action=Text(hint,"Caption","Выбрать уровень",22,20,1,225,cream);
        menu.hint=hint.gameObject;
        var dialog=Box(canvas.transform,"Exit",446,146,0,0,pine);
        Box(dialog,"Border",446,4,0,71,amber);
        Text(dialog,"Question","Выйти из игры?",32,0,23,425,cream);
        Text(dialog,"Choice","E   Выйти          Esc   Отмена",22,0,-29,418,amber);
        menu.confirmation=dialog.gameObject;
        menu.hint.SetActive(false);
        menu.confirmation.SetActive(false);
        var events=new GameObject("EventSystem",typeof(EventSystem));
        events.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
    }

    static void DifficultyPanel(HilltopMenu menu)
    {
        menu.vase=menu.stone.Find("Porcelain").GetComponent<Renderer>();
        menu.plaque=menu.stone.Find("Preferences").GetComponent<Renderer>();
        var corner=Asset<Sprite>("Assets/Daybreak/Paint/Corner.png");
        var canvas=menu.hint.transform.parent;
        var font=Asset<TMP_FontAsset>("Assets/Daybreak/Paint/YardSans.asset");
        var cream=new Color32(255,244,214,255);
        var amber=new Color32(255,201,97,255);
        RectTransform Box(Transform root,string name,int w,int h,int x,int y,Color color,float anchor=.5f)
        {
            var obj=new GameObject(name,typeof(RectTransform),typeof(UnityEngine.UI.Image));
            var tr=(RectTransform)obj.transform;
            tr.SetParent(root,false);
            tr.anchorMin=tr.anchorMax=new Vector2(.5f,anchor);
            tr.sizeDelta=new Vector2(w,h);
            tr.anchoredPosition=new Vector2(x,y);
            var img=obj.GetComponent<UnityEngine.UI.Image>();
            if(w>32 && h>32)
            {
                img.sprite=corner;
                img.type=UnityEngine.UI.Image.Type.Sliced;
            }
            img.color=color;
            img.raycastTarget=false;
            return tr;
        }
        TMP_Text Text(RectTransform parent,string name,string caption,int size,int x,int y,int width,Color color)
        {
            var go=new GameObject(name,typeof(RectTransform));
            go.transform.SetParent(parent,false);
            var tmp=go.AddComponent<TextMeshProUGUI>();
            tmp.rectTransform.sizeDelta=new Vector2(width,size+13);
            tmp.rectTransform.anchoredPosition=new Vector2(x,y);
            tmp.font=font;
            tmp.text=caption;
            tmp.fontSize=size;
            tmp.color=color;
            tmp.raycastTarget=false;
            tmp.alignment=TextAlignmentOptions.Center;
            return tmp;
        }

        UnityEngine.UI.Button Click(RectTransform tr)
        {
            tr.GetComponent<UnityEngine.UI.Image>().raycastTarget=true;
            var button=tr.gameObject.AddComponent<UnityEngine.UI.Button>();
            button.targetGraphic=tr.GetComponent<UnityEngine.UI.Image>();
            button.navigation=new Navigation { mode=Navigation.Mode.None };
            var palette=button.colors;
            palette.highlightedColor=new Color(1.3f,1.3f,1.3f);
            palette.pressedColor=new Color(.81f,.86f,.86f);
            palette.fadeDuration=.075f;
            button.colors=palette;
            return button;
        }
        var shade=Box(canvas,"Settings overlay",0,0,0,0,new Color32(5,24,31,176));
        shade.anchorMin=Vector2.zero;
        shade.anchorMax=Vector2.one;
        shade.GetComponent<UnityEngine.UI.Image>().raycastTarget=true;
        var panel=shade.gameObject.AddComponent<HilltopSettings>();
        panel.menu=menu;
        menu.settings=panel;
        var ink=new Color32(13,44,47,255);
        var secondary=new Color32(188,218,214,255);
        var pineLight=new Color32(32,70,72,255);
        Box(shade,"Shadow",588,562,0,-6,new Color32(5,27,29,158));
        var card=Box(shade,"Settings",582,552,0,0,ink);
        Box(card,"Rule",516,2,0,190,new Color32(56,100,92,255));
        var title=Text(card,"Title","Настройки",35,-82,231,350,cream);
        title.fontStyle=FontStyles.Bold;
        title.alignment=TextAlignmentOptions.MidlineLeft;
        void Portrait(string name,int x,int y,int size)
        {
            var icon=Box(card,name,size,size,x,y,Color.white).GetComponent<UnityEngine.UI.Image>();
            icon.type=UnityEngine.UI.Image.Type.Simple;
            icon.sprite=Asset<Sprite>("Assets/Art/Portraits/"+name+".png");
        }
        Portrait("Gardener",221,233,72);
        Portrait("Pod",163,232,63);
        Text(card,"Difficulty","Сложность",20,-196,167,124,secondary).alignment=TextAlignmentOptions.MidlineLeft;
        Text(card,"Navigation","W / S   Выбор",17,-53,167,124,new Color32(153,196,184,255));
        Text(card,"Points","Очки спавнера",20,151,167,211,secondary).alignment=TextAlignmentOptions.MidlineRight;
        panel.choices=new UnityEngine.UI.Button[4];
        panel.labels=new TMP_Text[4];
        panel.percentages=new TMP_Text[4];
        panel.markers=new UnityEngine.UI.Image[4];
        for(int i=0;i<4;i++)
        {
            var choice=(Difficulty)i;
            var row=Box(card,choice.ToString(),516,58,0,113-68*i,pineLight);
            panel.choices[i]=Click(row);
            var label=Text(row,"Mode",GameDifficulty.Name(choice),24,-68,0,263,cream);
            label.alignment=TextAlignmentOptions.MidlineLeft;
            label.fontStyle=FontStyles.Bold;
            panel.labels[i]=label;
            var amount=Text(row,"Percent",GameDifficulty.Percent(choice)+"%",24,176,0,116,amber);
            amount.alignment=TextAlignmentOptions.MidlineRight;
            panel.percentages[i]=amount;
            var check=Box(row,"Selected",26,26,-227,0,ink).GetComponent<UnityEngine.UI.Image>();
            check.sprite=Asset<Sprite>("Assets/Art/Portraits/Check.png");
            panel.markers[i]=check;
        }
        Text(card,"Exception","На бой с Маховиком сложность не влияет",19,0,-152,540,secondary);
        var cancel=Box(card,"Back",210,54,-153,-215,pineLight);
        panel.cancel=Click(cancel);
        Text(cancel,"Cancel","Esc   Отмена",21,0,0,197,cream);
        var save=Box(card,"Save",294,54,111,-215,amber);
        panel.save=Click(save);
        Text(save,"Apply","E   Сохранить",22,0,0,260,ink).fontStyle=FontStyles.Bold;
        shade.gameObject.SetActive(false);
    }

    public static string UpdateSettings()
    {
        var scene=SceneManager.GetActiveScene();
        if (EditorApplication.isPlaying || scene.path!=ScenePath || scene.isDirty)
            throw new InvalidOperationException("Open a saved Hilltop scene first");
        var menu=Object.FindAnyObjectByType<HilltopMenu>();
        if (menu.settings) Object.DestroyImmediate(menu.settings.gameObject);
        DifficultyPanel(menu);
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene)) throw new Exception(ScenePath);
        return "Settings saved";
    }

    public static string Create()
    {
        if(EditorApplication.isPlaying || SceneManager.sceneCount!=1 || SceneManager.GetActiveScene().isDirty)
            throw new Exception("Save changes and stop first");
        dice=new System.Random(801);
        kit.Clear();
        carving=Asset<GameObject>(Folder+"Hilltop.fbx").GetComponentsInChildren<MeshFilter>(true)
            .ToDictionary(f=>f.name,f=>f.sharedMesh);
        paint=Asset<Material>(Art+"Garden.mat");
        turf=Asset<Material>(Art+"Turf.mat");
        stone=Surface("Sandstone","Orchard");
        stone.SetFloat("_Stone",1);
        stone.SetColor("_BaseColor",new Color(.909f,.884f,.885f));
        EditorUtility.SetDirty(stone);
        AssetDatabase.SaveAssetIfDirty(stone);
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        RenderSettings.skybox=Surface("Sky","HighSky");
        var sun=new GameObject("Morning").AddComponent<Light>();
        sun.type=LightType.Directional;
        sun.transform.rotation=Quaternion.Euler(47,64,0);
        sun.shadows=LightShadows.Soft;
        sun.intensity=1.25f;
        RenderSettings.sun=sun;
        var menu=new GameObject("Hilltop").AddComponent<HilltopMenu>();
        var eye=new GameObject("Main Camera",typeof(Camera),typeof(AudioListener));
        eye.tag="MainCamera";
        menu.eye=eye.GetComponent<Camera>();
        menu.eye.nearClipPlane=.045f;
        menu.eye.farClipPlane=135;
        menu.eye.fieldOfView=61;
        menu.eye.allowMSAA=true;
        eye.transform.SetPositionAndRotation(new Vector3(0,1.68f,0),Quaternion.Euler(1.5f,0,0));
        Crest(menu);
        Churchyard();
        Valley();
        Overlay(menu);
        DifficultyPanel(menu);
        if (!EditorSceneManager.SaveScene(scene,ScenePath)) throw new Exception(ScenePath);
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)}
            .Concat(EditorBuildSettings.scenes.Where(s=>s.path!=ScenePath)).ToArray();
        if (SceneView.lastActiveSceneView)
            SceneView.lastActiveSceneView.LookAt(eye.transform.position+eye.transform.forward*4,
                eye.transform.rotation,2.8f,false,true);
        return "Saved "+ScenePath+" with "+carving.Count+" Blender meshes";
    }
}
