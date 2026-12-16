using UnityEngine;

// Mark's canvas backpack, built in character-local coordinates.
public static class TulayBackpack
{
    static Mesh rounded;
    static Material canvas,trim,metal;
    static Material Paint(Color c)
    {
        var m=new Material(Shader.Find("Standard"));
        m.color=c;m.SetFloat("_Glossiness",.12f);return m;
    }
    static void Initialize()
    {
        if(rounded!=null) return;
        canvas=Paint(new Color(.25f,.29f,.17f));
        trim=Paint(new Color(.16f,.12f,.08f));
        metal=Paint(new Color(.57f,.49f,.29f));
        var vertices=new System.Collections.Generic.List<Vector3>();
        var triangles=new System.Collections.Generic.List<int>();
        float[] heights={-.5f,-.43f,-.25f,.25f,.43f,.5f};
        float[] widths={.72f,.94f,1,1,.94f,.72f};
        const int sides=16;
        for(int j=0;j<heights.Length;j++)
            for(int i=0;i<sides;i++)
            {
                float a=i*2*Mathf.PI/sides;
                float x=Mathf.Cos(a),z=Mathf.Sin(a);
                vertices.Add(new Vector3(Mathf.Sign(x)*Mathf.Pow(Mathf.Abs(x),.42f)*widths[j]*.5f,
                    heights[j],Mathf.Sign(z)*Mathf.Pow(Mathf.Abs(z),.42f)*widths[j]*.5f));
                if(j==heights.Length-1) continue;
                int n=j*sides+i,k=j*sides+(i+1)%sides;
                triangles.Add(n);triangles.Add(n+sides);triangles.Add(k);
                triangles.Add(k);triangles.Add(n+sides);triangles.Add(k+sides);
            }
        for(int i=1;i<sides-1;i++)
        {
            int top=(heights.Length-1)*sides;
            triangles.Add(0);triangles.Add(i);triangles.Add(i+1);
            triangles.Add(top);triangles.Add(top+i+1);triangles.Add(top+i);
        }
        rounded=new Mesh {name="Canvas pack"};
        rounded.SetVertices(vertices);rounded.SetTriangles(triangles,0);
        rounded.RecalculateNormals();rounded.RecalculateBounds();
    }
    static void Piece(Transform parent,Vector3 p,Vector3 size,Material material,Quaternion rotation)
    {
        var obj=new GameObject("Pack detail");
        obj.transform.SetParent(parent,false);obj.transform.localPosition=p;
        obj.transform.localRotation=rotation;obj.transform.localScale=size;
        obj.AddComponent<MeshFilter>().sharedMesh=rounded;
        obj.AddComponent<MeshRenderer>().sharedMaterial=material;
    }
    public static void Attach(Transform character)
    {
        Initialize();
        var root=new GameObject("Mark's canvas backpack").transform;
        root.SetParent(character,false);
        Piece(root,new Vector3(0,1.16f,-.17f),new Vector3(.34f,.43f,.18f),canvas,Quaternion.identity);
        Piece(root,new Vector3(0,1.31f,-.24f),new Vector3(.33f,.16f,.10f),canvas,Quaternion.identity);
        Piece(root,new Vector3(0,1.08f,-.265f),new Vector3(.25f,.19f,.09f),canvas,Quaternion.identity);
        foreach(float x in new[]{-.11f,.11f})
        {
            Piece(root,new Vector3(x,1.27f,-.295f),new Vector3(.035f,.15f,.022f),trim,Quaternion.identity);
            Piece(root,new Vector3(x,1.22f,-.31f),new Vector3(.05f,.045f,.025f),metal,Quaternion.identity);
            Piece(root,new Vector3(x,1.38f,-.015f),new Vector3(.045f,.035f,.30f),trim,Quaternion.identity);
            Piece(root,new Vector3(x,1.23f,.105f),new Vector3(.044f,.30f,.028f),trim,Quaternion.Euler(-8,0,0));
        }
    }
}
