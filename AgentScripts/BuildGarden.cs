using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using Daybreak;
using Object=UnityEngine.Object;

// Build the reusable street prefab and commission the daytime scene from a clean prototype.
public static class BuildGarden
{
    const string Art="Assets/Art/", Props=Art+"Neighborhood/", Data="Assets/Daybreak/Data/Day/";
    const string Yard="Assets/Scenes/FrontYardDay.unity", Template="Assets/Scenes/Daybreak.unity";
    static readonly System.Random random=new System.Random(3134);
    static float R(float a,float b) => a+(b-a)*(float)random.NextDouble();
    static readonly Dictionary<string,Mesh> meshes=new();
    static Material paint,turf,sun;
    static Transform root,section;
    static T Asset<T>(string path) where T:Object
    {
        T asset=AssetDatabase.LoadAssetAtPath<T>(path);
        if (!asset) throw new Exception(path);
        return asset;
    }
    static Material Mat(string id,string shader)
    {
        string path=Art+id+".mat";
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!m)
        {
            var sh=Shader.Find("Daybreak/"+shader);
            if (!sh || ShaderUtil.ShaderHasError(sh)) throw new Exception("Check shader "+shader);
            m=new Material(sh);
            AssetDatabase.CreateAsset(m,path);
        }
        EditorUtility.SetDirty(m);
        return m;
    }
    static void Group(string name)
    {
        section=new GameObject(name).transform;
        section.SetParent(root,false);
    }
    static GameObject Place(string name,float x,float y,float z,float angle=0,float scale=1,Vector3? size=null)
    {
        var g=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));
        if(!meshes.TryGetValue(name,out var mesh))
        {
            mesh=Asset<GameObject>(Props+name+".fbx").GetComponentInChildren<MeshFilter>().sharedMesh;
            meshes.Add(name,mesh);
        }
        g.transform.SetParent(section,false);
        g.transform.SetPositionAndRotation(new Vector3(x,y,z),Quaternion.Euler(0,angle,0));
        g.transform.localScale=size??Vector3.one*scale;
        g.GetComponent<MeshFilter>().sharedMesh=mesh;
        var rend=g.GetComponent<MeshRenderer>();
        bool green=name=="Lawn"||name=="Stripe"||name=="Meadow"||name=="Hill";
        rend.sharedMaterial=green?turf:name=="Sun"||name=="Seed"?sun:paint;
        if(green||name=="Tufts"||name=="Road")rend.shadowCastingMode=ShadowCastingMode.Off;
        return g;
    }
    static void Lawn(YardLevel level)
    {
        Group("Forty beds");
        for (int l=0;l<level.lanes;l++)
        for (int r=0;r<level.cells;r++)
        {
            float x=level.X(l),z=level.Z(r);
            Place((l+r)%2==0?"Stripe":"Lawn",x,0,z);
            Place("Tufts",x,0,z,(l+r)%2==0?0:180);
        }
        Group("Neighborhood");
        Place("Meadow",0,-.026f,9,size:new Vector3(39,1,39));
        Place("Porch",0,0,-7.42f,0,1.012f);
        for(int j=-10;j<=10;j++) Place("Road",4*j,0,25.674f,180,size:new Vector3(1.001f,1,1));
        for(int side=-1;side<=1;side+=2)
        {
            int k=side;
            Place("Mailbox",7.58f*k,0,20.78f,15*k);
            for(int j=-2;j<8;j++)
            {
                float z=1.5f+j*2.8f;
                Place("Picket",k*8.784f,0,z,-90*k);
                Place("Hedge",k*8.255f,0,z+.62f,13*j,R(.91f,1.2f));
                Place(new[]{"Marigolds","Lavender","Daisies"}[(j+3)%3],k*8.113f,0,z-.53f,R(-43,43),R(.82f,1.15f));
            }
            Place("Oak",k*9.932f,0,-.8f,k*38,1.42f);
            Place("Linden",k*10.36f,0,12.74f,k*15,1.273f);
            Place("Oak",k*10.5f,0,19.65f,k*47,1.22f);
            for(int j=0;j<4;j++)
            {
                Place((j%2==0)==(k>0)?"Villa":"Cottage",k*16.36f,0,14.4f-j*10.89f,-k*90);
                Place(j%2!=0?"Villa":k<0?"Cottage":"Porch",k*(21.1f+j*10.62f),0,37.31f,180);
                Place("Linden",k*(16.1f+j*10.86f),0,32.84f,R(0,360),R(.98f,1.36f));
                Place("Oak",k*21.18f,0,18.05f-j*11.41f,R(0,360),R(1.11f,1.76f));
                Place("Picket",k*(5.6f+2.8f*j),0,-5);
                Place("Lavender",k*R(4.98f,7.77f),0,-3+j*.656f,0,R(.92f,1.396f));
            }
            for(int j=0;j<8;j++)
            {
                Place("Hedge",k*(9.48f+j*1.464f),0,20.32f,23*j,R(1,1.44f));
                Place("Hedge",k*10,0,j*2.7f,R(0,180),1.588f);
                Place("Oak",k*(6+j*5.5f),0,-16,R(0,360),1.589f);
            }
        }
    }
    static void Cemetery()
    {
        Group("Gates");
        for(int k=-1;k<=1;k+=2)
        {
            Place("Gatepost",k*7.61f,0,30.77f,180,1.1f);
            for(int j=0;j<3;j++)
            {
                Place("Ironwork",k*(9.462f+2.642f*j),0,30.77f,180);
                Place(j==1?"Lavender":"Hedge",k*(9.32f+2.6f*j),0,30.562f,180,1.146f);
            }
            Place("Column",k*16.528f,0,30.77f,180);
            Place("Cypress",k*14.64f,0,33.135f,R(0,330),1.469f);
            Place("Oak",k*12.517f,0,37.332f,R(0,330),1.419f);
            Place("Granite",k*7.055f,0,32.852f,184,1.11f);
        }
        Group("Terraces");
        for(int i=0;i<4;i++)
        {
            float z=38.63f+i*6.66f,h=.92f*i;
            for(int k=-1;k<=1;k+=2)
            {
                for(int j=0;j<5;j++) Place("Wall",k*(2.567f+j*2.52f),h-.136f,z,180);
                Place("Hill",k*15.3f,h-.203f,z+1.5f,0,1.374f);
                Place("Cypress",k*R(8.9f,12.64f),h,z-1.42f,R(0,360),R(.926f,1.366f));
                Place("Cypress",k*R(12.81f,14.58f),h,z-2.807f,R(0,360),R(1.443f,1.789f));
                Place("Oak",k*R(16.815f,20.714f),h,z+1.989f,R(0,360),R(1.239f,1.883f));
                for(int j=0;j<3;j++)
                {
                    float x=k*(3.348f+2.111f*j+R(-.421f,.421f)), at=z-R(1.535f,4.52f);
                    Place(new[]{"Memorial","Cross","OldStone"}[(j+i+(k>0?1:0))%3],x,h,at,180+R(-22,22),R(.857f,1.237f));
                    Place("Daisies",x+k*.51f,h,at-.33f,180,.541f);
                }
            }
            Place("Steps",0,h,z-1.768f,180,size:new Vector3(1.08f,1.277f,1.073f));
            Place("Meadow",0,h+.92f,z+3.548f,0,size:new Vector3(10,9,2.724f));
            for(int j=0;j<7;j++)
            {
                float phase=j/6f;
                Place("Pavers",Mathf.Sin(Mathf.PI*phase)*.631f*(i%2==0?-1:1),h,z-6.121f+.676f*j,180,1.162f);
            }
        }
        for(int j=0;j<4;j++) Place("Pavers",0,-.01f,30.002f+.669f*j,180,1.148f);
        Place("Chapel",0,3.664f,64.329f,180,1.23f);
        for(int i=-8;i<=8;i++) Place(i%3==0?"Cypress":"Oak",i*4.344f,0,72+R(-5,5),R(0,360),R(1.283f,2.412f));
        Group("Hollows");
        for(int j=0;j<9;j++)
        {
            var g=GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.DestroyImmediate(g.GetComponent<Collider>());
            g.name="Violet haze";
            g.transform.SetParent(section,false);
            float h=j==0?1.27f:j==1?2.32f:j==2?3.11f:j==3?1.82f:3.333f;
            float z=j==0?29.67f:j==1?30.803f:j==2?31.449f:34.674f+(j-3)*5.568f;
            g.transform.position=new Vector3(0,h*.5f-.25f+Mathf.Max(0,z-36)*.142f,z);
            g.transform.localScale=new Vector3(j<=2?26:44,h,1);
            var rend=g.GetComponent<Renderer>();
            rend.shadowCastingMode=ShadowCastingMode.Off;
            int layer=Mathf.Min(j,3);
            var m=Mat("MistBank"+layer,"GardenMist");
            m.SetFloat("_Density",new[]{.198f,.378f,.508f,.453f}[layer]);
            rend.sharedMaterial=m;
        }
    }

    static GameObject Mobile(string name)
    {
        var g=Place(name,0,0,0);
        var p=PrefabUtility.SaveAsPrefabAsset(g,Art+name+".prefab");
        Object.DestroyImmediate(g);
        return p;
    }
    static T Copy<T>(T original,string id) where T:ScriptableObject
    {
        var copy=Object.Instantiate(original);
        AssetDatabase.CreateAsset(copy,Data+id+".asset");
        EditorUtility.SetDirty(copy);
        return copy;
    }
    static YardLevel Setup(YardLevel template)
    {
        if (!AssetDatabase.IsValidFolder("Assets/Daybreak/Data/Day"))
            AssetDatabase.CreateFolder("Assets/Daybreak/Data","Day");
        var level=Copy(template,"FrontYardDay");
        var halo=Copy(template.plants[0],"Halo");
        halo.prefab=Asset<GameObject>(Art+"HaloActor.prefab");
        level.plants[0]=halo;
        var rivets=Copy(template.waves[1].arrivals[2].type,"Rivets");
        rivets.prefab=Asset<GameObject>(Art+"RivetsActor.prefab");
        rivets.reach=1.62f;
        for(int i=0;i<template.waves.Length;i++)
        {
            var wave=Copy(template.waves[i],"Encounter"+(i+1));
            for(int j=0;j<wave.arrivals.Length;j++)
                if(wave.arrivals[j].type.armor>0) wave.arrivals[j].type=rivets;
            level.waves[i]=wave;
        }
        level.mower=Mobile("Mower");
        level.sun=Mobile("Sun");
        level.shot=Mobile("Seed");
        return level;
    }
    static void Check()
    {
        if(EditorApplication.isPlaying || EditorApplication.isCompiling ||
            Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))
            throw new Exception("Stop Play Mode and save pending scenes first");
        AssetDatabase.Refresh();
        paint=Mat("Garden","Orchard");
        paint.SetFloat("_Landscape",1);
        turf=Mat("Turf","Orchard");
        turf.SetFloat("_Landscape",1);
        turf.SetFloat("_Grass",1);
        sun=Mat("Sunlight","Orchard");
        sun.SetFloat("_Harvest",1);
    }
    static GameObject Assemble(YardLevel level)
    {
        root=new GameObject("GardenBlock").transform;
        Lawn(level);
        Cemetery();
        var prefab=PrefabUtility.SaveAsPrefabAsset(root.gameObject,Art+"GardenBlock.prefab");
        Object.DestroyImmediate(root.gameObject);
        return prefab;
    }
    public static string Landscape()
    {
        Check();
        var sandbox=EditorSceneManager.NewPreviewScene();
        try
        {
            root=new GameObject("GardenBlock").transform;
            SceneManager.MoveGameObjectToScene(root.gameObject,sandbox);
            Lawn(Asset<YardLevel>(Data+"FrontYardDay.asset"));
            Cemetery();
            PrefabUtility.SaveAsPrefabAsset(root.gameObject,Art+"GardenBlock.prefab");
            AssetDatabase.SaveAssets();
        }
        finally { EditorSceneManager.ClosePreviewScene(sandbox); }
        return "Updated outdoor kit";
    }
    public static string Create()
    {
        Check();
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(Yard) || AssetDatabase.LoadAssetAtPath<YardLevel>(Data+"FrontYardDay.asset"))
            throw new Exception("The daytime garden was already commissioned");
        if(!AssetDatabase.CopyAsset(Template,Yard)) throw new Exception(Yard);
        var scene=EditorSceneManager.OpenScene(Yard);
        var game=Object.FindAnyObjectByType<YardGame>();
        Object.DestroyImmediate(gameObjectIn(scene,"Neighborhood"));
        var level=Setup(game.level);
        game.level=level;
        PrefabUtility.InstantiatePrefab(Assemble(level),scene);
        RenderSettings.skybox=Mat("DaySky","GardenSky");
        RenderSettings.sun.transform.eulerAngles=new Vector3(39,-44,0);
        RenderSettings.sun.shadowStrength=.81f;
        RenderSettings.sun.shadowBias=.14f;
        RenderSettings.sun.shadowNormalBias=.23f;
        game.eye.transform.SetPositionAndRotation(new Vector3(5,4.35f,-.5f),Quaternion.Euler(12,-18,0));
        EditorUtility.SetDirty(game);
        EditorSceneManager.MarkSceneDirty(scene);
        AssetDatabase.SaveAssets();
        if(!EditorSceneManager.SaveScene(scene)) throw new Exception(Yard);
        var scenes=EditorBuildSettings.scenes.ToList();
        if(!scenes.Any(s=>s.path==Yard)) scenes.Add(new EditorBuildSettingsScene(Yard,true));
        EditorBuildSettings.scenes=scenes.ToArray();
        return scene.path+" "+meshes.Count+" meshes";
    }
    static GameObject gameObjectIn(Scene scene,string name) => scene.GetRootGameObjects().Single(g=>g.name==name);
}
