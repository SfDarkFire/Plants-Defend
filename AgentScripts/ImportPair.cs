using System;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using Daybreak;
using Object=UnityEngine.Object;

// Import the artist's first two FBXs and create their runtime prefabs and review scene.
public static class ImportPair
{
    const string Art = "Assets/Art/";
    const string Review = "Assets/Scenes/PairReview.unity";
    static Material MaterialAsset(string name)
    {
        string path=Art+name+".mat";
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(m) return m;
        var shader=Shader.Find("Daybreak/"+name);
        if(!shader || ShaderUtil.ShaderHasError(shader)) throw new Exception(name+" shader failed");
        m=new Material(shader);
        AssetDatabase.CreateAsset(m,path);
        return m;
    }

    static GameObject Import(string name, Material paint, Scene sandbox = default, string directory = Art)
    {
        var path=directory+"Models/"+name+".fbx";
        var importer=(ModelImporter)AssetImporter.GetAtPath(path);
        importer.animationType=ModelImporterAnimationType.Generic;
        importer.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;
        importer.animationCompression=ModelImporterAnimationCompression.Off;
        importer.importNormals=ModelImporterNormals.Import;
        importer.importTangents=ModelImporterTangents.None;
        importer.materialImportMode=ModelImporterMaterialImportMode.None;
        importer.importCameras=false;
        importer.importLights=false;
        importer.importAnimation=true;
        var clips=importer.defaultClipAnimations;
        foreach(var c in clips)
        {
            c.name=c.takeName.Split('|').Last();
            c.loopTime=c.name is "Idle" or "Walk" or "Dash" or "Climb" or "Descend" or "Row" or "Swim" or "Heal" or "Slide";
            c.keepOriginalOrientation=true;
            c.keepOriginalPositionY=true;
            c.keepOriginalPositionXZ=true;
            c.lockRootHeightY=true;
            c.lockRootPositionXZ=true;
            c.lockRootRotation=true;
        }
        importer.clipAnimations=clips;
        importer.SaveAndReimport();
        var model=AssetDatabase.LoadAssetAtPath<GameObject>(path);
        var motions=AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>()
            .Where(a=>!a.name.StartsWith("__")).ToDictionary(a=>a.name);
        string controllerPath=directory+name+".controller";
        var ctrl=AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
        if(!ctrl)ctrl=AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        var sm=ctrl.layers[0].stateMachine;
        int j=0;
        foreach(var id in new[]{"Idle","Walk","Attack","Death","Dash","Climb","Descend","Row","Dive","Swim","Surface","Catch","Vent","Prepare","Heal","Brace","Shatter","Slide","Recover","Rivet1","Rivet2","Rivet3","Charge","Burst","Open","Whistle"})
        {
            if(id is not ("Idle" or "Attack" or "Death") && !motions.ContainsKey(id)) continue;
            var state=sm.states.Select(s=>s.state).FirstOrDefault(s=>s.name==id) ??
                sm.AddState(id,new Vector3(300,80*j+50,0));
            state.motion=motions[id];
            if(id=="Idle")sm.defaultState=state;
            j++;
        }
        EditorUtility.SetDirty(ctrl);
        if(directory!=Art)AssetDatabase.SaveAssetIfDirty(ctrl);
        var parent=new GameObject(name+"Actor");
        if(sandbox.IsValid()) SceneManager.MoveGameObjectToScene(parent,sandbox);
        var mesh=(GameObject)Object.Instantiate(model,parent.transform);
        mesh.name="Model";
        var skin=parent.AddComponent<ActorSkin>();
        foreach (var renderer in mesh.GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            renderer.sharedMaterial=paint;
            if(renderer.name=="Plates") skin.plates=renderer;
            if(renderer.name=="Highlight")
            {
                if(name=="Bladderwort")
                {
                    renderer.sharedMaterial=MaterialAsset("DewBubble");
                    renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                }
                else skin.lantern=renderer;
            }
            if(name=="Halo" || renderer.name=="Dew") skin.lantern=renderer;
        }
        if((name is "Rivets" or "Potter" or "Sleepwalker" or "Skimmer") && !skin.plates)
            throw new Exception("Missing removable armour in "+name);
        skin.animator=mesh.GetComponent<Animator>();
        if(!skin.animator) skin.animator=mesh.AddComponent<Animator>();
        skin.animator.runtimeAnimatorController=ctrl;
        skin.animator.applyRootMotion=false;
        skin.deathDuration=motions["Death"].length;
        string prefabPath=directory+name+"Actor.prefab";
        var prefab=PrefabUtility.SaveAsPrefabAsset(parent,prefabPath);
        Object.DestroyImmediate(parent);
        return prefab;
    }

