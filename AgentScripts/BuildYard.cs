using Daybreak;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using System.Collections.Generic;
using System.Linq;
using Object = UnityEngine.Object;

// Editor-only recipe for a fresh yard. Run with unity command script run --file AgentScripts/BuildYard.cs --entry BuildYard.Create
public static class BuildYard
{
    const string Folder = "Assets/Daybreak/";
    const string ScenePath = "Assets/Scenes/Daybreak.unity";
    static YardLevel level;
    static readonly Dictionary<string, Material> palette = new();
    static Transform root;
    static readonly Vector3 O = Vector3.zero;
    static readonly Vector3 I = Vector3.one;
    const string Ink = "213441", Leaf = "359955", Gold = "FFC438", Ivory = "FFF4CF", Wood = "B86C42";

    static T Data<T>(string name) where T : ScriptableObject
    {
        T a = ScriptableObject.CreateInstance<T>();
        AssetDatabase.CreateAsset(a, Folder + "Data/" + name + ".asset");
        return a;
    }

    static Material Paint(string hex)
    {
        if (palette.TryGetValue(hex, out var m)) return m;
        bool flat = hex.StartsWith("+");
        m = new Material(Shader.Find(flat ? "Universal Render Pipeline/Unlit" : "Universal Render Pipeline/Lit"));
        ColorUtility.TryParseHtmlString("#" + hex.TrimStart('+'), out Color c);
        m.SetColor("_BaseColor", c);
        if (!flat) m.SetFloat("_Smoothness", .06f);
        m.enableInstancing = true;
        AssetDatabase.CreateAsset(m, Folder + "Paint/" + hex.Replace("+", "Bright") + ".mat");
        return palette[hex] = m;
    }

    static Transform Group(string name, Vector3 at, Transform parent = null)
    {
        var t = new GameObject(name).transform;
        t.SetParent(parent, false);
        t.localPosition = at;
        return t;
    }

    static Transform Part(Transform parent, string name, Vector3 pos, Vector3 size, string hex,
        PrimitiveType shape = PrimitiveType.Cube, float tilt = 0)
    {
        var go = GameObject.CreatePrimitive(shape);
        go.name = name;
        Object.DestroyImmediate(go.GetComponent<Collider>());
        var t = go.transform;
        t.SetParent(parent, false);
        t.localPosition = pos;
        t.localScale = size;
        t.localEulerAngles = new Vector3(0,0,tilt);
        if(hex != null) go.GetComponent<Renderer>().sharedMaterial = Paint(hex);
        return t;
    }

    static Transform Ball(Transform p, Vector3 pos, Vector3 size, string hex, float tilt = 0) =>
        Part(p,"Orb",pos,size,hex,PrimitiveType.Sphere,tilt);

    static GameObject Save(Transform t)
    {
        var obj = PrefabUtility.SaveAsPrefabAsset(t.gameObject, Folder + "Prefabs/" + t.name + ".prefab");
        Object.DestroyImmediate(t.gameObject);
        return obj;
    }

    static PlantType Plant(bool solar)
    {
        var t = Group(solar ? "Halo" : "Pod",O);
        var p = Data<PlantType>(t.name);
        p.title = solar ? "Златоцвет" : "Стручок";
        p.price = solar ? 40 : 60;
        p.health = solar ? 65 : 90;
        p.interval = solar ? 7 : 1.18f;
        p.damage = solar ? 0 : 20;
        Ball(t,new Vector3(0,.15f,0),new Vector3(1.05f,.32f,.92f),"207857");
        Part(t,"Stem",new Vector3(0,.57f,0),new Vector3(.21f,.54f,.21f),Leaf,PrimitiveType.Cylinder);
        foreach (int side in new[]{-1,1})
            Ball(t,new Vector3(.38f*side,.42f,0),new Vector3(.79f,.25f,.46f),"9ADC43",side*34);
        if (solar)
        {
            for(int i=0;i<10;i++)
            {
                var q = Quaternion.Euler(0,0,36*i);
                var petal = Part(t,"Halo",Vector3.up*1.35f+q*Vector3.up*.51f,
                    new Vector3(.36f,.25f,.23f),i%2==0?Gold:"FF873B");
                petal.rotation=q;
            }
            Ball(t,Vector3.up*1.35f,I*.8f,"+FFE164");
        }
        else
        {
            Ball(t,Vector3.up*1.07f,new Vector3(1,.83f,1.1f),"256D76");
            Ball(t,new Vector3(0,1.3f,-.1f),new Vector3(1,.65f,.91f),"53D9AF");
            Part(t,"Bud",new Vector3(0,1.15f,.44f),new Vector3(.34f,.23f,.34f),"DAF669",PrimitiveType.Cylinder).localEulerAngles=new Vector3(90,0,0);
            Ball(t,new Vector3(0,1.15f,.66f),I*.41f,Ink);
        }
        for(int i=-1;i<=1;i+=2)
        {
            Ball(t,new Vector3(i*.15f,1.3f,solar?-.376f:-.54f),new Vector3(.089f,.16f,.06f),Ink);
        }
        p.prefab=Save(t);
        return p;
    }

