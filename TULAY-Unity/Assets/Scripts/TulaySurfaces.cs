using UnityEngine;
using System.Collections.Generic;

public partial class TulayWorld
{
    readonly Dictionary<string,Texture2D[]> surfaces=new Dictionary<string,Texture2D[]>();

    string SurfaceKind(string name)
    {
        switch(name)
        {
            case "77766d": case "686b61": case "77786a": case "77776d":
            case "858479": case "66675f": case "6e6656":
            case "827c6d": case "777a7b":
                return "concrete";
            case "78685b": case "665344": case "725746": case "77523d":
            case "6d5746": case "6b594a": case "675648": case "76665b":
            case "765943": case "765440": case "80634a": case "695747":
            case "706353": case "856f5a": case "74604b": case "5e5146":
            case "694c3b": case "806049": case "5f5145": case "695443":
            case "666a70":
                return "roof";
            case "65503b": case "63523d": case "62503c": case "8d7656":
            case "80694b": case "695640": case "705a3e": case "77553b":
            case "684a34": case "6c4c32": case "695441": case "68523a":
            case "bd995e": case "76644e":
            case "756349": case "927d59": case "ac8954": case "b19a71":
            case "68563f": case "877657": case "786957": case "91806a":
                return "wood";
            case "505d34": case "536436": case "5c6c3c": case "505e32":
            case "626e40": case "526531": case "344738": case "637443":
                return "grass";
            case "766345": case "75664f": case "746341": case "80705b":
            case "86775e": case "746343": case "6e603f": case "8c7350": case "6c593f":
                return "earth";
            case "45616a": case "607579": return "water";
            case "a58b58": case "90794e": case "987f4e": case "ad9563": return "thatch";
            case "aa925f": case "967e52": case "b09a68": case "88734e": return "bamboo";
            default: return "plaster";
        }
    }

    // Periodic value noise keeps the procedural maps seamless when tiled.
    float SurfaceNoise(int x,int y,int cells)
    {
        float fx=x/256f*cells, fy=y/256f*cells;
        int ix=Mathf.FloorToInt(fx), iy=Mathf.FloorToInt(fy);
        float u=fx-ix,v=fy-iy;
        u=u*u*(3-2*u);v=v*v*(3-2*v);
        float H(int a,int b)
        {
            unchecked
            {
                uint n=(uint)((a%cells+cells)%cells)*374761393u+(uint)((b%cells+cells)%cells)*668265263u;
                n=(n^(n>>13))*1274126177u;
                return ((n^(n>>16))&65535)/65535f;
            }
        }
        return Mathf.Lerp(Mathf.Lerp(H(ix,iy),H(ix+1,iy),u),
            Mathf.Lerp(H(ix,iy+1),H(ix+1,iy+1),u),v);
    }

    Texture2D[] MakeSurface(string kind)
    {
        const int size=256;
        var height=new float[size*size];
        var color=new Color[size*size];
        var random=new System.Random(921);
        for(int y=0;y<size;y++) for(int x=0;x<size;x++)
        {
            float broad=SurfaceNoise(x,y,4), mid=SurfaceNoise(x,y,19);
            float grain=(float)random.NextDouble(), h=0, value=0;
            float r=1,g=1,b=1;
            switch(kind)
            {
                case "wood":
                    float grainLine=Mathf.Sin((y/256f*17+SurfaceNoise(x,y,7)*.8f)*Mathf.PI*2);
                    h=.35f*broad+.22f*mid+.22f*grainLine+.12f*grain;
                    value=.65f+.19f*broad+.05f*grainLine+.08f*grain;
                    break;
                case "roof":
                    float streak=SurfaceNoise(x,(y*5)%256,13);
                    float rust=Mathf.Clamp01((broad*.65f+streak*.35f-.51f)*4);
                    h=mid*.22f+grain*.20f+rust*.35f;
                    value=.78f+.16f*grain-.22f*rust;
                    r=1;g=1-.25f*rust;b=1-.42f*rust;
                    break;
                case "concrete":
                    float crack=Mathf.Clamp01(1-Mathf.Abs(broad-.48f)*65)*Mathf.Clamp01((mid-.36f)*4);
                    h=.4f*mid+.3f*grain-.55f*crack;
                    value=.64f+.19f*broad+.17f*grain-.22f*crack;
                    break;
                case "grass":
                    h=.26f*broad+.35f*mid+.39f*grain;
                    value=.53f+.25f*broad+.18f*grain;
                    r=.90f+.10f*mid; g=.93f+.07f*broad; b=.70f+.26f*mid;
                    break;
                case "earth":
                    h=.45f*mid+.55f*grain;
                    value=.59f+.22f*broad+.22f*grain;
                    break;
                case "water":
                    h=.6f*SurfaceNoise(x,(y*4)%256,12)+.4f*mid;
                    value=.73f+.22f*h;
                    break;
                case "bamboo":
                    float weaveX=Mathf.Sin(x/256f*Mathf.PI*2*24);
                    float weaveY=Mathf.Sin(y/256f*Mathf.PI*2*24);
                    h=.45f+weaveX*weaveY*.28f+grain*.12f;
                    value=.72f+weaveX*weaveY*.12f+grain*.12f;
                    break;
                case "thatch":
                    float straw=SurfaceNoise(x,(y*8)%256,27);
                    float strand=Mathf.Sin((x/256f*85+mid*.4f)*Mathf.PI*2);
                    h=.5f*straw+.25f*strand+.2f*grain;
                    value=.61f+.22f*straw+.08f*strand+.08f*grain;
                    break;
                default:
                    h=.45f*mid+.3f*grain+.25f*broad;
                    value=.69f+.20f*broad+.10f*grain;
                    break;
            }
            int i=y*size+x;
            height[i]=h; color[i]=new Color(value*r,value*g,value*b,1);
        }
        var normals=new Color[size*size];
        for(int y=0;y<size;y++) for(int x=0;x<size;x++)
        {
            float dx=height[y*size+(x+1)%size]-height[y*size+(x+size-1)%size];
            float dy=height[((y+1)%size)*size+x]-height[((y+size-1)%size)*size+x];
            var n=new Vector3(-dx*1.4f,-dy*1.4f,1).normalized;
            float nx=n.x*.5f+.5f,ny=n.y*.5f+.5f;
            normals[y*size+x]=new Color(nx,ny,1,nx);
        }
        var albedo=new Texture2D(size,size,TextureFormat.RGBA32,true) {name=kind+" color",wrapMode=TextureWrapMode.Repeat};
        albedo.SetPixels(color);albedo.Apply(true,false);
        var normal=new Texture2D(size,size,TextureFormat.RGBA32,true,true) {name=kind+" normal",wrapMode=TextureWrapMode.Repeat};
        normal.SetPixels(normals);normal.Apply(true,false);
        return new[]{albedo,normal};
    }

    void ApplySurface(Material material,string name)
    {
        string kind=SurfaceKind(name);
        if(!surfaces.TryGetValue(kind,out var maps)) surfaces[kind]=maps=MakeSurface(kind);
        material.mainTexture=maps[0];
        if(material.HasProperty("_BumpMap"))
        {
            material.SetTexture("_BumpMap",maps[1]);
            material.SetFloat("_BumpScale",kind=="earth" ? .4f : kind=="concrete" || kind=="wood" ? .7f : 1f);
            material.EnableKeyword("_NORMALMAP");
        }
    }
}
