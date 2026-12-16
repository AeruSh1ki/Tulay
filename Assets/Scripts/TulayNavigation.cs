using UnityEngine;

public partial class TulayGame
{
    Texture2D arrow;
    void DrawDirection(float angle)
    {
        if(arrow==null)
        {
            const int size=32;
            arrow=new Texture2D(size,size,TextureFormat.RGBA32,false);
            arrow.filterMode=FilterMode.Bilinear;
            var pixels=new Color[size*size];
            for(int y=0;y<size;y++) for(int x=0;x<size;x++)
            {
                float dx=Mathf.Abs(x-15.5f);
                bool tip=y>=15 && y<=29 && dx<=(29-y)*.8f;
                bool stem=y>=3 && y<17 && dx<=3;
                pixels[y*size+x]=tip || stem?Color.white:Color.clear;
            }
            arrow.SetPixels(pixels);arrow.Apply();
        }
        var matrix=GUI.matrix;var color=GUI.color;
        var pivot=new Vector2(345,44);
        GUIUtility.RotateAroundPivot(angle,pivot);
        GUI.color=new Color(.83f,.77f,.58f);
        GUI.DrawTexture(new Rect(pivot.x-12,pivot.y-12,24,24),arrow);
        GUI.color=color;GUI.matrix=matrix;
    }
}
