using UnityEngine;

public static class TulayInventoryIcons
{
    public static Texture2D[] Create()
    {
        var icons=new Texture2D[7];
        for(int id=0;id<icons.Length;id++)
        {
            const int n=96;
            var tex=new Texture2D(n,n,TextureFormat.RGBA32,false);
            tex.name="Inventory icon "+id;tex.filterMode=FilterMode.Bilinear;
            var pixels=new Color[n*n];
            for(int j=0;j<n;j++) for(int i=0;i<n;i++)
            {
                float x=(i-47.5f)/48,y=(j-47.5f)/48;
                bool Rect(float cx,float cy,float w,float h,float r)
                {
                    float dx=Mathf.Max(0,Mathf.Abs(x-cx)-w+r);
                    float dy=Mathf.Max(0,Mathf.Abs(y-cy)-h+r);
                    return dx*dx+dy*dy<=r*r;
                }
                Color c=Color.clear;
                if(id==0)
                {
                    if(Rect(0,-.17f,.19f,.57f,.09f)) c=new Color(.28f,.30f,.25f);
                    if(Rect(0,.40f,.31f,.22f,.08f)) c=new Color(.55f,.50f,.36f);
                    if(Rect(0,.61f,.27f,.07f,.05f)) c=new Color(.87f,.78f,.51f);
                    for(int k=0;k<4;k++) if(Rect(0,-.47f+k*.13f,.17f,.025f,.02f)) c=new Color(.15f,.17f,.14f);
                }
                else if(id==1)
                {
                    if(Rect(0,0,.34f,.72f,.10f)) c=new Color(.17f,.18f,.17f);
                    if(Rect(0,.05f,.28f,.55f,.04f)) c=new Color(.30f,.43f,.43f);
                    if(Rect(0,.61f,.10f,.025f,.02f)) c=new Color(.57f,.56f,.47f);
                    if(Rect(0,-.62f,.055f,.035f,.02f)) c=new Color(.57f,.56f,.47f);
                }
                else if(id==2)
                {
                    if(Rect(0,0,.68f,.40f,.11f)) c=new Color(.30f,.18f,.11f);
                    if(Rect(.02f,.03f,.61f,.32f,.09f)) c=new Color(.43f,.27f,.17f);
                    if(Rect(.47f,0,.19f,.15f,.06f)) c=new Color(.27f,.16f,.10f);
                    if(Rect(.48f,0,.055f,.055f,.05f)) c=new Color(.72f,.59f,.33f);
                }
                else if(id==3)
                {
                    if(Rect(0,0,.70f,.49f,.04f)) c=new Color(.76f,.68f,.51f);
                    if(Rect(0,.06f,.59f,.35f,.02f)) c=new Color(.33f,.46f,.46f);
                    if(Rect(-.18f,-.10f,.39f,.15f,.04f)) c=new Color(.26f,.34f,.23f);
                    if(Rect(.29f,.20f,.10f,.10f,.09f)) c=new Color(.83f,.70f,.39f);
                }
                else if(id==4)
                {
                    if(Rect(0,0,.49f,.64f,.04f)) c=new Color(.75f,.66f,.48f);
                    for(int k=0;k<4;k++) if(Rect(-.03f,.32f-k*.19f,.34f,.025f,.01f)) c=new Color(.46f,.38f,.26f);
                    if(Rect(.30f,-.40f,.10f,.10f,.09f)) c=new Color(.51f,.20f,.12f);
                }
                else if(id==5)
                {
                    if(Rect(0,.60f,.25f,.13f,.09f)) c=new Color(.19f,.15f,.09f);
                    if(Rect(0,-.02f,.48f,.62f,.17f)) c=new Color(.31f,.36f,.20f);
                    if(Rect(0,.32f,.46f,.24f,.12f)) c=new Color(.39f,.42f,.24f);
                    if(Rect(0,-.31f,.35f,.24f,.10f)) c=new Color(.27f,.31f,.17f);
                    if(Rect(-.27f,.14f,.055f,.22f,.02f) || Rect(.27f,.14f,.055f,.22f,.02f))
                        c=new Color(.24f,.17f,.10f);
                    if(Rect(-.27f,.03f,.07f,.07f,.02f) || Rect(.27f,.03f,.07f,.07f,.02f))
                        c=new Color(.72f,.59f,.33f);
                }
                else
                {
                    if(Rect(0,0,.49f,.64f,.04f)) c=new Color(.30f,.25f,.16f);
                    if(Rect(0,.05f,.40f,.48f,.02f)) c=new Color(.39f,.43f,.25f);
                    for(int k=0;k<3;k++) if(Rect(-.03f,.30f-k*.20f,.28f,.025f,.01f)) c=new Color(.68f,.58f,.37f);
                }
                if(c.a>0) { float light=.92f+(1-x)*.06f;c.r*=light;c.g*=light;c.b*=light; }
                pixels[j*n+i]=c;
            }
            tex.SetPixels(pixels);tex.Apply();icons[id]=tex;
        }
        return icons;
    }
}