    // Build an isolated gallery. The campaign keeps its own FBXs, controllers and prefabs.
    public static string Daylight()
    {
        const string output=Art+"Daylight/";
        const string path="Assets/Scenes/DaylightReview.unity";
        if(Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))
            throw new InvalidOperationException("Save open scenes first.");
        AssetDatabase.Refresh();
        var paint=MaterialAsset("Orchard");
        var floor=AssetDatabase.LoadAssetAtPath<Material>(output+"Studio.mat");
        var shader=Shader.Find("Daybreak/DaylightStudio");
        if(!shader || ShaderUtil.ShaderHasError(shader))throw new Exception("Check DaylightStudio shader");
        if(!floor)
        {
            floor=new Material(shader);
            AssetDatabase.CreateAsset(floor,output+"Studio.mat");
        }
        floor.SetFloat("_Spacing",DaylightReview.Spacing);
        floor.SetFloat("_Aisle",DaylightReview.Aisle);
        AssetDatabase.SaveAssetIfDirty(floor);
        var names=new[]{"Halo","Pod","Bastion","Chime","Ember","Thorn","Duet",
            "Gardener","Rivets","Courier","Apiarist","Potter"};
        var preview=EditorSceneManager.NewPreviewScene();
        GameObject[] actors;
        try { actors=names.Select(n=>Import(n,paint,preview,output)).ToArray(); }
        finally { EditorSceneManager.ClosePreviewScene(preview); }
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var room=new GameObject("Daylight").AddComponent<DaylightReview>();
        room.cast=new ActorSkin[names.Length];
        for(int i=0;i<names.Length;++i)
        {
            bool plant=i<DaylightReview.Plants;
            float mid=plant ? (DaylightReview.Plants-1)*.5f : (DaylightReview.Plants+names.Length-1)*.5f;
            var instance=(GameObject)PrefabUtility.InstantiatePrefab(actors[i],scene);
            instance.transform.SetPositionAndRotation(
                new Vector3((i-mid)*DaylightReview.Spacing,0,plant?DaylightReview.Aisle:-DaylightReview.Aisle),
                Quaternion.Euler(0,plant?180:0,0));
            PrefabUtility.RecordPrefabInstancePropertyModifications(instance.transform);
            room.cast[i]=instance.GetComponent<ActorSkin>();
        }
        var plane=GameObject.CreatePrimitive(PrimitiveType.Plane);
        plane.name="Floor";
        plane.transform.localScale=Vector3.one*24;
        var surface=plane.GetComponent<Renderer>();
        surface.sharedMaterial=floor;
        surface.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        var light=new GameObject("Softbox").AddComponent<Light>();
        light.type=LightType.Directional;
        light.transform.rotation=Quaternion.Euler(55,32,0);
        light.shadows=LightShadows.Soft;
        light.shadowStrength=.78f;
        light.shadowBias=.03f;
        light.shadowNormalBias=.18f;
        RenderSettings.sun=light;
        var lens=room.lens=new GameObject("Main Camera").AddComponent<Camera>();
        lens.tag="MainCamera";
        lens.clearFlags=CameraClearFlags.SolidColor;
        lens.backgroundColor=floor.GetColor("_Backdrop");
        lens.nearClipPlane=.035f;
        lens.farClipPlane=85;
        lens.allowMSAA=true;
        room.Home();
        if(!EditorSceneManager.SaveScene(scene,path))throw new Exception(path);
        if(SceneView.lastActiveSceneView)
            SceneView.lastActiveSceneView.LookAtDirect(Vector3.up*.62f,Quaternion.Euler(39,-24,0),10);
        Moonlight();
        Poolside();
        Mistlight();
        Sunroof();
        return Starlight();
    }

    // Extend the saved gallery in place. Never rebuild or replace the approved day instances.
    public static string Moonlight() => ExtendGallery("Moonlight","MoonGarden",DaylightReview.DayCount,
        DaylightReview.NightCenter,DaylightReview.NightPlants,
        "Mooncap","Spore","Inkcap","Shieldcap","Floatbud","Lamplighter","Sleepwalker","Bellringer");
    public static string Poolside() => ExtendGallery("Poolside","Orchard",DaylightReview.PoolStart,
        DaylightReview.PoolCenter,DaylightReview.PoolPlants,
        "Arrowleaf","Bladderwort","Pitcher","Thunderpear","Physalis","Oarsman","Diver","Skimmer");
    public static string Mistlight() => ExtendGallery("Mistlight","MoonGarden",DaylightReview.MistStart,
        DaylightReview.MistCenter,DaylightReview.MistPlants,
        "Sundew","Cattail","Windflower","Hazel","Rootpot","MistBrewer","Bobber","Organist");

    public static string Sunroof() => ExtendGallery("Sunroof","Orchard",DaylightReview.RoofStart,
        DaylightReview.RoofCenter,DaylightReview.RoofPlants,
        "Rowan","ResinPine","Houseleek","Thistle","Firepoppy","Roofer","Sweep","Stovemaker");

    public static string Starlight() => ExtendGallery("Starlight","MoonGarden",DaylightReview.StarStart,
        DaylightReview.StarCenter,DaylightReview.StarPlants,
        "Sparkcone","Pomegranate","Starleaf","Parasol","Lungwort","Riveter","Signalman");

    // Reimport the approved exhibition rigs only when the shared Death clip changes.
    public static string RefreshFalls()
    {
        var scene=SceneManager.GetActiveScene();
        if(EditorApplication.isPlaying || scene.path!="Assets/Scenes/DaylightReview.unity" || scene.isDirty)
            throw new InvalidOperationException("Open a saved DaylightReview in Edit Mode.");
        AssetDatabase.Refresh();
        var preview=EditorSceneManager.NewPreviewScene();
        try
        {
            foreach(var name in new[]{"Gardener","Rivets","Courier","Apiarist","Potter"})
                Import(name,MaterialAsset("Orchard"),preview,Art+"Daylight/");
            foreach(var name in new[]{"Lamplighter","Sleepwalker","Bellringer"})
                Import(name,MaterialAsset("MoonGarden"),preview,Art+"Moonlight/");
        }
        finally { EditorSceneManager.ClosePreviewScene(preview); }
        Poolside();
        return Mistlight();
    }

    static string ExtendGallery(string section,string material,int start,float center,int plants,params string[] names)
    {
        string output=Art+section+"/";
        var scene=SceneManager.GetActiveScene();
        if(EditorApplication.isPlaying || scene.path!="Assets/Scenes/DaylightReview.unity" || scene.isDirty)
            throw new InvalidOperationException("Open a saved DaylightReview in Edit Mode.");
        var room=Object.FindAnyObjectByType<DaylightReview>();
        if(!room || room.gameObject.scene!=scene || (room.cast.Length!=start && room.cast.Length<start+names.Length))
            throw new InvalidOperationException("Unexpected gallery layout");
        AssetDatabase.Refresh();
        var paint=MaterialAsset(material);
        var preview=EditorSceneManager.NewPreviewScene();
        GameObject[] actors;
        try { actors=names.Select(n=>Import(n,paint,preview,output)).ToArray(); }
        finally { EditorSceneManager.ClosePreviewScene(preview); }
        if(room.cast.Length==start)
        {
            Array.Resize(ref room.cast,start+names.Length);
            for(int i=0;i<names.Length;i++)
            {
                bool flower=i<plants;
                float mid=flower?(plants-1)*.5f:(plants+names.Length-1)*.5f;
                var instance=(GameObject)PrefabUtility.InstantiatePrefab(actors[i],scene);
                bool rooftop=start==DaylightReview.RoofStart || start==DaylightReview.StarStart;
                float spacing=rooftop && !flower?DaylightReview.RoofStep:DaylightReview.Spacing;
                float x=center+(i-mid)*spacing;
                instance.transform.SetPositionAndRotation(new Vector3(x,0,flower?DaylightReview.Aisle:-DaylightReview.Aisle),
                    Quaternion.Euler(0,flower?180:0,0));
                PrefabUtility.RecordPrefabInstancePropertyModifications(instance.transform);
                room.cast[i+start]=instance.GetComponent<ActorSkin>();
                if(names[i]=="Lamplighter")room.lamplighter=room.cast[i+start];
            }
            if(start==DaylightReview.StarStart)room.Stars();
            else if(start==DaylightReview.RoofStart)room.Roof();
            else if(start==DaylightReview.MistStart)room.Mist();
            else if(start==DaylightReview.PoolStart)room.Pool();
            else room.Night();
            EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene))throw new Exception(scene.path);
        }
        if(SceneView.lastActiveSceneView)
            SceneView.lastActiveSceneView.LookAtDirect(new Vector3(center,.83f,0),
                Quaternion.Euler(34,-17,0),8);
        return scene.path+" / "+room.cast.Length;
    }

    public static string MoonRoofCast() => ImportNight("Sparkcone","Starleaf","Parasol","Lungwort","Signalman");
    public static string MoonRoofPair() => ImportNight("Pomegranate","Riveter");
    public static string MistCast() => ImportNight("Sundew","MistBrewer");
    public static string MistEnsemble() => ImportNight("Cattail","Windflower","Hazel","Rootpot","Bobber","Organist");
    public static string NightCast() => ImportNight("Spore","Lamplighter");
    public static string NightPlants() => ImportNight("Mooncap","Inkcap","Shieldcap","Floatbud");
    public static string NightZombies() => ImportNight("Sleepwalker","Bellringer");

    static string ImportNight(params string[] names)
    {
        if(EditorApplication.isPlaying || SceneManager.GetActiveScene().isDirty)
            throw new Exception("Clean editor required");
        AssetDatabase.Refresh();
        var paint=MaterialAsset("MoonGarden");
        paint.SetFloat("_Actor",1);
        EditorUtility.SetDirty(paint);
        var sandbox=EditorSceneManager.NewPreviewScene();
        try
        {
            string summary="";
            foreach(var name in names)
            {
                var p=Import(name,paint,sandbox);
                if(name=="Mooncap")
                {
                    var moon=AssetDatabase.LoadAssetAtPath<PlantType>("Assets/Daybreak/Data/Night/Mooncap.asset");
                    if(!moon || !p.GetComponent<ActorSkin>().lantern) throw new Exception("Missing Mooncap or its dew");
                    moon.prefab=p;
                    EditorUtility.SetDirty(moon);
                }
                var tris=p.GetComponentsInChildren<SkinnedMeshRenderer>().Sum(r=>r.sharedMesh.triangles.Length/3);
                if(tris<2000 || tris>6000) throw new Exception(name+" "+tris);
                summary+=name+" "+tris+" / "+string.Join(",",p.GetComponent<ActorSkin>().animator.runtimeAnimatorController.animationClips.Select(c=>c.name))+" ";
            }
            AssetDatabase.SaveAssets();
            return summary;
        }
        finally { EditorSceneManager.ClosePreviewScene(sandbox); }
    }

    public static string Cast() => ImportDay("Halo","Bastion","Chime","Ember","Thorn","Duet","Rivets","Courier","Apiarist","Potter");
    public static string RoofEnsemble() =>
        ImportDay("ResinPine","Thistle","Houseleek","Firepoppy","Sweep","Stovemaker");

    public static string RoofCast() => ImportDay("Rowan","Roofer");
    public static string PoolCast() => ImportDay("Arrowleaf","Oarsman");
    public static string PoolEnsemble() => ImportDay("Bladderwort","Pitcher","Thunderpear","Physalis","Diver","Skimmer");

    static string ImportDay(params string[] names)
    {
        if(EditorApplication.isPlaying || SceneManager.GetActiveScene().isDirty)
            throw new Exception("Require a clean editor");
        AssetDatabase.Refresh();
        var paint=MaterialAsset("Orchard");
        var summary="";
        var sandbox=EditorSceneManager.NewPreviewScene();
        try
        {
            foreach(var name in names)
            {
                var p=Import(name,paint,sandbox);
                var tris=p.GetComponentsInChildren<SkinnedMeshRenderer>().Sum(r=>r.sharedMesh.triangles.Length/3);
                if(tris<2000 || tris>6000) throw new Exception(name+" "+tris);
                summary+=name+" "+tris+" / "+p.GetComponent<ActorSkin>().animator.runtimeAnimatorController.animationClips.Length+"; ";
            }
            AssetDatabase.SaveAssets();
        }
        finally { EditorSceneManager.ClosePreviewScene(sandbox); }
        return summary;
    }

    public static string Create()
    {
        AssetDatabase.Refresh();
        var scene=SceneManager.GetActiveScene();
        if(EditorApplication.isPlaying || scene.isDirty || AssetDatabase.LoadAssetAtPath<SceneAsset>(Review))
            throw new Exception("Require a clean editor and no existing review scene");
        scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var material=MaterialAsset("Orchard");
        var player=new GameObject("CharacterTurntable").AddComponent<PairReview>();
        player.pod=((GameObject)PrefabUtility.InstantiatePrefab(Import("Pod",material))).GetComponent<ActorSkin>();
        player.gardener=((GameObject)PrefabUtility.InstantiatePrefab(Import("Gardener",material))).GetComponent<ActorSkin>();
        player.pod.transform.SetPositionAndRotation(new Vector3(-.88f,0,0),Quaternion.Euler(0,152,0));
        player.gardener.transform.SetPositionAndRotation(new Vector3(.87f,0,0),Quaternion.Euler(0,198,0));
        var plane=GameObject.CreatePrimitive(PrimitiveType.Plane);
        Object.DestroyImmediate(plane.GetComponent<Collider>());
        plane.name="Studio Floor";
        plane.transform.localScale=Vector3.one*12;
        plane.GetComponent<Renderer>().sharedMaterial=MaterialAsset("ReviewStage");
        var cam=new GameObject("Main Camera").AddComponent<Camera>();
        cam.tag="MainCamera";
        cam.orthographic=true;
        cam.orthographicSize=1.36f;
        cam.transform.rotation=Quaternion.Euler(8,0,0);
        cam.transform.position=new Vector3(0,1.083f,0)-cam.transform.forward*6;
        cam.clearFlags=CameraClearFlags.SolidColor;
        cam.backgroundColor=new Color(.843f,.926f,.9f);
        cam.gameObject.AddComponent<AudioListener>();
        var sun=new GameObject("Key").AddComponent<Light>();
        sun.type=LightType.Directional;
        sun.shadows=LightShadows.Soft;
        sun.transform.eulerAngles=new Vector3(48,29,0);
        sun.shadowStrength=.64f;
        RenderSettings.sun=sun;
        AssetDatabase.SaveAssets();
        if(!EditorSceneManager.SaveScene(scene,Review)) throw new Exception("Scene save failed");
        return scene.path;
    }
}
