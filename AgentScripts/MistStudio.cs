using System;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using Daybreak;
using Object=UnityEngine.Object;

// Run ImportPair.MistCast first. No campaign or build-list references are changed.
public static class MistStudio
{
    const string Art="Assets/Art/";
    const string Path="Assets/Scenes/MistPairReview.unity";
    static T Asset<T>(string path) where T:Object
    {
        var a=AssetDatabase.LoadAssetAtPath<T>(path);
        if(!a)throw new Exception("Missing "+path);
        return a;
    }
    static Material Paint(string id, string shader="MoonGarden")
    {
        var path=Art+id+".mat";
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(m)return m;
        var source=Asset<Shader>(Art+shader+".shader");
        if(ShaderUtil.ShaderHasError(source))throw new Exception("Check "+shader);
        m=new Material(source);
        AssetDatabase.CreateAsset(m,path);
        return m;
    }
    static GameObject Place(string name, Vector3 position, float angle=0)
    {
        var go=(GameObject)PrefabUtility.InstantiatePrefab(Asset<GameObject>(Art+name+".prefab"));
        go.transform.SetPositionAndRotation(position,Quaternion.Euler(0,angle,0));
        PrefabUtility.RecordPrefabInstancePropertyModifications(go.transform);
        return go;
    }
    public static string Create()
    {
        if(EditorApplication.isPlaying || SceneManager.sceneCount!=1 || SceneManager.GetActiveScene().isDirty ||
           AssetDatabase.LoadAssetAtPath<SceneAsset>(Path))
            throw new Exception("Clean editor and a new scene path required");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        RenderSettings.skybox=Paint("MoonSky","BlueHour");
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight=new Color(.27f,.36f,.56f);
        RenderSettings.ambientIntensity=1;
        var director=new GameObject("Mist pair").AddComponent<MistPairReview>();
        director.vapour=Paint("DewVapour","DewVapour");
        var yard=Place("PoolGarden",Vector3.zero);
        var grass=Paint("MoonTurf");
        var town=Paint("MoonTown");
        var windows=Paint("LitWindows");
        foreach(var r in yard.GetComponentsInChildren<MeshRenderer>())
        {
            if(r.sharedMaterial.name=="PoolWater") { director.water=r; continue; }
            bool lit=r.name is "PoolLamp" or "Cottage" or "Villa" or "Hearth";
            bool turf=r.sharedMaterial.name=="Turf" || r.name is "Lawn" or "Meadow" or "Stripe";
            r.sharedMaterial=lit?windows:turf?grass:town;
            PrefabUtility.RecordPrefabInstancePropertyModifications(r);
        }
        if(!director.water)throw new Exception("Missing pool");
        director.flower=Place("SundewActor",new Vector3(-4.2f,0,7.46f),80).GetComponent<ActorSkin>();
        director.brewer=Place("MistBrewerActor",new Vector3(-4.2f,0,9.76f),100).GetComponent<ActorSkin>();
        var eye=director.eye=new GameObject("Review Camera").AddComponent<Camera>();
        eye.tag="MainCamera";
        var from=new Vector3(.1f,1.31f,8.52f);
        eye.transform.SetPositionAndRotation(from,Quaternion.LookRotation(new Vector3(-4.2f,1.05f,8.52f)-from));
        eye.fieldOfView=32.3f;
        eye.farClipPlane=170;
        eye.nearClipPlane=.05f;
        eye.gameObject.AddComponent<AudioListener>();
        var moon=new GameObject("Moon").AddComponent<Light>();
        moon.type=LightType.Directional;
        moon.shadows=LightShadows.Soft;
        moon.lightmapBakeType=LightmapBakeType.Realtime;
        moon.transform.eulerAngles=new Vector3(44,-57,0);
        moon.color=new Color(.74f,.85f,1);
        moon.intensity=1.38f;
        moon.shadowStrength=.79f;
        RenderSettings.sun=moon;
        foreach(float x in new[]{-10.55f,10.55f})
            foreach(float z in new[]{.38f,9.43f,20.36f})
            {
                var lamp=new GameObject("Pool lantern").AddComponent<Light>();
                lamp.transform.position=new Vector3(x,2.87f,z);
                lamp.lightmapBakeType=LightmapBakeType.Realtime;
                lamp.range=4.4f;
                lamp.intensity=2.7f;
                lamp.color=new Color(1,.58f,.24f);
            }
        if(!EditorSceneManager.SaveScene(scene,Path)) throw new Exception("Save failed");
        return scene.path+" "+director.water.name;
    }
}
