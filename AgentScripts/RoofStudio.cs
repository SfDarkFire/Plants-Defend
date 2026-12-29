using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using Daybreak;

// After ImportPair.RoofCast and DayContent.RowanShot, create a review outside the campaign.
public static class RoofStudio
{
    const string Art="Assets/Art/";
    static GameObject Place(string name,Vector3 position,float yaw)
    {
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Art+name+".prefab");
        if(!prefab)throw new Exception(name);
        var go=(GameObject)PrefabUtility.InstantiatePrefab(prefab);
        go.transform.SetPositionAndRotation(position,Quaternion.Euler(0,yaw,0));
        PrefabUtility.RecordPrefabInstancePropertyModifications(go.transform);
        return go;
    }
    static void Hide(GameObject go)
    {
        go.SetActive(false);
        PrefabUtility.RecordPrefabInstancePropertyModifications(go);
    }

    static void Dress()
    {
        var mesh=AssetDatabase.LoadAssetAtPath<GameObject>(Art+"Neighborhood/Grove.fbx")
            .GetComponentInChildren<MeshFilter>().sharedMesh;
        var paint=AssetDatabase.LoadAssetAtPath<Material>(Art+"Garden.mat");
        // Close distant gaps between the trees that were invisible from the yard.
        for(int i=-2;i<=2;i++)
        {
            var grove=new GameObject("Canopy",typeof(MeshFilter),typeof(MeshRenderer));
            grove.GetComponent<MeshFilter>().sharedMesh=mesh;
            grove.GetComponent<MeshRenderer>().sharedMaterial=paint;
            grove.transform.SetPositionAndRotation(new Vector3(28*i,-10.65f,57+6*(i%2)),
                Quaternion.Euler(0,180+7*i,0));
            grove.transform.localScale=Vector3.one*1.14f;
        }
    }

    public static string Create() => Build(false);
    public static string Ensemble() => Build(true);

    public static string MoonPair() => Build(false,true);
    public static string MoonCast() => Build(true,true);

    static string Build(bool ensemble,bool night=false)
    {
        string path=night && ensemble?"Assets/Scenes/MoonRoofCastReview.unity":
            night?"Assets/Scenes/MoonRoofPairReview.unity":ensemble?"Assets/Scenes/RoofCastReview.unity":"Assets/Scenes/RoofPairReview.unity";
        if(EditorApplication.isPlaying || SceneManager.sceneCount!=1 || SceneManager.GetActiveScene().isDirty ||
            AssetDatabase.LoadAssetAtPath<SceneAsset>(path))
            throw new Exception("Clean editor and a fresh path required");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var yard=Place("GardenBlock",new Vector3(0,-10.678f,-16.99f),180);
        var roof=yard.transform.Find("Neighborhood/Sunroof").GetComponent<MeshFilter>();
        RenderSettings.skybox=AssetDatabase.LoadAssetAtPath<Material>(Art+"DaySky.mat");
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight=new Color(.64f,.76f,.87f);
        var sun=new GameObject("Sun").AddComponent<Light>();
        sun.type=LightType.Directional;
        sun.shadows=LightShadows.Soft;
        sun.lightmapBakeType=LightmapBakeType.Realtime;
        sun.transform.eulerAngles=new Vector3(39,-38,0);
        sun.color=new Color(1,.944f,.86f);
        sun.intensity=1.19f;
        sun.shadowStrength=.82f;
        sun.shadowBias=.14f;
        sun.shadowNormalBias=.23f;
        RenderSettings.sun=sun;
        Dress();
        var shade=AssetDatabase.LoadAssetAtPath<Material>(Art+"DewVapour.mat");
        var eye=new GameObject("Main Camera").AddComponent<Camera>();
        if(night)
        {
            RenderSettings.skybox=AssetDatabase.LoadAssetAtPath<Material>(Art+"MoonSky.mat");
            RenderSettings.ambientLight=new Color(.27f,.36f,.56f);
            sun.name="Moon";
            sun.transform.eulerAngles=new Vector3(44,-57,0);
            sun.color=new Color(.74f,.85f,1);
            sun.intensity=1.38f;
            var town=AssetDatabase.LoadAssetAtPath<Material>(Art+"MoonTown.mat");
            var windows=AssetDatabase.LoadAssetAtPath<Material>(Art+"LitWindows.mat");
            var paint=AssetDatabase.LoadAssetAtPath<Material>(Art+"MoonGarden.mat");
            foreach(var r in UnityEngine.Object.FindObjectsByType<MeshRenderer>())
            {
                if(ensemble && r.name=="Violet haze")continue;
                r.sharedMaterial=r.name is "Cottage" or "Villa" or "Hearth"?windows:town;
                PrefabUtility.RecordPrefabInstancePropertyModifications(r);
            }
            if(ensemble)
            {
                RenderSettings.skybox=AssetDatabase.LoadAssetAtPath<Material>(Art+"FlywheelSky.mat");
                var cast=new GameObject("Moon roof cast").AddComponent<MoonRoofCastReview>();
                cast.eye=eye;
                cast.shade=shade;
                cast.glow=AssetDatabase.LoadAssetAtPath<Material>(Art+"ForgeLight.mat");
                ActorSkin Actor(string id,int slot)=>Place(id+"Actor",new Vector3(1.89f*slot,0,3.8f),
                                                          180+10.77f*slot).GetComponent<ActorSkin>();
                cast.cone=Actor("Sparkcone",-2);
                cast.star=Actor("Starleaf",-1);
                cast.guard=Actor("Parasol",0);
                cast.honey=Actor("Lungwort",1);
                cast.conductor=Actor("Signalman",2);
                cast.pot=Actor("Rootpot",0);
                cast.seed=Place("StarleafShot",Vector3.zero,0).transform;
                cast.drop=Place("LungwortDrop",Vector3.zero,0).transform;
                Hide(cast.seed.gameObject);
                Hide(cast.drop.gameObject);
                Hide(cast.pot.gameObject);
            }
            else MoonPairActors(eye,shade,paint);
        }

        else if(ensemble)
        {
            var group=new GameObject("Roof ensemble").AddComponent<RoofCastReview>();
            group.eye=eye;
            group.shade=shade;
            group.pots=new ActorSkin[3];
            group.launchers=new ActorSkin[3];
            group.shots=new Transform[3];
            var names=new[]{"ResinPine","Thistle","Firepoppy"};
            for(int i=0;i<3;i++)
            {
                group.launchers[i]=Place(names[i]+"Actor",new Vector3((i-1.5f)*1.94f,0,3.2f),
                    180+(i-1.5f)*18).GetComponent<ActorSkin>();
                group.shots[i]=Place(names[i]+"Shot",Vector3.zero,0).transform;
                group.pots[i]=Place("RootpotActor",Vector3.zero,0).GetComponent<ActorSkin>();
                Hide(group.shots[i].gameObject);
                Hide(group.pots[i].gameObject);
            }
            group.guard=Place("HouseleekActor",new Vector3(2.91f,0,3.2f),207).GetComponent<ActorSkin>();
            group.sweep=Place("SweepActor",new Vector3(-1.69f,0,3.2f),166).GetComponent<ActorSkin>();
            group.boss=Place("StovemakerActor",new Vector3(1.03f,0,3.2f),191).GetComponent<ActorSkin>();
            Hide(group.sweep.gameObject);
            Hide(group.boss.gameObject);
        }
        else
        {
            var view=new GameObject("Roof pair").AddComponent<RoofPairReview>();
            view.eye=eye;
            view.shade=shade;
            view.rowan=Place("RowanActor",new Vector3(-1.04f,0,3.2f),171).GetComponent<ActorSkin>();
            view.roofer=Place("RooferActor",new Vector3(1.02f,0,3.2f),189).GetComponent<ActorSkin>();
            view.pot=Place("RootpotActor",Vector3.zero,0).GetComponent<ActorSkin>();
            Hide(view.pot.gameObject);
            view.fruit=new Transform[3];
            for(int i=0;i<3;i++)
            {
                view.fruit[i]=Place("RowanShot",Vector3.zero,0).transform;
                Hide(view.fruit[i].gameObject);
            }
        }
        eye.tag="MainCamera";
        var from=ensemble?new Vector3(0,1.45f,-3.47f):new Vector3(0,1.31f,-1.62f);
        eye.transform.SetPositionAndRotation(from,Quaternion.LookRotation(new Vector3(0,1.025f,3.2f)-from));
        eye.fieldOfView=ensemble?38:30;
        eye.farClipPlane=170;
        eye.nearClipPlane=.04f;
        eye.gameObject.AddComponent<AudioListener>();
        if(!EditorSceneManager.SaveScene(scene,path))throw new Exception(path);
        return scene.path+" "+roof.transform.position+" "+roof.sharedMesh.triangles.Length/3;
    }

    static void MoonPairActors(Camera eye,Material shade,Material paint)
    {
        var view=new GameObject("Moon roof pair").AddComponent<MoonRoofPairReview>();
        view.eye=eye;
        view.shade=shade;
        view.plant=Place("PomegranateActor",new Vector3(-1.04f,0,3.2f),169).GetComponent<ActorSkin>();
        view.worker=Place("RiveterActor",new Vector3(1.02f,0,3.2f),191).GetComponent<ActorSkin>();
        view.pot=Place("RootpotActor",Vector3.zero,0).GetComponent<ActorSkin>();
        view.recipient=Place("GardenerActor",Vector3.zero,180).GetComponent<ActorSkin>();
        foreach(var r in view.recipient.GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            r.sharedMaterial=paint;
            PrefabUtility.RecordPrefabInstancePropertyModifications(r);
        }
        view.fruit=Place("PomegranateShot",Vector3.zero,0).transform;
        view.plate=Place("RiveterPlate",Vector3.zero,0).transform;
        foreach(var prop in new Component[]{view.pot,view.recipient,view.fruit,view.plate})Hide(prop.gameObject);
    }
}
