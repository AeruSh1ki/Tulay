using UnityEngine;
using System.Collections.Generic;

public partial class TulayWorld : MonoBehaviour
{
    // Approximate positions from the marked satellite reference.
    public static readonly Vector3 BebeHome=new Vector3(27,0,-13);
    public static readonly Vector3 NetnetHome=new Vector3(15,0,7);
    public static readonly Vector3 GrandparentsHome=new Vector3(-46,0,11);
    public static readonly Vector3 CourtCenter=new Vector3(-20,0,0);
    public const float MapSpread=1.55f;
    // Elevations are in metres. Only horizontal coordinates use MapSpread.
    public const float HighwayHeight=4.2f;
    public static Vector3 MapPosition(Vector3 p) => new Vector3(p.x*MapSpread,p.y,p.z*MapSpread);
    public Material skyMaterial;
    readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();
    System.Random rng = new System.Random(42);
    float R(float a, float b) { return a + (float)rng.NextDouble() * (b-a); }
    public Material Mat(string name, Color c)
    {
        if (materials.TryGetValue(name, out var m)) return m;
        var shader = Shader.Find("Standard") ?? Shader.Find("Unlit/Color");
        m = new Material(shader); m.color = c; m.SetFloat("_Glossiness", .12f);
        ApplySurface(m,name);
        if(name=="505d34") m.mainTextureScale=new Vector2(100,70);
        else if(name=="77766d") m.mainTextureScale=new Vector2(3,24);
        else if(name=="45616a") m.mainTextureScale=new Vector2(28,3);
        else if(name=="86775e") m.mainTextureScale=new Vector2(35,5);
        else if(name=="536436" || name=="5c6c3c" || name=="505e32" || name=="626e40")
            m.mainTextureScale=new Vector2(5,5);
        else m.mainTextureScale=Vector2.one;
        materials[name] = m; return m;
    }
    Color Hex(string s) { ColorUtility.TryParseHtmlString("#"+s, out var c); return c; }
    Material M(string s) { return Mat(s, Hex(s)); }
    public GameObject Shape(PrimitiveType t, Vector3 p, Vector3 size, Material m, bool solid=false)
    {
        var o = GameObject.CreatePrimitive(t); o.transform.SetParent(transform);
        o.transform.position=p;
        // Runtime props use world dimensions even when the baked village is spread out.
        var scale=transform.lossyScale;
        o.transform.localScale=new Vector3(size.x/scale.x,size.y/scale.y,size.z/scale.z);
        o.GetComponent<Renderer>().sharedMaterial=m;
        if (!solid)
        {
            if (Application.isPlaying) Destroy(o.GetComponent<Collider>());
            else DestroyImmediate(o.GetComponent<Collider>());
        }
        return o;
    }
    public GameObject Box(Vector3 p, Vector3 size, string color, bool solid=false)
    { return Shape(PrimitiveType.Cube,p,size,M(color),solid); }
    void Beam(Vector3 a, Vector3 b, float width, string color)
    {
        var o=Box((a+b)/2,new Vector3(width,(b-a).magnitude,width),color);
        o.transform.rotation=Quaternion.FromToRotation(Vector3.up,b-a);
    }
    void House(Vector3 p, string wall, bool nice, bool room)
    {
        float x=p.x,y=p.y,z=p.z;
        Box(p+new Vector3(0,.08f,0),new Vector3(10,.16f,10),"85745c",true);
        Box(p+new Vector3(0,1.6f,4.8f),new Vector3(10,3.2f,.18f),wall,true);
        Box(p+new Vector3(-4.9f,1.6f,0),new Vector3(.18f,3.2f,9.6f),wall,true);
        Box(p+new Vector3(4.9f,1.6f,0),new Vector3(.18f,3.2f,9.6f),wall,true);
        for(int i=-1;i<=1;i+=2)
            Box(p+new Vector3(i*4.6f,1.6f,-4.7f),new Vector3(.35f,3.2f,.35f),"695441",true);
        for(int i=-1;i<=1;i+=2)
        {
            var roof=Box(p+new Vector3(i*2.7f,3.9f,0),new Vector3(6.2f,.16f,11.2f),nice?"76665b":"675648");
            roof.transform.rotation=Quaternion.Euler(0,0,-i*16);
        }
        for(int i=-2;i<=2;i++)
        {
            Box(p+new Vector3(i*1.8f,1.8f,4.68f),new Vector3(1.1f,1.15f,.04f),"3d463f");
            Box(p+new Vector3(i*1.8f,1.8f,4.63f),new Vector3(.06f,1.2f,.06f),"a38b64");
        }
        if(room)
        {
            Box(p+new Vector3(-2,.38f,1),new Vector3(2.3f,.55f,3.1f),"574436",true);
            Box(p+new Vector3(-2,.72f,1),new Vector3(2.2f,.28f,3),"8e8572",true);
            Box(p+new Vector3(-2,.94f,2),new Vector3(1.6f,.22f,.8f),"b0a48a");
        }
    }
    public GameObject Person(Vector3 p, string shirt, bool seated=false)
    {
        var root=new GameObject("Person"); root.transform.position=p;
        void Part(PrimitiveType type, Vector3 at, Vector3 sz,string col)
        {
            var o=Shape(type,p+at,sz,M(col)); o.transform.SetParent(root.transform);
        }
        float h=seated?-.38f:0;
        Part(PrimitiveType.Capsule,new Vector3(0,1.15f+h,0),new Vector3(.48f,.48f,.36f),shirt);
        Part(PrimitiveType.Sphere,new Vector3(0,1.72f+h,0),new Vector3(.31f,.37f,.31f),"98633e");
        Part(PrimitiveType.Sphere,new Vector3(0,1.86f+h,.025f),new Vector3(.32f,.19f,.32f),"24211e");
        for(int i=-1;i<=1;i+=2)
        {
            Part(PrimitiveType.Capsule,new Vector3(i*.29f,1.12f+h,0),new Vector3(.13f,.35f,.13f),"98633e");
            Part(PrimitiveType.Capsule,new Vector3(i*.13f,.49f+h/2,0),new Vector3(.18f,.48f,.18f),"343b42");
        }
        return root;
    }
    void Palm(Vector3 p)
    {
        float height=R(5,9);
        Beam(p,p+new Vector3(.4f,height,0),.23f,"68523a");
        for(int j=0;j<7;j++)
        {
            float a=j*360/7f;
            var leaf=Shape(PrimitiveType.Sphere,p+new Vector3(Mathf.Cos(a*Mathf.Deg2Rad)*1.1f+.4f,height-.25f,Mathf.Sin(a*Mathf.Deg2Rad)*1.1f),
                new Vector3(.65f,.22f,3.2f),M(j%2==0?"486333":"526b37"));
            leaf.transform.rotation=Quaternion.Euler(15,90-a,0);
        }
    }
    void Rice()
    {
        var verts=new List<Vector3>(); var tris=new List<int>(); var colors=new List<Color>();
        for(int ix=0;ix<330;ix++)
        for(int iz=0;iz<220;iz++)
        {
            float x=-91+ix*.42f+R(-.06f,.06f),z=-50+iz*.42f+R(-.06f,.06f);
            if (z>-34 || Mathf.Abs(x-58)<7 ||
                (x>28 && z<33 && z>12) || (x> -53 && x< -34 && z>0 && z<36) ||
                (x> -32 && x< -15 && z>11 && z<30) ||
                DistanceToPath(x,z,0,23,53,37)<1.6f || DistanceToPath(x,z,0,5,0,23)<1.6f) continue;
            int fieldIndex=Mathf.Clamp(Mathf.RoundToInt((x+90)/22),0,6);
            if(fieldIndex%4<2) continue;
            float h=R(.26f,.48f);
            Color c=Color.Lerp(Hex("43582a"),Hex("718344"),(float)rng.NextDouble());
            for(int blade=0;blade<3;blade++)
            {
                float a=blade*2.094f+R(-.3f,.3f);
                float dx=Mathf.Cos(a)*.105f,dz=Mathf.Sin(a)*.105f;
                int n=verts.Count;
                verts.Add(new Vector3(x-.04f,0,z));verts.Add(new Vector3(x+.04f,0,z));
                verts.Add(new Vector3(x+dx,h,z+dz));
                tris.Add(n);tris.Add(n+1);tris.Add(n+2);
                colors.Add(c);colors.Add(c);colors.Add(c);
            }
        }
        var mesh=new Mesh(); mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.SetVertices(verts);mesh.SetTriangles(tris,0);mesh.SetColors(colors);mesh.RecalculateNormals();
        var o=new GameObject("Rice plants");o.transform.SetParent(transform);
        o.AddComponent<MeshFilter>().sharedMesh=mesh;
        var mat=new Material(Shader.Find("Sprites/Default")); mat.color=Color.white; mat.SetFloat("_Cull",0);
        o.AddComponent<MeshRenderer>().sharedMaterial=mat;
    }
    float DistanceToPath(float x,float z,float ax,float az,float bx,float bz)
    {
        var a=new Vector2(ax,az);var b=new Vector2(bx,bz);var p=new Vector2(x,z);
        float t=Mathf.Clamp01(Vector2.Dot(p-a,b-a)/(b-a).sqrMagnitude);
        return Vector2.Distance(p,Vector2.Lerp(a,b,t));
    }
}