    static EnemyType Enemy(bool armored)
    {
        var t=Group(armored?"Rivets":"Drifter",O);
        var e=Data<EnemyType>(t.name);
        e.health=60; e.armor=armored?80:0; e.bite=18; e.speed=armored?1.12f:1.32f; e.biteDelay=.95f;
        Part(t,"Coat",Vector3.up*1.02f,new Vector3(.69f,.8f,.48f),armored?"974067":"833C99");
        Part(t,"Head",new Vector3(0,1.7f,-.12f),new Vector3(.76f,.69f,.7f),"9AD7BA",PrimitiveType.Cube,7);
        Part(t,"Mouth",new Vector3(0,1.52f,-.48f),new Vector3(.22f,.066f,.045f),Ink);
        foreach(int s in new[]{-1,1})
        {
            var leg=Group(s<0?"LeftFoot":"RightFoot",new Vector3(s*.19f,.65f,0),t);
            Part(leg,"Boot",new Vector3(0,-.32f,0),new Vector3(.27f,.64f,.32f),Ink);
            Part(t,"Arm",new Vector3(.45f*s,1.1f,-.38f),new Vector3(.21f,.22f,1),"75BCA3");
            Ball(t,new Vector3(s*.175f,1.78f,-.49f),I*.196f,Ink);
            Ball(t,new Vector3(s*.175f,1.77f,-.58f),I*.082f,"+FFE06C");
        }
        if (armored)
        {
            var plates=Group("Plates",O,t);
            Part(plates,"Visor",new Vector3(0,2.06f,-.12f),new Vector3(1.03f,.32f,.98f),"495985");
            Part(plates,"Band",new Vector3(0,1.94f,-.13f),new Vector3(1.08f,.095f,1),Gold);
            Part(plates,"Guard",new Vector3(0,1.14f,-.17f),new Vector3(1.2f,.56f,.62f),"657194");
        }
        e.prefab=Save(t);
        return e;
    }

    static void Units()
    {
        level=Data<YardLevel>("FrontYard");
        level.plants=new[]{Plant(true), Plant(false)};
        var normal=Enemy(false);
        var heavy=Enemy(true);
        var mower=Group("Mower",O);
        Part(mower,"Body",Vector3.up*.34f,new Vector3(1.24f,.37f,.94f),"ED4934");
        Part(mower,"Motor",Vector3.up*.58f,new Vector3(.68f,.24f,.62f),Gold);
        foreach(int i in new[]{-1,1})
        {
            foreach(int k in new[]{-1,1})
                Ball(mower,new Vector3(i*.6f,.2f,k*.32f),new Vector3(.25f,.43f,.43f),Ink);
            Part(mower,"Bar",new Vector3(.4f*i,.82f,-.59f),new Vector3(.07f,1,.07f),Ink).localEulerAngles=new Vector3(-28,0,0);
        }
        Part(mower,"Grip",new Vector3(0,1.26f,-.82f),new Vector3(.9f,.09f,.09f),Ink);
        level.mower=Save(mower);
        var seed=Group("Seed",O);
        Ball(seed,O,I*.31f,"+DCFF44");
        level.shot=Save(seed);
        var sun=Group("Ember",O);
        Part(sun,"Core",O,I*.45f,"+FFF08C");
        foreach(int i in new[]{-1,1})
        {
            Part(sun,"Ray",new Vector3(i*.4f,0,0),new Vector3(.18f,.12f,.12f),"+FFAA11");
            Part(sun,"Ray",new Vector3(0,i*.4f,0),new Vector3(.12f,.18f,.12f),"+FFAA11");
        }
        level.sun=Save(sun);
        var frame=Group("Target",O);
        foreach (int i in new[]{-1,1})
        {
            Part(frame,"Side",new Vector3(i*1.29f,.07f,0),new Vector3(.08f,.05f,2.27f),"+EEFF64");
            Part(frame,"Edge",new Vector3(0,.07f,i*1.1f),new Vector3(2.64f,.05f,.08f),"+EEFF64");
        }
        level.marker=Save(frame);

        // Lane numbers here are one-based. Negative values denote an armored walker.
        Wave Schedule(int n, int prep, params int[] order)
        {
            var w=Data<Wave>("Wave"+n);
            w.preparation=prep;
            w.arrivals=order.Select((lane,i)=>new Arrival {lane=Mathf.Abs(lane)-1, delay=i*(n==1?5:n==2?3:2),
                type=lane<0?heavy:normal}).ToArray();
            return w;
        }
        level.waves=new[]{Schedule(1,10,3,3,3),Schedule(2,7,2,4,-2,4,2,-4),
            Schedule(3,8,1,5,3,-4,-1,2,-5,3,4,-2,1,-3,5,2,4)};
    }

