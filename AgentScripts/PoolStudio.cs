using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using Daybreak;
using static Daybreak.PoolPairReview;
using Object=UnityEngine.Object;

// Run ImportPair.PoolCast first. Rebuild only replaces the saved standalone art review.
public static class PoolStudio
{
    const string File="Assets/Scenes/PoolPairReview.unity";
    static Transform group;
    static Material paint,turf;
    static T Asset<T>(string name) where T:Object
    {
        var a=AssetDatabase.LoadAssetAtPath<T>("Assets/Art/"+name);
        if(!a) throw new Exception(name);
        return a;
    }
    static void Group(string name) => group=new GameObject(name).transform;
    static GameObject Place(string name,float x,float y,float z,float yaw=0,float scale=1,Vector3? size=null)
    {
        var m=Asset<GameObject>("Neighborhood/"+name+".fbx").GetComponentInChildren<MeshFilter>().sharedMesh;
        var g=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));
        g.transform.SetParent(group,false);
        g.transform.SetPositionAndRotation(new Vector3(x,y,z),Quaternion.Euler(0,yaw,0));
        g.transform.localScale=size??Vector3.one*scale;
        g.GetComponent<MeshFilter>().sharedMesh=m;
        var renderer=g.GetComponent<MeshRenderer>();
        bool green=name is "Meadow" or "Stripe" or "Lawn" or "Hill";
        renderer.sharedMaterial=green?turf:paint;
        if(green || name is "Tufts" or "Grove") renderer.shadowCastingMode=ShadowCastingMode.Off;
        return g;
    }
    static ActorSkin Actor(string id) =>
        ((GameObject)PrefabUtility.InstantiatePrefab(Asset<GameObject>(id+"Actor.prefab"))).GetComponent<ActorSkin>();

    static Renderer Basin()
    {
        const string path="Assets/Art/PoolWater.mat";
        var shader=Shader.Find("Daybreak/PoolWater");
        if(!shader||ShaderUtil.ShaderHasError(shader)) throw new Exception("Check PoolWater");
        var water=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!water) AssetDatabase.CreateAsset(water=new Material(shader),path);
        var g=GameObject.CreatePrimitive(PrimitiveType.Plane);
        Object.DestroyImmediate(g.GetComponent<Collider>());
        g.name="Swimming pool";
        g.transform.SetParent(group,false);
        g.transform.position=new Vector3(0,Surface,11.175f);
        g.transform.localScale=new Vector3(.56f,1,1.96f);
        var surface=g.GetComponent<Renderer>();
        surface.sharedMaterial=water;
        surface.shadowCastingMode=ShadowCastingMode.Off;
        return surface;
    }

    static void Beds()
    {
        Group("Turf");
        for(int i=0;i<6;i++)
        for(int j=0;j<8;j++)
        {
            if(i==2 || i==3) continue;
            bool light=(i+j)%2==0;
            Place(light?"Stripe":"Lawn",Lane(i),0,Row(j));
            Place("Tufts",Lane(i),0,Row(j),light?0:180);
        }
        Group("Coping");
        foreach(int sign in new[]{-1,1})
        {
            for(int j=0;j<8;j++) Place("PoolCoping",sign*2.8f,0,Row(j));
            for(int i=-1;i<=1;i++) Place("PoolCoping",i*1.984f,0,11.175f+sign*9.976f,90,size:new Vector3(1,1,1.984f/2.45f));
        }

        Group("Closed fence");
        for(int i=-1;i<=6;i++)
            Place("PoolBoards",Lane(i),0,FenceZ);
        Group("Crossings");
        for(int i=0;i<6;i++)
        {
            Place("PoolLanding",Lane(i),0,FenceZ);
            Place("PoolLadder",Lane(i),0,FenceZ+3);
            Place("PoolLadder",Lane(i),0,FenceZ-3,180);
        }
    }

    static void Street(bool dressed=false)
    {
        Group("Back garden");
        Place("Meadow",0,-.013f,10,size:new Vector3(80,1,80));
        Place("Hearth",0,0,-5.28f);
        Place("Sunroof",0,0,-5.28f);
        if(!dressed)
        {
            Place("Parasol",-9.77f,0,6.65f,106);
            Place("Parasol",9.72f,0,14.95f,-83);
        }
        foreach(int k in new[]{-1,1})
        {
            for(int j=0;j<11;j++) Place("Picket",k*Side,0,24.2f-j*2.8f,90*k,size:new Vector3(1,FenceScale,1));
            for(int j=0;j<22;j++)
            {
                float z=1.03f+j*1.094f;
                if(dressed && (Mathf.Abs(z-(k<0?15:6.62f))<1.38f || z>22.83f)) continue;
                if(Mathf.Abs(z-(k<0?6.65f:14.95f))>1.8f)
                    Place(new[]{"Daisies","Lavender","Marigolds","Hedge"}[(j+(k+1))%4],k*9.76f,0,z,j*26,1.27f);
            }
            for(int j=0;j<5;j++) Place(j%2==0?"Cypress":"Linden",k*(13.72f+j%2),0,6*j+1,19*j,1.18f);
            for(int j=0;j<3;j++) Place(j%2==0?"Villa":"Cottage",k*22,0,j*15,90*k);
            if(!dressed)
            {
                Place("Oak",k*9.04f,0,-2.14f,56*k,1.19f);
                Place("Linden",k*10,0,24.17f,49*k,1.24f);
            }
            for(int j=0;j<4;j++) Place("Marigolds",k*(8.21f+.7f*j),0,24.94f,0,1.07f);
            for(int i=1;i<=3;i++)
                Place(i%2==0?"Hedge":"Daisies",k*i*2.8f,0,24.938f,14*k,1.11f);
        }
        Place("Lavender",0,0,24.96f,0,1.11f);
        Perimeter(group);
        Group("Beyond the fence");
        for(int i=-2;i<=2;i++)
        {
            Place(i%2==0?"Cottage":"Villa",i*13.4f,0,40.5f,180);
            Place("Linden",i*13.4f-5.22f,0,36.98f,15*i,1.33f);
            Place("Cypress",i*13.4f+5.61f,0,34,0,1.13f);
            Place("Grove",i*37,0,58,0,1.27f);
        }
    }

    const string PerimeterName="Garden perimeter";
    const float Side=11.18f, HouseFenceZ=-5.60f, FenceScale=1.43f;
    static void Perimeter(Transform back)
    {
        // Extend just the last panel to the side wall, clear of the corner trim.
        int ends=0;
        foreach(Transform t in back)
        {
            if(t.name!="Picket" || t.localPosition.z>-3) continue;
            const float joint=-2.4f;
            var p=t.localPosition;
            t.localPosition=new Vector3(p.x,0,(joint+HouseFenceZ)/2);
            t.localScale=new Vector3((joint-HouseFenceZ)/2.8f,FenceScale,1);
            ends++;
        }
        if(ends!=2) throw new Exception("Expected two side fence ends");
        Group(PerimeterName);
        if(back.parent) group.SetParent(back.parent,false);

        // A Picket has a single post at local +X. Run from the posted end
        // towards the panel that already supplies the other post.
        void Panels(float start,float finish,float z,int count,float height)
        {
            float step=(finish-start)/count;
            for(int j=0;j<count;j++)
                Place("Picket",start+(j+.5f)*step,0,z,step>0?180:0,
                    size:new Vector3(Mathf.Abs(step)/2.8f,height,1));
        }
        const float wall=6.78f;
        Panels(-Side,-wall,HouseFenceZ,2,FenceScale);
        Panels(wall,Side,HouseFenceZ,2,FenceScale);
        Place("EndPost",-wall,0,HouseFenceZ,size:new Vector3(1,FenceScale,1));
        foreach(int k in new[]{-1,1})
        {
            // The three partitions meet existing posts along the garden sides.
            foreach(float z in new[]{HouseFenceZ,8.8f,22.8f})
                Panels(26.78f*k,Side*k,z,6,1);
            Place("Hedge",7.7f*k,0,-4.73f,13*k,1.42f);
            Place("Hedge",9.03f*k,0,-4.68f,31*k,1.58f);
            Place("Hedge",10.29f*k,0,-4.76f,48*k,1.29f);
            Place(k<0?"Lavender":"Marigolds",8.44f*k,0,-3.94f,13*k,1.08f);
            Place("Daisies",9.96f*k,0,-3.91f,31*k,.93f);
            Place("Cypress",9.34f*k,0,-7.41f,17*k,1.17f);
            Place("Linden",12.57f*k,0,-10.65f,32*k,1.28f);
            Place("Grove",22.6f*k,0,-21.5f,15*k,size:new Vector3(.71f,.89f,1.06f));

            // Frame the views between houses with planted borders and staggered trees.
            foreach(float z in new[]{8.8f,22.8f})
            {
                float offset=z<15?1:-1;
                // Narrower crowns in the gap between the eaves. Leave room for the roots.
                Place("Linden",(21.84f+offset*k)*k,0,z<15?7.34f:21.65f,k<0?180:0,
                    size:new Vector3(.91f,1.02f,z<15?.83f:.64f));
                Place("Cypress",17.1f*k,0,z+1.22f,28*k,.88f+.1f*offset*k);
                Place("Cypress",25.57f*k,0,z-1.67f,57*k,1.22f);
                for(int i=0;i<5;i++)
                    Place("Hedge",(16.54f+1.22f*i)*k,0,z-.95f,21*i,1.28f+.14f*(i%2));
            }

            // Overlapping wooded banks behind the lots screen the horizontal
            // sightlines, including the diagonals along the full depth of the house.
            for(int j=0;j<4;j++)
                Place("Grove",k*(39.5f+2.6f*(j%2)),0,-36+27*j,90*k,
                    size:new Vector3(1.11f,1.01f+.12f*((j+k+1)%3),1.08f));
            Place("Grove",18*k,0,-54,180,1.25f);
        }
    }

    // Refresh the shared asset in isolation. Keep scene overrides, camera,
    // reviewed characters and the pool renderer's persistent reference intact.
    public static string RefreshPerimeter()
    {
        if(EditorApplication.isPlaying || EditorApplication.isCompiling ||
            PrefabStageUtility.GetCurrentPrefabStage()!=null ||
            SceneManager.sceneCount!=1 || SceneManager.GetActiveScene().isDirty)
            throw new Exception("Expected one clean scene in Edit Mode");
        paint=Asset<Material>("Garden.mat");
        turf=Asset<Material>("Turf.mat");
        var yard=PrefabUtility.LoadPrefabContents(YardFile);
        try
        {
            var old=yard.transform.Find(PerimeterName);
            if(old) Object.DestroyImmediate(old.gameObject);
            Perimeter(yard.transform.Find("Back garden"));
            int n=group.childCount;
            PrefabUtility.SaveAsPrefabAsset(yard,YardFile,out bool saved);
            if(!saved) throw new Exception(YardFile);
            return $"{n} perimeter objects in {YardFile}";
        }
        finally { PrefabUtility.UnloadPrefabContents(yard); }
    }

    public static string Create() => Build(false);
    public static string Rebuild() => Build(true);
    static string Build(bool replace)
    {
        if(EditorApplication.isPlaying || SceneManager.sceneCount!=1 || SceneManager.GetActiveScene().isDirty)
            throw new Exception("Require a single clean scene");
        if(AssetDatabase.LoadAssetAtPath<SceneAsset>(File) && (!replace ||
           SceneManager.GetActiveScene().path!=File || !Object.FindAnyObjectByType<PoolPairReview>()))
            throw new Exception("Existing review scene protected");
        paint=Asset<Material>("Garden.mat");
        turf=Asset<Material>("Turf.mat");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var review=new GameObject("Pool review").AddComponent<PoolPairReview>();
        Beds();
        Street();
        Group("Pool");
        review.water=Basin();
        review.archer=Actor("Arrowleaf");
        review.boat=Actor("Oarsman");
        review.archer.transform.position=new Vector3(Lane(3),Surface,Row(4));
        review.boat.transform.SetPositionAndRotation(new Vector3(Lane(3),-.685f,Row(6)),Quaternion.Euler(0,180,0));
        review.dart=Place("WaterDart",0,-3,0).transform;
        review.drops=new Transform[8];
        for(int i=0;i<review.drops.Length;i++)
        {
            var bead=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Object.DestroyImmediate(bead.GetComponent<Collider>());
            bead.transform.SetParent(group,false);
            bead.transform.position=Vector3.down*3;
            bead.GetComponent<Renderer>().sharedMaterial=Asset<Material>("MintTarget.mat");
            bead.name="Spray";
            review.drops[i]=bead.transform;
        }
        review.eye=new GameObject("Main Camera",typeof(AudioListener)).AddComponent<Camera>();
        review.eye.tag="MainCamera";
        review.eye.nearClipPlane=.055f;
        review.eye.farClipPlane=96;
        review.View(new Vector3(0,16.75f,-6.61f),new Vector3(0,0,10.82f),48);
        Sun();
        if(!EditorSceneManager.SaveScene(scene,File)) throw new Exception("Could not save review");
        return scene.path;
    }

    const string CastFile="Assets/Scenes/PoolCastReview.unity";
    const string YardFile="Assets/Art/PoolGarden.prefab";
    static void Dress()
    {
        Group("Pool furniture");
        // Mount along the side so the lowest tread clears the first planting socket.
        Place("SwimSteps",2.8f,0,1.76f,-90,size:new Vector3(1,1,.81f));
        for(int i=0;i<6;i++) Place("CedarDeck",Lane(i),0,-.224f);
        foreach(int k in new[]{-1,1})
        {
            float z=k<0?6.65f:14.95f;
            Place("CedarDeck",9.75f*k,0,z,90);
            Place("SunLounger",9.75f*k,.022f,z,-k*90);
            Place("HoseReel",9.893f*k,0,k<0?15.0f:6.62f,-k*90);
            Place("AppleTree",9.92f*k,0,23.93f,37*k);
            Place("AppleTree",9.35f*k,0,-1.92f,28*k,1.14f);
            Place("Hydrangea",7.91f*k,.023f,.38f,k*27);
            Place("Hydrangea",3.017f*k,.023f,-1.032f,k*79);
            foreach(float h in new[]{3.53f,10.72f,18.47f,22.26f})
                Place("RoseTrellis",10.685f*k,0,h,-k*90);
            foreach(float h in new[]{.383f,9.43f,20.36f})
                Place("PoolLamp",10.546f*k,0,h);
            Place("PoolLamp",8.43f*k,0,25.193f);
        }
    }

    static void Sun()
    {
        var sun=new GameObject("Summer").AddComponent<Light>();
        sun.type=LightType.Directional;
        sun.shadows=LightShadows.Soft;
        sun.shadowStrength=.79f;
        sun.shadowBias=.14f;
        sun.shadowNormalBias=.23f;
        sun.transform.eulerAngles=new Vector3(43,-36,0);
        RenderSettings.sun=sun;
        RenderSettings.skybox=Asset<Material>("DaySky.mat");
    }

    public static string Ensemble() => BuildCast(false);
    public static string RebuildEnsemble() => BuildCast(true);
    static string BuildCast(bool replace)
    {
        var current=SceneManager.GetActiveScene();
        if(EditorApplication.isPlaying || SceneManager.sceneCount!=1 || current.isDirty)
            throw new Exception("Require a single clean scene");
        if((AssetDatabase.LoadAssetAtPath<SceneAsset>(CastFile) || AssetDatabase.LoadAssetAtPath<GameObject>(YardFile)) &&
            (!replace || current.path!=CastFile || !Object.FindAnyObjectByType<PoolCastReview>()))
            throw new Exception("Existing cast scene or environment protected");
        paint=Asset<Material>("Garden.mat");
        turf=Asset<Material>("Turf.mat");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        Beds();
        Street(true);
        Dress();
        Group("Pool");
        Basin();
        var yard=new GameObject("PoolGarden");
        foreach(var part in scene.GetRootGameObjects())
            if(part!=yard) part.transform.SetParent(yard.transform,false);
        if(!PrefabUtility.SaveAsPrefabAssetAndConnect(yard,YardFile,InteractionMode.AutomatedAction))
            throw new Exception(YardFile);
        var r=new GameObject("Pool crew").AddComponent<PoolCastReview>();
        r.water=yard.transform.Find("Pool/Swimming pool").GetComponent<Renderer>();
        ActorSkin PlaceActor(string id,Vector3 position)
        {
            var a=Actor(id);
            a.transform.SetParent(r.transform,false);
            a.transform.SetPositionAndRotation(position,Quaternion.Euler(0,180,0));
            return a;
        }
        r.pad=PlaceActor("Floatbud",new Vector3(Lane(3),Surface,Row(2)));
        foreach(var m in r.pad.GetComponentsInChildren<SkinnedMeshRenderer>()) m.sharedMaterial=Asset<Material>("Orchard.mat");
        r.flowers=new ActorSkin[4];
        int i=0;
        foreach(var id in new[]{"Bladderwort","Pitcher","Thunderpear","Physalis"})
        {
            float h=i==0?Surface:i==1?Surface+.349f:0;
            r.flowers[i]=PlaceActor(id,new Vector3(Lane(i+2),h,Row(2)));
            i++;
        }
        r.diver=PlaceActor("Diver",new Vector3(-1.04f,.021f,-.313f));
        r.skimmer=PlaceActor("Skimmer",new Vector3(1.04f,.021f,-.313f));
        r.bubbles=new Transform[9];
        for(i=0;i<r.bubbles.Length;i++)
        {
            var bead=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Object.DestroyImmediate(bead.GetComponent<Collider>());
            bead.transform.SetParent(r.transform,false);
            bead.name="Rising air";
            bead.GetComponent<Renderer>().sharedMaterial=Asset<Material>("DewBubble.mat");
            bead.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;
            bead.SetActive(false);
            r.bubbles[i]=bead.transform;
        }
        r.eye=new GameObject("Main Camera",typeof(AudioListener)).AddComponent<Camera>();
        r.eye.tag="MainCamera";
        r.eye.nearClipPlane=.055f;
        r.eye.farClipPlane=96;
        r.View(new Vector3(0,16.75f,-6.61f),new Vector3(0,0,10.82f),48);
        Sun();
        if(!EditorSceneManager.SaveScene(scene,CastFile)) throw new Exception(CastFile);
        return scene.path;
    }
}
