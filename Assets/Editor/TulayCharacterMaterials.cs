using System.IO;
using UnityEditor;
using UnityEngine;

public static class TulayCharacterMaterials
{
    const string Textures="Assets/CharacterTextures";
    const string Materials="Assets/CharacterMaterials";
    const string Models="Assets/Resources/Characters";

    [MenuItem("TULAY/Refresh character materials")]
    public static void Refresh()
    {
        if(!AssetDatabase.IsValidFolder(Materials))
            AssetDatabase.CreateFolder("Assets","CharacterMaterials");
        AssetDatabase.Refresh();
        foreach(string file in Directory.GetFiles(Textures,"*.png"))
        {
            string name=Path.GetFileNameWithoutExtension(file);
            string path=Materials+"/"+name+".mat";
            var material=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(material==null)
            {
                material=new Material(Shader.Find("Standard")) { name=name };
                AssetDatabase.CreateAsset(material,path);
            }
            material.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(file.Replace('\\','/'));
            material.SetFloat("_Glossiness",.08f);
            EditorUtility.SetDirty(material);
        }
        AssetDatabase.SaveAssets();
        foreach(string file in Directory.GetFiles(Models,"*.fbx"))
        {
            string path=file.Replace('\\','/');
            var importer=(ModelImporter)AssetImporter.GetAtPath(path);
            foreach(var asset in AssetDatabase.LoadAllAssetsAtPath(path))
            {
                if(!(asset is Material source)) continue;
                var target=AssetDatabase.LoadAssetAtPath<Material>(Materials+"/"+source.name+".mat");
                if(target==null) continue;
                importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material),source.name),target);
            }
            importer.SaveAndReimport();
        }
        Debug.Log("CHARACTER_MATERIALS_DONE");
    }
}