    static void House(float x, float z, float angle, string siding, int floors)
    {
        Transform house=Group("House",new Vector3(x,0,z),root);
        house.localEulerAngles=Vector3.up*angle;
        float h=3.55f*floors;
        Part(house,"Siding",Vector3.up*h*.5f,new Vector3(9,h,7.5f),siding);
        for(int i=-1;i<=1;i+=2)
        {
            Part(house,"Trim",new Vector3(i*4.4f,h*.5f,3.8f),new Vector3(.21f,h,.17f),Ivory);
            Part(house,"Roof",new Vector3(i*2.35f,h+.98f,0),new Vector3(5.56f,.44f,8.5f),"46466A",PrimitiveType.Cube,-i*25);
        }
        for(int i=0;i<8;i++)
            Part(house,"Gable",new Vector3(0,h+i*.27f,0),new Vector3(8.76f-i*1.16f,.3f,7.5f),siding);
        Part(house,"Chimney",new Vector3(-2.6f,h+1.5f,-1.7f),new Vector3(.84f,2.9f,.83f),"994A3B");
        Part(house,"Door",new Vector3(0,1.3f,3.83f),new Vector3(1.47f,2.6f,.2f),"285567");
        for (int i=0;i<floors;i++)
        for(int j=-1;j<=1;j++)
        {
            if (j==0 && i==0) continue;
            var p=new Vector3(2.84f*j,1.86f+i*3.4f,3.84f);
            Part(house,"Frame",p,new Vector3(1.68f,1.94f,.18f),Ivory);
            for(int s=-1;s<=1;s+=2)
                Part(house,"Glass",p+new Vector3(s*.372f,0,.1f),new Vector3(.65f,1.62f,.09f),"538AA7");
        }
    }

    static void SideWindows(Transform house)
    {
        int floors=Mathf.RoundToInt(house.Find("Siding").localScale.y/3.55f);
        foreach (int side in new[]{-1,1})
        for (int i=0;i<floors;i++)
        for (int j=-1;j<=1;j+=2)
        {
            var center=new Vector3(side*4.54f,1.81f+3.46f*i,1.91f*j);
            Part(house,"SideFrame",center,new Vector3(.16f,1.9f,1.54f),Ivory);
            for (int k=-1;k<=1;k+=2)
                Part(house,"Glass",center+new Vector3(side*.1f,k*.41f,0),new Vector3(.065f,.73f,1.31f),"538AA7");
            Part(house,"Sill",center-Vector3.up*.92f,new Vector3(.42f,.13f,1.78f),Ivory);
        }
    }

    static void Tree(Vector3 pos,float scale)
    {
        var t=Group("Tree",pos,root);
        Part(t,"Bark",Vector3.up*1.8f,new Vector3(.57f,3.6f,.59f),"89503F");
        Ball(t,Vector3.up*4.8f,new Vector3(3.76f,4.4f,3.88f),"278961");
        Ball(t,new Vector3(-1.16f,4.63f,0),I*2.86f,"5BB942");
        Ball(t,new Vector3(.36f,5.84f,.14f),I*3,"83C046");
        t.localScale=I*scale;
    }

