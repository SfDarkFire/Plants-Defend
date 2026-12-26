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

    static void Street()
    {
        Group("Back garden");
        Place("Meadow",0,-.013f,10,size:new Vector3(80,1,80));
        Place("Hearth",0,0,-5.28f);
        Place("Sunroof",0,0,-5.28f);
        Place("Parasol",-9.77f,0,6.65f,106);
        Place("Parasol",9.72f,0,14.95f,-83);
        foreach(int k in new[]{-1,1})
        {
            for(int j=0;j<11;j++) Place("Picket",k*11.18f,0,24.2f-j*2.8f,90*k, size:new Vector3(1,1.43f,1));
            for(int j=0;j<22;j++)
            {
                float z=1.03f+j*1.094f;
                if(Mathf.Abs(z-(k<0?6.65f:14.95f))>1.8f)
                    Place(new[]{"Daisies","Lavender","Marigolds","Hedge"}[(j+(k+1))%4],k*9.76f,0,z,j*26,1.27f);
            }
            for(int j=0;j<5;j++) Place(j%2==0?"Cypress":"Linden",k*(13.72f+j%2),0,6*j+1,19*j,1.18f);
            for(int j=0;j<3;j++) Place(j%2==0?"Villa":"Cottage",k*22,0,j*15,90*k);
            Place("Oak",k*9.04f,0,-2.14f,56*k,1.19f);
            Place("Linden",k*10,0,24.17f,49*k,1.24f);
            for(int j=0;j<4;j++) Place("Marigolds",k*(8.21f+.7f*j),0,24.94f,0,1.07f);
            for(int i=1;i<=3;i++)
                Place(i%2==0?"Hedge":"Daisies",k*i*2.8f,0,24.938f,14*k,1.11f);
        }
        Place("Lavender",0,0,24.96f,0,1.11f);
        Group("Beyond the fence");
        for(int i=-2;i<=2;i++)
        {
            Place(i%2==0?"Cottage":"Villa",i*13.4f,0,40.5f,180);
            Place("Linden",i*13.4f-5.22f,0,36.98f,15*i,1.33f);
            Place("Cypress",i*13.4f+5.61f,0,34,0,1.13f);
            Place("Grove",i*37,0,58,0,1.27f);
        }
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
        var sun=new GameObject("Summer").AddComponent<Light>();
        sun.type=LightType.Directional;
        sun.shadows=LightShadows.Soft;
        sun.shadowStrength=.79f;
        sun.shadowBias=.14f;
        sun.shadowNormalBias=.23f;
        sun.transform.eulerAngles=new Vector3(43,-36,0);
        RenderSettings.sun=sun;
        RenderSettings.skybox=Asset<Material>("DaySky.mat");
        if(!EditorSceneManager.SaveScene(scene,File)) throw new Exception("Could not save review");
        return scene.path;
    }
}
