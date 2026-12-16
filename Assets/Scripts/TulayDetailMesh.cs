using System.Collections.Generic;
using UnityEngine;

// Batch all the small pieces belonging to a location (or a single moving bone).
// Dimensions are in metres. The colour's alpha channel stores the self-lit fraction.
internal sealed class TulayDetailMesh
{
    readonly List<Vector3> vertices = new();
    readonly List<int> indices = new();
    readonly List<Color32> colors = new();
    List<Vector2> uv;

    static Color32 Paint(int rgb, byte glow) =>
        new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, glow);

    void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color32 color)
    {
        int i = vertices.Count;
        vertices.Add(a); vertices.Add(b); vertices.Add(c); vertices.Add(d);
        for (int j = 0; j < 4; j++) colors.Add(color);
        indices.Add(i); indices.Add(i+1); indices.Add(i+2);
        indices.Add(i); indices.Add(i+2); indices.Add(i+3);
    }

    public void Panel(Vector3 a, Vector3 b, Vector3 c, Vector3 d, int rgb, byte glow) =>
        Quad(a,b,c,d,Paint(rgb,glow));

    public void Triangle(Vector3 a, Vector3 b, Vector3 c, int rgb)
    {
        int i = vertices.Count;
        vertices.Add(a); vertices.Add(b); vertices.Add(c);
        for (int j = 0; j < 3; j++) { colors.Add(Paint(rgb, 0)); indices.Add(i+j); }
    }

    public void Box(float x, float y, float z, float w, float h, float d, int rgb,
                    float yaw = 0, byte glow = 0) =>
        Box(new Vector3(x,y,z), new Vector3(w,h,d), Quaternion.Euler(0,yaw,0), rgb, glow);

    public void Beam(Vector3 a, Vector3 b, float width, int rgb, byte glow = 0) =>
        Box((a+b)*.5f, new Vector3(width,(b-a).magnitude,width),
            Quaternion.FromToRotation(Vector3.up,b-a), rgb, glow);

    public void Box(Vector3 p, Vector3 size, Quaternion rotation, int rgb, byte glow = 0)
    {
        Vector3 r = rotation * Vector3.right * (.5f*size.x);
        Vector3 t = rotation * Vector3.up * (.5f*size.y);
        Vector3 f = rotation * Vector3.forward * (.5f*size.z);
        var col = Paint(rgb, glow);
        Quad(p-r-t+f,p+r-t+f,p+r+t+f,p-r+t+f,col);
        Quad(p-r-t-f,p-r+t-f,p+r+t-f,p+r-t-f,col);
        Quad(p+r-t-f,p+r+t-f,p+r+t+f,p+r-t+f,col);
        Quad(p-r-t-f,p-r-t+f,p-r+t+f,p-r+t-f,col);
        Quad(p-r+t-f,p-r+t+f,p+r+t+f,p+r+t-f,col);
        Quad(p-r-t-f,p+r-t-f,p+r-t+f,p-r-t+f,col);
    }

    // A tapered cylinder or a rounded, faceted ellipsoid.
    public void Round(float x, float y, float z, float rx, float ry, float rz, int rgb,
                      float top = -1, int sides = 10, byte glow = 0, float yaw = 0)
    {
        var col = Paint(rgb,glow);
        var rot = Quaternion.Euler(0,yaw,0);
        int rings = top < 0 ? 4 : 1;
        var origin = new Vector3(x,y,z);
        Vector3 At(int i,int ring)
        {
            float a = i * (2*Mathf.PI/sides);
            float b = (float)ring/rings;
            float radius = top < 0 ? Mathf.Sin(b*Mathf.PI) : Mathf.Lerp(1,top,b);
            float height = top < 0 ? -Mathf.Cos(b*Mathf.PI) : 2*b-1;
            return origin + rot * new Vector3(rx*radius*Mathf.Cos(a),ry*height,rz*radius*Mathf.Sin(a));
        }
        for (int i=0; i<sides; i++)
        {
            for (int k=0; k<rings; k++)
                Quad(At(i,k),At(i,k+1),At(i+1,k+1),At(i+1,k),col);
            if (top < 0) continue;
            Quad(origin-Vector3.up*ry,At(i,0),At(i+1,0),origin-Vector3.up*ry,col);
            Quad(origin+Vector3.up*ry,At(i+1,1),At(i,1),origin+Vector3.up*ry,col);
        }
    }

    // Connected, smooth surfaces such as the hull, fabric and sculpted face.
    // Only meshes that need a grid allocate a UV channel.
    public void Grid(int columns,int rows,System.Func<float,float,(Vector3 point,Color32 color)> sample)
    {
        uv ??= new List<Vector2>();
        while (uv.Count<vertices.Count) uv.Add(Vector2.zero);
        int stride=columns+1;
        for(int y=0;y<=rows;y++)
        for(int x=0;x<=columns;x++)
        {
            float u=(float)x/columns, v=(float)y/rows;
            var vertex=sample(u,v);
            int i=vertices.Count;
            vertices.Add(vertex.point);
            colors.Add(vertex.color);
            uv.Add(new Vector2(u,v));
            if(x==0 || y==0) continue;
            indices.Add(i-stride-1); indices.Add(i-stride); indices.Add(i);
            indices.Add(i-stride-1); indices.Add(i); indices.Add(i-1);
        }
    }

    public Transform Build(Transform parent, string name, Vector3 offset, Material material)
    {
        var mesh = new Mesh { name = name };
        if(vertices.Count>ushort.MaxValue) mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.SetVertices(vertices); mesh.SetColors(colors); mesh.SetTriangles(indices,0);
        if(uv!=null)
        {
            while(uv.Count<vertices.Count) uv.Add(Vector2.zero);
            mesh.SetUVs(0,uv);
        }
        mesh.RecalculateNormals();
        mesh.UploadMeshData(true);
        var obj = new GameObject(name);
        obj.transform.SetParent(parent,false);
        obj.transform.localPosition = offset;
        obj.AddComponent<MeshFilter>().sharedMesh = mesh;
        obj.AddComponent<MeshRenderer>().sharedMaterial = material;
        obj.AddComponent<TulayOwnedMesh>().Mesh = mesh;
        return obj.transform;
    }
}

internal sealed class TulayOwnedMesh : MonoBehaviour
{
    public Mesh Mesh;
    void OnDestroy() { if (Mesh != null) Destroy(Mesh); }
}