    static void Street()
    {
        Part(root,"Ground",Vector3.down*.24f,new Vector3(160,.35f,160),"66B455");
        Part(root,"Grass",new Vector3(0,-.055f,9),new Vector3(17.6f,.09f,24),"529A48");
        for(int i=0;i<level.lanes;i++)
        for(int j=0;j<level.cells;j++)
            Part(root,"Plot_"+(i+1)+"_"+(j+1),level.Position(i,j),new Vector3(level.laneWidth-.075f,.062f,level.spacing-.07f),
                (i+j)%2==0?"87CD55":"99D85D");
        Part(root,"Walk",new Vector3(0,-.07f,21.6f),new Vector3(80,.17f,1.35f),"DACBB9");
        Part(root,"Asphalt",new Vector3(0,-.07f,25.24f),new Vector3(90,.109f,6),"55647B");
        Part(root,"FarWalk",new Vector3(0,-.06f,28.76f),new Vector3(80,.18f,1.16f),"DACBB9");
        for(int i=-10;i<=10;i++)
            Part(root,"Divider",new Vector3(3.2f*i,.002f,25.25f),new Vector3(1.9f,.023f,.12f),Ivory);
        House(0,-6.9f,0,"72BCC4",2);
        foreach (int side in new[]{-1,1})
        {
            for(int i=0;i<41;i++)
            {
                float height=1.64f+.12f*Mathf.Sin(i*23);
                Part(root,"Fence",new Vector3(side*8.46f,height*.5f,i*.58f-2.6f),new Vector3(.16f,height,.54f),i%2==0?"C27D48":"D99051");
            }
            for(int i=0;i<2;i++)
                Part(root,"Rail",new Vector3(8.35f*side,.38f+i*.88f,9),new Vector3(.18f,.15f,23.5f),Wood);
            Part(root,"Back Fence",new Vector3(6.6f*side,.85f,-2.74f),new Vector3(4.44f,1.83f,.22f),Wood);
            House(side*15,9,-side*24,side>0?"FFD78A":"F5A47D",side>0?1:2);
            House(side*25,11,0,side>0?"EB9372":"78C9D4",2);
            Tree(new Vector3(side*10,0,1),.83f);
            Tree(new Vector3(side*17,0,1.8f),.99f);
            Tree(new Vector3(side*10,0,15.4f),1.15f);
            Tree(new Vector3(side*14,0,19),1.31f);
            Tree(new Vector3(side*16,0,32),1.37f);
            Tree(new Vector3(side*21,0,29),.91f);
            for(int i=0;i<11;i++)
                Ball(root,new Vector3(side*(8+.16f*Mathf.Sin(i)),.35f,i*1.97f),new Vector3(.97f,1.05f,1.5f),i%2==0?"419448":"579D37");
            var gate=Group("Gate",new Vector3(side*7.9f,0,29.52f),root);
            Part(gate,"Pillar",Vector3.up*1.72f,new Vector3(1,3.45f,.97f),"594674");
            Part(gate,"Cap",Vector3.up*3.42f,new Vector3(1.26f,.37f,1.25f),"8D79A3");
            Ball(gate,Vector3.up*3.99f,I*.8f,"+D991FB");
            for(int i=0;i<22;i++)
                Part(gate,"Iron",new Vector3(side*(.7f+.46f*i),1,0),new Vector3(.086f,2.4f,.12f),Ink);
            Part(gate,"Rail",new Vector3(side*5.25f,1.65f,0),new Vector3(10,.14f,.15f),Ink);
            var lamp=Group("Lamp",new Vector3(side*9.6f,0,21.65f),root);
            Part(lamp,"Post",Vector3.up*2.32f,new Vector3(.17f,4.7f,.17f),Ink);
            Part(lamp,"Lamp",Vector3.up*4.86f,new Vector3(.48f,.65f,.48f),"+FFECA9");
            Part(lamp,"Cover",Vector3.up*5.22f,new Vector3(.69f,.18f,.69f),Ink);
        }
        for(int i=-6;i<=6;i++)
        {
            var grave=Group("Headstone",new Vector3(i*2.8f+1.4f,0,29.38f),root);
            grave.localRotation=Quaternion.Euler(0,0,8*Mathf.Sin(i*35));
            Part(grave,"Stone",Vector3.up*.63f,new Vector3(.84f,1.27f,.43f),"827393");
            Ball(grave,Vector3.up*1.23f,new Vector3(.84f,.82f,.42f),"827393");
            Part(grave,"Carving",new Vector3(0,.98f,-.23f),new Vector3(.09f,.67f,.06f),Ink);
            Part(grave,"Carving",new Vector3(0,1.07f,-.23f),new Vector3(.41f,.09f,.06f),Ink);
        }
        for(int i=0;i<3;i++)
        {
            var m=new Material(Shader.Find("Daybreak/Veil"));
            m.SetFloat("_Density",i==0?1f:i==1?.46f:.18f);
            AssetDatabase.CreateAsset(m,Folder+"Paint/Mist"+i+".mat");
            var fog=Part(root,"Lavender mist",new Vector3(0,3.9f,29.97f-i*.83f),new Vector3(44,8.6f,1),null,PrimitiveType.Quad);
            var renderer=fog.GetComponent<Renderer>();
            renderer.sharedMaterial=m;
            renderer.shadowCastingMode=ShadowCastingMode.Off;
        }
        for(int i=-3;i<=3;i++)
        {
            var cloud=Group("Cloud",new Vector3(16*i,11+Mathf.Sin(i*34)*3,42),root);
            for(int j=-1;j<=1;j++)
                Ball(cloud,new Vector3(j*2.8f,0,0),new Vector3(6,j==0?3.9f:2.5f,3),"+FCFEFF")
                    .GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;
        }
    }

