using System;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using Daybreak;

// Pipeline entry points for the boss alone. No campaign or build settings are written here.
public static class FlywheelStudio
{
    const string Art="Assets/Art/";
    const string Model=Art+"Models/Flywheel.fbx";
    const string Review="Assets/Scenes/FlywheelReview.unity";

    static Material Paint(string id)
    {
        string path=Art+id+".mat";
        var shader=Shader.Find("Daybreak/"+id);
        if(!shader || ShaderUtil.ShaderHasError(shader))throw new Exception(id+" shader");
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m)
        {
            m=new Material(shader);
            AssetDatabase.CreateAsset(m,path);
        }
        return m;
    }

    static void Check()
    {
        if(EditorApplication.isPlaying || SceneManager.sceneCount!=1 || SceneManager.GetActiveScene().isDirty)
            throw new Exception("Stop Play Mode and keep one saved scene open");
    }

    public static string Import()
    {
        Check();
        AssetDatabase.Refresh();
        var importer=(ModelImporter)AssetImporter.GetAtPath(Model);
        if(!importer)throw new Exception(Model);
        importer.animationType=ModelImporterAnimationType.Generic;
        importer.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;
        importer.animationCompression=ModelImporterAnimationCompression.Off;
        importer.importNormals=ModelImporterNormals.Import;
        importer.importTangents=ModelImporterTangents.None;
        importer.importCameras=false;
        importer.importLights=false;
        importer.materialImportMode=ModelImporterMaterialImportMode.None;
        importer.importAnimation=true;
        importer.optimizeGameObjects=false;
        importer.meshCompression=ModelImporterMeshCompression.Off;
        var clips=importer.defaultClipAnimations;
        foreach(var c in clips)
        {
            c.name=c.takeName.Split('|').Last();
            c.loopTime=c.name=="Idle";
            c.keepOriginalOrientation=c.keepOriginalPositionY=c.keepOriginalPositionXZ=true;
            c.lockRootHeightY=c.lockRootPositionXZ=c.lockRootRotation=true;
        }
        importer.clipAnimations=clips;
        importer.SaveAndReimport();
        var art=AssetDatabase.LoadAssetAtPath<GameObject>(Model);
        var motions=AssetDatabase.LoadAllAssetsAtPath(Model).OfType<AnimationClip>()
            .Where(a=>!a.name.StartsWith("__")).ToDictionary(a=>a.name);
        string controllerPath=Art+"Flywheel.controller";
        var ctrl=AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
        if(!ctrl)ctrl=AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        var sm=ctrl.layers[0].stateMachine;
        int j=0;
        foreach(string id in new[]{"Idle","Wake","DeployL","DeployR","Hurl","Recoil","BreakR","BreakL","Breach","Shutdown"})
        {
            var state=sm.states.Select(s=>s.state).FirstOrDefault(s=>s.name==id) ??
                sm.AddState(id,new Vector3(300+(j%2)*240,80*(j/2)+45,0));
            state.motion=motions[id];
            if(id=="Idle")sm.defaultState=state;
            j++;
        }
        EditorUtility.SetDirty(ctrl);
        var preview=EditorSceneManager.NewPreviewScene();
        try
        {
            var go=new GameObject("FlywheelActor");
            SceneManager.MoveGameObjectToScene(go,preview);
            var machine=UnityEngine.Object.Instantiate(art,go.transform);
            machine.name="Model";
            var actor=machine.GetComponent<Animator>();
            actor.applyRootMotion=false;
            actor.runtimeAnimatorController=ctrl;
            actor.cullingMode=AnimatorCullingMode.AlwaysAnimate;
            var skin=machine.GetComponentsInChildren<SkinnedMeshRenderer>().Single();
            skin.sharedMaterial=Paint("Flywheel");
            // Include the complete throw and the sliding car in culling from every roof position.
            skin.localBounds=new Bounds(new Vector3(0,-10,9),new Vector3(45,40,34));
            // The FBX bind pose includes every mesh. Start the prefab with a closed engine.
            foreach(var joint in machine.GetComponentsInChildren<Transform>())
                if(joint.name is "Rupture" or "Cargo")joint.localScale=Vector3.one*.0001f;
            var mesh=skin.sharedMesh;
            string report=mesh.triangles.Length/3+" tris, "+mesh.vertexCount+" vertices, "+skin.bones.Length+" joints, "+
                mesh.colors32.Length+" colors, "+mesh.uv.Length+"/"+mesh.uv2.Length+" UVs, "+motions.Count+" clips, "+
                string.Join(" ",new[]{"Head","FenderL","Rupture","HookR","HookL","Cargo","Body"}.Select(n=>{
                    var t=machine.GetComponentsInChildren<Transform>().FirstOrDefault(b=>b.name==n);
                    return n+(t?t.position.ToString():"missing");
                }));
            PrefabUtility.SaveAsPrefabAsset(go,Art+"FlywheelActor.prefab");
            AssetDatabase.SaveAssetIfDirty(ctrl);
            return report;
        }
        finally { EditorSceneManager.ClosePreviewScene(preview); }
    }

    static GameObject Place(string id,Vector3 position,float angle=0)
    {
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Art+id+".prefab");
        if(!prefab)throw new Exception(id);
        var go=(GameObject)PrefabUtility.InstantiatePrefab(prefab);
        go.transform.SetPositionAndRotation(position,Quaternion.Euler(0,angle,0));
        PrefabUtility.RecordPrefabInstancePropertyModifications(go.transform);
        return go;
    }

    public static string Dress()
    {
        Check();
        var scene=SceneManager.GetActiveScene();
        if(scene.path!=Review)throw new Exception(scene.path);
        var p=UnityEngine.Object.FindAnyObjectByType<FlywheelReview>();
        p.Station();
        var yard=GameObject.Find("GardenBlock");
        foreach(var r in yard.GetComponentsInChildren<MeshRenderer>())
        {
            if(r.name!="Violet haze")continue;
            r.sharedMaterial=PrefabUtility.GetCorrespondingObjectFromSource(r).sharedMaterial;
            PrefabUtility.RecordPrefabInstancePropertyModifications(r);
        }
        p.effects=Paint("ForgeLight");
        Lighting();
        EditorSceneManager.MarkSceneDirty(scene);
        if(!EditorSceneManager.SaveScene(scene))throw new Exception(Review);
        return scene.path;
    }

    static void Lighting()
    {
        RenderSettings.skybox=Paint("FlywheelSky");
        RenderSettings.ambientLight=new Color(.182f,.232f,.445f);
        var moon=RenderSettings.sun;
        moon.color=new Color(.59f,.693f,1);
        moon.intensity=1.16f;
        moon.transform.eulerAngles=new Vector3(34,28,0);
    }

    // Leave the saved review framed from the roof, with no hierarchy selection or gizmo on the actor.
    public static string Frame()
    {
        Check();
        var scene=SceneManager.GetActiveScene();
        if(scene.path!=Review)throw new Exception(scene.path);
        var p=UnityEngine.Object.FindAnyObjectByType<FlywheelReview>();
        var sv=SceneView.lastActiveSceneView;
        if(sv && !sv.in2DMode)
        {
            var cam=p.eye.transform;
            sv.LookAtDirect(cam.position+cam.forward*25,cam.rotation,12.5f);
            sv.Repaint();
        }
        var game=Resources.FindObjectsOfTypeAll<EditorWindow>()
            .FirstOrDefault(w=>w.GetType().Name=="GameView");
        if(game)game.Focus();
        var nodes=p.machine.GetComponentsInChildren<Transform>();
        return scene.path+" saved="+!scene.isDirty+" GameView="+(game!=null)+
            " car="+nodes.Single(t=>t.name=="Cargo").localScale.x+
            " rupture="+nodes.Single(t=>t.name=="Rupture").localScale.x+
            " sky="+RenderSettings.skybox.name;
    }

    public static string Create()
    {
        Check();
        if(AssetDatabase.LoadAssetAtPath<SceneAsset>(Review))throw new Exception("Review already exists");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var town=AssetDatabase.LoadAssetAtPath<Material>(Art+"MoonTown.mat");
        var windows=AssetDatabase.LoadAssetAtPath<Material>(Art+"LitWindows.mat");
        var yard=Place("GardenBlock",new Vector3(0,-FlywheelReview.Ground,-16.99f),180);
        foreach(var r in yard.GetComponentsInChildren<MeshRenderer>())
        {
            if(r.name=="Violet haze")continue;
            r.sharedMaterial=r.name is "Cottage" or "Villa" or "Hearth"?windows:town;
            PrefabUtility.RecordPrefabInstancePropertyModifications(r);
        }
        var groveMesh=AssetDatabase.LoadAssetAtPath<GameObject>(Art+"Neighborhood/Grove.fbx")
            .GetComponentInChildren<MeshFilter>().sharedMesh;
        for(int i=-2;i<=2;i++)
        {
            var grove=new GameObject("Canopy",typeof(MeshFilter),typeof(MeshRenderer));
            grove.GetComponent<MeshFilter>().sharedMesh=groveMesh;
            grove.GetComponent<MeshRenderer>().sharedMaterial=town;
            grove.transform.SetPositionAndRotation(new Vector3(28*i,-10.65f,57+6*(i%2)),Quaternion.Euler(0,180+7*i,0));
            grove.transform.localScale=Vector3.one*1.14f;
        }
        var moon=new GameObject("Moon").AddComponent<Light>();
        moon.type=LightType.Directional;
        moon.shadows=LightShadows.Soft;
        moon.lightmapBakeType=LightmapBakeType.Realtime;
        moon.transform.eulerAngles=new Vector3(42,32,0);
        moon.color=new Color(.74f,.85f,1);
        moon.intensity=1.38f;
        moon.shadowStrength=.71f;
        moon.shadowBias=.14f;
        moon.shadowNormalBias=.21f;
        RenderSettings.sun=moon;
        RenderSettings.skybox=AssetDatabase.LoadAssetAtPath<Material>(Art+"MoonSky.mat");
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight=new Color(.27f,.36f,.56f);
        var sceneView=new GameObject("Flywheel · Roof").AddComponent<FlywheelReview>();
        var eye=new GameObject("Main Camera").AddComponent<Camera>();
        eye.tag="MainCamera";
        eye.gameObject.AddComponent<AudioListener>();
        eye.nearClipPlane=.065f;eye.farClipPlane=176;
        sceneView.eye=eye;
        sceneView.Station();
        sceneView.effects=Paint("ForgeLight");
        Lighting();
        var go=Place("FlywheelActor",new Vector3(0,-FlywheelReview.Ground,FlywheelReview.Street),180);
        sceneView.machine=go.GetComponentInChildren<Animator>();
        sceneView.passenger=Place("RiveterActor",new Vector3(9.46f,-FlywheelReview.Ground,28.6f),180)
            .GetComponent<ActorSkin>();
        sceneView.passenger.gameObject.SetActive(false);
        PrefabUtility.RecordPrefabInstancePropertyModifications(sceneView.passenger.gameObject);
        if(!EditorSceneManager.SaveScene(scene,Review))throw new Exception(Review);
        return scene.path;
    }
}
