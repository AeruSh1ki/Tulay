using UnityEngine;
using System.Collections.Generic;

public class TulayWorld : MonoBehaviour
{
    readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();
    System.Random rng = new System.Random(42);
    float R(float a, float b) { return a + (float)rng.NextDouble() * (b-a); }
    public Material Mat(string name, Color c)
    {
        if (materials.TryGetValue(name, out var m)) return m;
        var shader = Shader.Find("Standard") ?? Shader.Find("Unlit/Color");
        m = new Material(shader); m.color = c;
        var tex=new Texture2D(64,64,TextureFormat.RGBA32,true);
        var noise=new System.Random(name.GetHashCode());
        var pixels=new Color[64*64];
        for(int i=0;i<pixels.Length;i++)
        {
            float v=.83f+(float)noise.NextDouble()*.17f;
            pixels[i]=new Color(v,v,v,1);
        }
        tex.SetPixels(pixels);tex.Apply();tex.wrapMode=TextureWrapMode.Repeat;
        m.mainTexture=tex;
        materials[name] = m; return m;
    }
    Color Hex(string s) { ColorUtility.TryParseHtmlString("#"+s, out var c); return c; }
    Material M(string s) { return Mat(s, Hex(s)); }
    public GameObject Shape(PrimitiveType t, Vector3 p, Vector3 size, Material m, bool solid=false)
    {
        var o = GameObject.CreatePrimitive(t); o.transform.SetParent(transform);
        o.transform.position=p; o.transform.localScale=size;
        o.GetComponent<Renderer>().sharedMaterial=m;
        if (!solid) Destroy(o.GetComponent<Collider>());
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
        for(int i=0;i<34000;i++)
        {
            float x=R(-85,90),z=R(-55,85);
            if ((x>-34 && x<12 && z>-21 && z<13) || Mathf.Abs(z-49)<9 || Mathf.Abs(x-58)<7 || Mathf.Abs(x)<2 && z>6 && z<43) continue;
            float h=R(.22f,.48f); int n=verts.Count;
            verts.Add(new Vector3(x-.035f,0,z)); verts.Add(new Vector3(x+.035f,0,z)); verts.Add(new Vector3(x+.07f,h,z+.025f));
            tris.Add(n);tris.Add(n+1);tris.Add(n+2);
            Color c=Color.Lerp(Hex("394c26"),Hex("64733b"),(float)rng.NextDouble());
            colors.Add(c);colors.Add(c);colors.Add(c);
        }
        var mesh=new Mesh(); mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.SetVertices(verts);mesh.SetTriangles(tris,0);mesh.SetColors(colors);mesh.RecalculateNormals();
        var o=new GameObject("Rice plants");o.transform.SetParent(transform);
        o.AddComponent<MeshFilter>().sharedMesh=mesh;
        var mat=new Material(Shader.Find("Sprites/Default")); mat.color=Color.white; mat.SetFloat("_Cull",0);
        o.AddComponent<MeshRenderer>().sharedMaterial=mat;
    }
    public void Build()
    {
        Box(new Vector3(0,-.35f,10),new Vector3(450,.6f,330),"505d34",true);
        Box(new Vector3(0,-.015f,49),new Vector3(230,.09f,15),"45606a");
        Box(new Vector3(58,.03f,12),new Vector3(9,.12f,160),"79776d",true);
        Box(new Vector3(58,.19f,49),new Vector3(11,.35f,23),"77766d",true);
        for(int i=-5;i<=5;i++)
            Box(new Vector3(58+i*1.0f,.4f,49),new Vector3(.35f,.75f,22),"69695f");
        Box(new Vector3(0,.015f,23),new Vector3(3,.06f,35),"766345");
        House(Vector3.zero,"80735e",true,false);
        House(new Vector3(-25,0,-12),"76644e",false,true);
        House(new Vector3(-43,0,7),"6e604d",false,false);
        House(new Vector3(23,0,10),"716553",false,false);
        Box(new Vector3(0,.78f,1),new Vector3(4,.15f,1.6f),"6c4c32",true);
        Box(new Vector3(0,.87f,1),new Vector3(3.8f,.025f,1.5f),"526531");
        for(int i=0;i<12;i++)
            Shape(PrimitiveType.Sphere,new Vector3(R(-1.7f,1.7f),.98f,R(.4f,1.6f)),new Vector3(.22f,.13f,.23f),M("b49a64"));
        for(int i=0;i<23;i++) Palm(new Vector3(R(-90,90),0,R(67,105)));
        for(int i=0;i<9;i++) Palm(new Vector3(R(-65,-35),0,R(-40,35)));
        for(int i=0;i<22;i++)
        {
            float x=-200+i*19;
            var hill=Shape(PrimitiveType.Sphere,new Vector3(x,0,145+R(-8,8)),new Vector3(55,R(38,75),55),M("304335"));
            hill.name="Distant ridge";
        }
        for(int i=0;i<5;i++)
        {
            float z=-30+i*27;
            Box(new Vector3(64,4,z),new Vector3(.28f,8,.28f),"665c4d");
            if(i>0) Beam(new Vector3(64,7,z-27),new Vector3(64,7,z),.035f,"292824");
        }
        Rice();
    }
}
