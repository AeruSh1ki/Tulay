using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.IO;

public static class TulayEnvironmentBaker
{
    const string DataFolder="Assets/SpillwayGenerated";
    const string PrefabPath="Assets/Resources/SpillwayEnvironment.prefab";
    const string ScenePath="Assets/SpillwayEnvironment.unity";
    const string DataPath=DataFolder+"/EnvironmentData.asset";

    [MenuItem("TULAY/Rebuild Spillway Environment")]
    public static void Rebuild()
    {
        if(!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var data=AssetDatabase.LoadAssetAtPath<Material>(DataPath);
        if(data==null || !File.Exists(PrefabPath))
            throw new System.InvalidOperationException("Build the initial environment first.");
        var oldAssets=AssetDatabase.LoadAllAssetsAtPath(DataPath);
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var root=new GameObject("Spillway Environment");
        var world=root.AddComponent<TulayWorld>();
        world.Build();
        var saved=new HashSet<UnityEngine.Object>();
        void SaveObject(UnityEngine.Object obj)
        {
            if(obj==null || saved.Contains(obj) || !string.IsNullOrEmpty(AssetDatabase.GetAssetPath(obj))) return;
            obj.hideFlags=HideFlags.None;
            AssetDatabase.AddObjectToAsset(obj,DataPath);
            saved.Add(obj);
        }
        foreach(var renderer in root.GetComponentsInChildren<Renderer>(true))
            foreach(var material in renderer.sharedMaterials)
            {
                if(material==null) continue;
                SaveObject(material);
                if(material.HasProperty("_MainTex")) SaveObject(material.mainTexture);
                if(material.HasProperty("_BumpMap")) SaveObject(material.GetTexture("_BumpMap"));
            }
        foreach(var filter in root.GetComponentsInChildren<MeshFilter>(true)) SaveObject(filter.sharedMesh);
        SaveObject(world.skyMaterial);
        AssetDatabase.SaveAssets();
        if(PrefabUtility.SaveAsPrefabAsset(root,PrefabPath)==null)
            throw new System.Exception("Could not save rebuilt environment.");
        Object.DestroyImmediate(root);
        scene=EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Single);
        RenderSettings.skybox=worldSky();
        Material worldSky() => AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath).GetComponent<TulayWorld>().skyMaterial;
        foreach(var camera in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))
            if(camera.orthographic)
            {
                camera.transform.position=TulayWorld.MapPosition(new Vector3(-8,180,8));
                camera.orthographicSize=85;
            }
        foreach(var marker in Object.FindObjectsByType<TulayMapMarker>(FindObjectsSortMode.None))
        {
            Vector3? position=marker.label switch
            {
                "Bebe house"=>TulayWorld.BebeHome+Vector3.up*4.5f,
                "Netnet house"=>TulayWorld.NetnetHome+Vector3.up*4.5f,
                "Lolo Santor / Lola Puring"=>TulayWorld.GrandparentsHome+Vector3.up*4.5f,
                "Nagas Bridge"=>new Vector3(58,TulayWorld.HighwayHeight+1.34f,49),
                "Village road"=>new Vector3(-5,1,31),
                "Riprap"=>new Vector3(-28,1,35),
                "River"=>new Vector3(-20,1,49),
                "Dirt basketball court"=>TulayWorld.CourtCenter+Vector3.up*3.5f,
                _=>null
            };
            if(position.HasValue) marker.transform.position=TulayWorld.MapPosition(position.Value);
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene,ScenePath);
        // The prefab and preview scene now refer to the new generated objects.
        foreach(var obj in oldAssets)
            if(obj!=null && obj!=data && !saved.Contains(obj))
                Object.DestroyImmediate(obj,true);
        EditorUtility.SetDirty(data);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("TULAY rebuilt the expanded Spillway environment.");
    }

    [MenuItem("TULAY/Open Spillway Environment")]
    public static void OpenEnvironment()
    {
        if(File.Exists(ScenePath))
        {
            if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(ScenePath);
        }
        else BuildInitial();
    }

    // Also usable with Unity's -executeMethod for the initial bake.
    public static void BuildInitial()
    {
        if(File.Exists(ScenePath) || File.Exists(PrefabPath) || File.Exists(DataPath))
            throw new System.InvalidOperationException("Environment assets already exist. Existing edits have been preserved.");
        if(!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        Directory.CreateDirectory(DataFolder);
        Directory.CreateDirectory("Assets/Resources");
        AssetDatabase.Refresh();
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var root=new GameObject("Spillway Environment");
        var world=root.AddComponent<TulayWorld>();
        world.Build();

        // Persist generated materials, textures and meshes so the scene remains editable.
        var data=new Material(Shader.Find("Standard")) { name="Spillway generated assets" };
        AssetDatabase.CreateAsset(data,DataPath);
        var saved=new HashSet<UnityEngine.Object>();
        void SaveObject(UnityEngine.Object obj)
        {
            if(obj==null || saved.Contains(obj) || !string.IsNullOrEmpty(AssetDatabase.GetAssetPath(obj))) return;
            obj.hideFlags=HideFlags.None;
            AssetDatabase.AddObjectToAsset(obj,DataPath);
            saved.Add(obj);
        }
        foreach(var renderer in root.GetComponentsInChildren<Renderer>(true))
            foreach(var material in renderer.sharedMaterials)
            {
                if(material==null) continue;
                SaveObject(material);
                if(material.HasProperty("_MainTex")) SaveObject(material.mainTexture);
                if(material.HasProperty("_BumpMap")) SaveObject(material.GetTexture("_BumpMap"));
            }
        foreach(var filter in root.GetComponentsInChildren<MeshFilter>(true)) SaveObject(filter.sharedMesh);
        SaveObject(world.skyMaterial);
        EditorUtility.SetDirty(data);
        AssetDatabase.SaveAssets();
        var prefab=PrefabUtility.SaveAsPrefabAsset(root,PrefabPath);
        if(prefab==null) throw new System.Exception("Could not save the environment prefab.");
        Object.DestroyImmediate(root);
        var instance=(GameObject)PrefabUtility.InstantiatePrefab(prefab);
        instance.name="Spillway Environment";

        var sun=new GameObject("Preview sunlight").AddComponent<Light>();
        sun.type=LightType.Directional;
        sun.color=new Color(1f,.84f,.63f);
        sun.intensity=1.05f;
        sun.shadows=LightShadows.Soft;
        sun.transform.rotation=Quaternion.Euler(38,-35,0);
        RenderSettings.fog=false; // Clear aerial view for editing the map.
        RenderSettings.fogMode=FogMode.ExponentialSquared;
        RenderSettings.skybox=world.skyMaterial;
        RenderSettings.fogDensity=.0065f;
        RenderSettings.fogColor=new Color(.48f,.51f,.49f);
        RenderSettings.ambientLight=new Color(.55f,.56f,.53f);
        var camera=new GameObject("Environment preview camera").AddComponent<Camera>();
        camera.transform.position=new Vector3(-8,145,8);
        camera.transform.rotation=Quaternion.Euler(90,0,0);
        camera.orthographic=true;
        camera.orthographicSize=55;
        camera.gameObject.AddComponent<AudioListener>();
        var labels=new GameObject("Map labels (Scene view)");
        void Mark(string text,Vector3 position,Color color)
        {
            var obj=new GameObject(text);
            obj.transform.SetParent(labels.transform,false);obj.transform.position=position;
            var marker=obj.AddComponent<TulayMapMarker>();
            marker.label=text;marker.markerColor=color;
        }
        Mark("Bebe house",TulayWorld.BebeHome+Vector3.up*4.5f,Color.cyan);
        Mark("Netnet house",TulayWorld.NetnetHome+Vector3.up*4.5f,Color.white);
        Mark("Lolo Santor / Lola Puring",TulayWorld.GrandparentsHome+Vector3.up*4.5f,new Color(1,.25f,.2f));
        Mark("Nagas Bridge",new Vector3(58,TulayWorld.HighwayHeight+1.34f,49),Color.yellow);
        Mark("Village road",new Vector3(-5,1,31),Color.yellow);
        Mark("Riprap",new Vector3(-28,1,35),Color.yellow);
        Mark("River",new Vector3(-20,1,49),Color.cyan);
        Mark("Dirt basketball court",TulayWorld.CourtCenter+Vector3.up*3.5f,new Color(1,.7f,.25f));
        Selection.activeGameObject=instance;
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene,ScenePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }
}
