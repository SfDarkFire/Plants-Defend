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
        if(green||name is "Tufts" or "Road" or "Walk" or "Bend" or "Grove")
            rend.shadowCastingMode=ShadowCastingMode.Off;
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
        Street();
    }

    const float StreetZ=25.674f, Sidewalk=4.328f, HouseZ=-5.28f;
    const float NearDoor=17.84f, OuterDoor=34.36f, FarDoor=30.4f, GardenEdge=9.24f;
    static float FenceZ(int facing) => StreetZ-facing*(Sidewalk+1.592f);
    static void Street()
    {
        // Unbroken ground beyond the camera range, including the back of the house.
        Place("Meadow",0,-.026f,9,size:new Vector3(120,1,132));
        Place("Hearth",0,0,HouseZ);
        Place("Sunroof",0,0,HouseZ);
        for(int j=-10;j<=10;j++) Place("Road",4*j,0,StreetZ,180);
        for(int k=-1;k<=1;k+=2)
        {
            Verge(k);
            Lot(k>0?"Villa":"Cottage",k*NearDoor,k>0?8.23f:9.75f,1);
            Lot(k>0?"Cottage":"Villa",k*OuterDoor,k>0?10.19f:7.18f,1);
            Lot(k>0?"Porch":"Villa",k*FarDoor,StreetZ+15.3f,-1);
            Place("StreetLamp",k*25.63f,0,20.39f,0,1.063f);
            Place("StreetLamp",k*21.35f,0,30.77f);
            Place("Linden",k*25.87f,0,15.47f,k*27,1.06f);
            Place("Oak",k*26,0,1.52f,k*11,1.14f);
            Place("Oak",k*11.05f,0,2.58f,k*16,.79f);
            Place("Linden",k*12.98f,0,-2.62f,k*25,1.106f);
            Place("Oak",k*38.69f,0,17.1f,k*18,.88f);
            Place("Linden",k*39.12f,0,36.98f,k*53,1.036f);
            Place("Cypress",k*22.87f,0,34.4f,k*45,1.22f);
            for(int j=0;j<3;j++)
            {
                Place("Hedge",k*(10.42f+.999f*j),0,17.85f,18*j,1.073f);
                Place("Hedge",k*(21.36f+.976f*j),0,16.91f,13*j,1.18f);
                Place("Hedge",k*(25.25f+.94f*j),0,11.44f,33*j,1.09f);
            }
            // Opposing quarter turns, followed by a straight behind the inner bank.
            Place("Bend",k*42,0,StreetZ,k==1?0:180);
            for(int i=0;i<7;i++)
                Place("Road",k*56,0,StreetZ+k*(16+4*i),90);
            Place("Hill",k*45.4f,0,StreetZ+k*13.4f,0,size:new Vector3(.94f,2.69f,1.041f));
            Place("Oak",k*45.1f,2.37f,StreetZ+k*13.66f,k*18,1.284f);
            Place("Cypress",k*47.2f,1.57f,StreetZ+k*10.498f,k*88,1.325f);
            Place("Linden",k*48.82f,0,StreetZ-k*8.15f,14,1.357f);
            Place("StreetLamp",k*42.51f,0,StreetZ-k*5.09f);
            Place("Chevron",k*53.93f,0,StreetZ-k*1.551f,-90*k);
            Place("Chevron",k*58.63f,0,StreetZ+k*3.47f,-90*k);
            // Three depths of vegetation hide the land edge when looking along the road.
            Place("Grove",k*47.75f,0,StreetZ+k*32,90*k,size:new Vector3(.932f,.656f,.578f));
            Place("Grove",k*52,0,StreetZ+k*49.7f,0,1.17f);
            Place("Grove",k*29,0,-13,0,.89f);
            Place("Grove",k*34,0,-40,0,1.159f);
            Place("Grove",k*29,0,58,180,.85f);
            for(int j=-2;j<=2;j++)
                Place("Grove",k*(70+2*(j%2)),0,17+33*j,90*k,1.114f+.084f*j);
        }
        Place("Grove",0,0,-61,0,1.38f);
        Place("Grove",0,0,87,180,1.28f);
        Fences();
    }

    static void Fences()
    {
        const float span=2.8f, halfGate=1.12f, divider=24.36f;
        const float farEdge=23.91f, farOuter=37.42f, farBack=50.55f;
        float front=FenceZ(1), back=front-9*span, far=FenceZ(-1);
        for(int k=-1;k<=1;k+=2)
        {
            // The western corner follows the hill. Leave room for the eastern oak.
            float outer=k<0?39.87f:40.32f;
            // Picket has a post at local +X only. Point that end at the start
            // of each run, so a corner or T junction needs exactly one post.
            void Run(float x,float z,float endX,float endZ,bool cap=false)
            {
                var start=new Vector3(k*x,0,z);
                var end=new Vector3(k*endX,0,endZ);
                var delta=end-start;
                int count=Mathf.Max(1,Mathf.RoundToInt(delta.magnitude/span));
                // Mirror only the depth when traversing the frontage in reverse.
                // The rails stay inside both gardens without moving a shared post.
                float depth=z==endZ ? Mathf.Sign(delta.x)*(z==front||z==farBack?-1:1)
                    : x==outer ? -k : k;
                var scale=new Vector3(delta.magnitude/(span*count),1,depth);
                float yaw=Mathf.Atan2(delta.z,-delta.x)*Mathf.Rad2Deg;
                for(int i=0;i<count;i++)
                {
                    var p=start+delta*((i+.5f)/count);
                    Place("Picket",p.x,0,p.z,yaw,size:scale);
                }
                if(cap) Place("EndPost",end.x,0,end.z);
            }

            Run(GardenEdge,front,GardenEdge,front-22*span,true);
            Run(NearDoor-halfGate,front,GardenEdge,front);
            Run(NearDoor+halfGate,front,divider,front);
            Run(OuterDoor-halfGate,front,divider,front);
            Run(OuterDoor+halfGate,front,outer,front);
            Run(outer,front,outer,back);
            Run(outer,back,divider,back);
            Run(divider,back,GardenEdge,back);
            Run(divider,front,divider,back);

            Run(FarDoor+halfGate,far,farOuter,far);
            Run(farOuter,far,farOuter,farBack);
            Run(farOuter,farBack,farEdge,farBack);
            Run(farEdge,farBack,farEdge,far);
            Run(farEdge,far,FarDoor-halfGate,far,true);
        }
    }

    static void Verge(int k)
    {
        Place("Mailbox",8.465f*k,0,19.188f,12*k);
        // Keep the entire walkway beside the beds clear, including the two rear corners.
        for(int j=0;j<9;j++)
        {
            float z=19.15f-j*2.8f;
            Place("Hedge",k*8.435f,0,z+(j==0?1.008f:.525f),0,.949f+.045f*(j%2));
            Place(new[]{"Marigolds","Lavender","Daisies"}[(j+k+3)%3],k*8.411f,0,z-.74f,
                4*k*(j%2),.737f+.035f*(j%3));
        }
        for(int i=0;i<5;i++)
        {
            Place("Hedge",k*(3.278f+i*.921f),0,-3.124f,15*i,1.054f);
            Place(i%2==0?"Lavender":"Marigolds",k*(3.25f+i*.97f),0,-2.116f,7*i,.795f);
        }
    }

    static void Lot(string model,float x,float z,int facing)
    {
        // Cottage, Porch and Villa share a footprint. Their bottom tread ends 6.155 m
        // from the pivot. Reserve a straight, open walk from there to the pavement.
        Place(model,x,0,z,facing==1?0:180);
        float start=z+facing*6.155f;
        float curb=StreetZ-facing*Sidewalk;
        float gate=FenceZ(facing);
        Place("Walk",x,0,start,facing==1?0:180,size:new Vector3(1,1,Mathf.Abs(curb-start)));
        Place("Mailbox",x+facing*1.369f,0,gate+facing*.867f,facing==1?0:180,.836f);
        for(int k=-1;k<=1;k+=2)
        {
            Place("Hedge",x+k*2.481f,0,start-.48f*facing,0,1.24f);
            Place(k<0?"Daisies":"Marigolds",x+k*3.661f,0,start-.34f*facing,12*k,.823f);
            Place("Lavender",x+k*1.47f,0,gate-1.026f*facing,0,.798f);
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
    public static string Landscape() => RefreshStreet(false);
    public static string Refence() => RefreshStreet(true);
    static string RefreshStreet(bool fencesOnly)
    {
        if(EditorApplication.isPlaying || EditorApplication.isCompiling ||
            Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))
            throw new Exception("Stop Play Mode and save pending scenes first");
        const string path=Art+"GardenBlock.prefab";
        paint=Asset<Material>(Art+"Garden.mat");
        turf=Asset<Material>(Art+"Turf.mat");
        var garden=PrefabUtility.LoadPrefabContents(path);
        try
        {
            // Preserve all existing references, beds, graves and mist banks.
            section=garden.transform.Find("Neighborhood");
            for(int i=section.childCount-1;i>=0;i--)
            {
                var child=section.GetChild(i);
                if(!fencesOnly || child.name is "Picket" or "EndPost") Object.DestroyImmediate(child.gameObject);
            }
            if(fencesOnly) Fences();
            else Street();
            PrefabUtility.SaveAsPrefabAsset(garden,path,out bool saved);
            if(!saved) throw new Exception(path);
            return $"Updated {section.childCount} street objects";
        }
        finally { PrefabUtility.UnloadPrefabContents(garden); }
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
