using System;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using Daybreak;
using Object=UnityEngine.Object;

// Run ImportPair.NightCast first. No campaign or build-list references are changed.
public static class NightStudio
{
    const string Art="Assets/Art/";
    const string Path="Assets/Scenes/NightPairReview.unity";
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
    static void Ground()
    {
        var grass=Paint("MoonTurf");
        grass.SetFloat("_Turf",1);
        EditorUtility.SetDirty(grass);
        var town=Paint("MoonTown");
        var windows=Paint("LitWindows");
        windows.SetFloat("_Windows",1);
        EditorUtility.SetDirty(windows);
        Apply(Place("GardenBlock",Vector3.zero).transform,grass,town,windows);
    }

    static void Apply(Transform group,Material grass,Material town,Material windows)
    {
        foreach(var r in group.GetComponentsInChildren<MeshRenderer>())
        {
            if(r.name=="Violet haze") continue;
            bool house=r.name is "Gatepost" or "Chapel" or "Villa" or "Porch" or "Cottage" or "Hearth" or "StreetLamp";
            bool turf=r.sharedMaterial==grass || r.sharedMaterial.name=="Turf" || r.name is "Hill" or "Meadow";
            r.sharedMaterial=house?windows:turf?grass:town;
            PrefabUtility.RecordPrefabInstancePropertyModifications(r);
        }
    }

    // Run after BuildGarden.Landscape. The studio stores its materials as prefab
    // overrides, while the campaign switches them at runtime.
    public static string RefreshStreet()
    {
        if(EditorApplication.isPlaying || SceneManager.sceneCount!=1 || SceneManager.GetActiveScene().isDirty ||
            SceneManager.GetActiveScene().path==Path) throw new Exception("Open a clean campaign scene first");
        var scene=EditorSceneManager.OpenScene(Path,OpenSceneMode.Additive);
        try
        {
            var garden=scene.GetRootGameObjects().Single(r=>r.name=="GardenBlock");
            // Drop only the material slots whose old street renderers no longer exist.
            var mods=PrefabUtility.GetPropertyModifications(garden);
            var live=mods.Where(m=>m.target || m.propertyPath!="m_Materials.Array.data[0]").ToArray();
            if(live.Length!=mods.Length) PrefabUtility.SetPropertyModifications(garden,live);
            Apply(garden.transform.Find("Neighborhood"),Asset<Material>(Art+"MoonTurf.mat"),
                Asset<Material>(Art+"MoonTown.mat"),Asset<Material>(Art+"LitWindows.mat"));
            EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene)) throw new Exception(Path);
            return "Updated night materials on the studio street";
        }
        finally { EditorSceneManager.CloseScene(scene,true); }
    }

    static void Mooncap()
    {
        const string data="Assets/Daybreak/Data";
        if(!AssetDatabase.IsValidFolder(data+"/Night"))AssetDatabase.CreateFolder(data,"Night");
        const string path=data+"/Night/Mooncap.asset";
        if(AssetDatabase.LoadAssetAtPath<PlantType>(path))return;
        var p=ScriptableObject.CreateInstance<PlantType>();
        var halo=Asset<PlantType>(data+"/Campaign/Halo.asset");
        p.title="Лунник";
        p.description="Даёт 10 энергии, через 50 с вырастает и даёт 30";
        p.ability=Botany.Light;
        p.interval=halo.interval;
        p.firstProduction=halo.firstProduction;
        p.price=halo.price;
        p.health=halo.health;
        p.matureAfter=50;
        AssetDatabase.CreateAsset(p,path);
    }

    public static string Create()
    {
        var active=SceneManager.GetActiveScene();
        if(EditorApplication.isPlaying || active.isDirty || SceneManager.sceneCount!=1 ||
            AssetDatabase.LoadAssetAtPath<SceneAsset>(Path))throw new Exception("Require clean editor and new review scene");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var eye=new GameObject("Review Camera").AddComponent<Camera>();
        eye.tag="MainCamera";
        eye.transform.SetPositionAndRotation(new Vector3(0,1.39f,10.65f),Quaternion.Euler(3.2f,0,0));
        eye.fieldOfView=38;
        eye.farClipPlane=170;
        eye.nearClipPlane=.05f;
        eye.gameObject.AddComponent<AudioListener>();
        if((eye.cullingMask&1)==0)throw new Exception("Camera excludes the garden layer");
        RenderSettings.skybox=Paint("MoonSky","BlueHour");
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight=new Color(.27f,.36f,.56f);
        RenderSettings.ambientIntensity=1;
        Ground();
        var director=new GameObject("Night pair").AddComponent<NightPairReview>();
        director.eye=eye;
        director.shooter=Place("SporeActor",new Vector3(-1.02f,0,15),158).GetComponent<ActorSkin>();
        director.keeper=Place("LamplighterActor",new Vector3(1.02f,0,15),196).GetComponent<ActorSkin>();
        director.glass=director.keeper.GetComponentsInChildren<SkinnedMeshRenderer>().Single(r=>r.name=="Glass");
        director.glass.updateWhenOffscreen=true;
        var bulb=Paint("Wick");
        bulb.SetFloat("_Actor",1);
        bulb.SetFloat("_Glow",1);
        EditorUtility.SetDirty(bulb);
        director.glass.sharedMaterial=bulb;
        PrefabUtility.RecordPrefabInstancePropertyModifications(director.glass);
        director.pearls=new Transform[3];
        for(int i=0;i<3;i++)
        {
            var bead=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Object.DestroyImmediate(bead.GetComponent<Collider>());
            bead.name="Spore "+(i+1);
            bead.transform.SetParent(director.transform,false);
            bead.transform.localScale=Vector3.one*.153f;
            bead.GetComponent<Renderer>().sharedMaterial=bulb;
            director.pearls[i]=bead.transform;
            bead.SetActive(false);
        }

        Undo.IncrementCurrentGroup();
        int group=Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Night review lights");
        var moon=new GameObject("Moon").AddComponent<Light>();
        moon.type=LightType.Directional;
        moon.shadows=LightShadows.Soft;
        moon.lightmapBakeType=LightmapBakeType.Realtime;
        moon.transform.eulerAngles=new Vector3(47,32,0);
        moon.color=new Color(.68f,.84f,1);
        moon.intensity=1.27f;
        moon.shadowStrength=.83f;
        RenderSettings.sun=moon;
        Undo.RegisterCreatedObjectUndo(moon.gameObject,"Night review lights");
        var flame=director.flame=new GameObject("Jade flame").AddComponent<Light>();
        flame.type=LightType.Point;
        flame.lightmapBakeType=LightmapBakeType.Realtime;
        flame.shadows=LightShadows.None;
        flame.range=2.15f;
        flame.color=new Color(.12f,1,.91f);
        flame.intensity=.59f;
        flame.transform.position=director.glass.bounds.center;
        Undo.RegisterCreatedObjectUndo(flame.gameObject,"Night review lights");
        Undo.FlushUndoRecordObjects();
        Undo.CollapseUndoOperations(group);
        var label=Undo.GetCurrentGroupName();
        Mooncap();
        AssetDatabase.SaveAssets();
        if(!EditorSceneManager.SaveScene(scene,Path))throw new Exception("Save failed");
        return $"{scene.path} {label} {director.glass.bounds} {moon.shadows}, {flame.range}";
    }
}
