#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class TulayHideDeveloperTools
{
    [MenuItem("TULAY/Spawn Test Hiding Spot")]
    static void SpawnTestSpot()
    {
        var game=Object.FindFirstObjectByType<TulayGame>();
        var camera=Camera.main;
        if(game==null || camera==null) { Debug.LogWarning("Start Chapter1 before spawning a test hiding spot."); return; }
        var go=new GameObject("TEST Hiding Spot (Editor Only)");
        go.transform.position=camera.transform.position+camera.transform.forward*1.5f;
        var collider=go.AddComponent<BoxCollider>(); collider.isTrigger=true; collider.size=new Vector3(1.2f,1.8f,.8f);
        game.RegisterHideSpot(go.AddComponent<TulayHideSpot>());
        Selection.activeGameObject=go;
    }
}
#endif
