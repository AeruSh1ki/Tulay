#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
public static class TulayPhotoDeveloperTools
{
    [MenuItem("TULAY/Spawn Test Photo Mark")]
    static void Spawn()
    {
        if (!Application.isPlaying || Camera.main==null) return;
        var view=Camera.main.transform;
        var mark=GameObject.CreatePrimitive(PrimitiveType.Cube);
        mark.name="Test photo mark";
        mark.transform.position=view.position+view.forward*1.5f;
        mark.transform.localScale=Vector3.one*.3f;
        mark.GetComponent<BoxCollider>().isTrigger=true;
        mark.AddComponent<TulayPhotoMark>().id=15;
        Selection.activeGameObject=mark;
    }
}
#endif