    public static string Create()
    {
        if (SceneManager.GetActiveScene().isDirty || EditorApplication.isPlaying)
            throw new System.InvalidOperationException("Save active scene and stop play mode first.");
        if(AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath)!=null)
            throw new System.InvalidOperationException("Scene already exists.");
        foreach(string f in new[]{"Data","Paint","Prefabs"})
            if(!AssetDatabase.IsValidFolder(Folder+f)) AssetDatabase.CreateFolder("Assets/Daybreak",f);
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        root=Group("Neighborhood",O);
        Units();
        Street();
        foreach(Transform t in root) if(t.name=="House") SideWindows(t);
        RenderSettings.ambientMode=AmbientMode.Flat;
        RenderSettings.ambientLight=new Color(.79f,.84f,.92f);
        var sky=new Material(Shader.Find("Daybreak/Sky"));
        AssetDatabase.CreateAsset(sky,Folder+"Paint/Sky.mat");
        RenderSettings.skybox=sky;
        var sun=Group("Daylight",new Vector3(0,12,0)).gameObject.AddComponent<Light>();
        sun.type=LightType.Directional;
        sun.color=new Color(1,.946f,.81f);
        sun.intensity=1.35f;
        sun.shadows=LightShadows.Soft;
        sun.shadowStrength=.61f;
        sun.transform.eulerAngles=new Vector3(46,-32,0);
        RenderSettings.sun=sun;
        var camera=Group("Main Camera",new Vector3(7,6,-1)).gameObject.AddComponent<Camera>();
        camera.tag="MainCamera";
        camera.nearClipPlane=.04f;
        camera.farClipPlane=125;
        camera.fieldOfView=52;
        camera.transform.eulerAngles=new Vector3(16,-26,0);
        camera.gameObject.AddComponent<AudioListener>();
        var game=Group("Round",O).gameObject.AddComponent<YardGame>();
        game.level=level;
        game.eye=camera;
        Paint("+FF614B");
        foreach(var a in AssetDatabase.FindAssets("t:ScriptableObject",new[]{Folder+"Data"}))
            EditorUtility.SetDirty(AssetDatabase.LoadMainAssetAtPath(AssetDatabase.GUIDToAssetPath(a)));
        AssetDatabase.SaveAssets();
        if (!EditorSceneManager.SaveScene(scene,ScenePath)) throw new System.Exception("Failed saving scene");
        var others=EditorBuildSettings.scenes.Where(s=>s.path!=ScenePath).ToList();
        others.Insert(0,new EditorBuildSettingsScene(ScenePath,true));
        EditorBuildSettings.scenes=others.ToArray();
        return scene.path+" • "+root.childCount;
    }
}
