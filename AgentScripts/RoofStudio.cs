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

    static void Dress(RoofPairReview view)
    {
        view.shade=AssetDatabase.LoadAssetAtPath<Material>(Art+"DewVapour.mat");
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

    public static string Create()
    {
        const string path="Assets/Scenes/RoofPairReview.unity";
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
        var view=new GameObject("Roof pair").AddComponent<RoofPairReview>();
        Dress(view);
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
        var eye=view.eye=new GameObject("Main Camera").AddComponent<Camera>();
        eye.tag="MainCamera";
        var from=new Vector3(0,1.31f,-1.62f);
        eye.transform.SetPositionAndRotation(from,Quaternion.LookRotation(new Vector3(0,1.025f,3.2f)-from));
        eye.fieldOfView=30;
        eye.farClipPlane=170;
        eye.nearClipPlane=.04f;
        eye.gameObject.AddComponent<AudioListener>();
        if(!EditorSceneManager.SaveScene(scene,path))throw new Exception(path);
        return scene.path+" "+roof.transform.position+" "+roof.sharedMesh.triangles.Length/3;
    }
}
