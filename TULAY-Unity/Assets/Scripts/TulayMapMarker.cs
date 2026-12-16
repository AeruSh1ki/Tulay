using UnityEngine;

// Scene-view labels for the editable map. They do not render in gameplay.
public class TulayMapMarker : MonoBehaviour
{
    public string label;
    public Color markerColor=Color.white;
#if UNITY_EDITOR
    void OnDrawGizmos()
    {
        Gizmos.color=markerColor;
        Gizmos.DrawWireSphere(transform.position,1.1f);
        var style=new GUIStyle(UnityEditor.EditorStyles.boldLabel);
        style.normal.textColor=markerColor;
        UnityEditor.Handles.Label(transform.position+Vector3.up*2,label,style);
    }
#endif
}
