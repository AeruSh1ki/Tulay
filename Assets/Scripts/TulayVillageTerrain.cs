using UnityEngine;
using System.Collections.Generic;

public partial class TulayWorld
{
    void VillageTerrain()
    {
        var homes=VillageLots(true);
        homes.Add(BebeHome);homes.Add(NetnetHome);homes.Add(GrandparentsHome);
        const int nx=140,nz=70;
        var v=new List<Vector3>();var uv=new List<Vector2>();var t=new List<int>();
        for(int j=0;j<=nz;j++) for(int i=0;i<=nx;i++)
        {
            float x=-90+i, z=-39+j;
            float mask=Mathf.Clamp01(Mathf.Min(Mathf.Min(i,nx-i),Mathf.Min(j,nz-j))/5f);
            // Keep entrances, building pads and paths level.
            foreach(var p in homes)
            {
                bool large=p==BebeHome || p==NetnetHome || p==GrandparentsHome;
                float edge=Mathf.Max(Mathf.Abs(x-p.x)-(large?5.7f:3.8f),
                    Mathf.Abs(z-p.z)-(large?5.7f:4.5f));
                mask=Mathf.Min(mask,Mathf.SmoothStep(0,1,Mathf.Clamp01(edge/3)));
            }
            float courtEdge=Mathf.Max(Mathf.Abs(x-CourtCenter.x)-5,Mathf.Abs(z-CourtCenter.z)-7);
            mask=Mathf.Min(mask,Mathf.SmoothStep(0,1,Mathf.Clamp01(courtEdge/3)));
            mask*=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(26,29,z));
            mask=Mathf.Min(mask,Mathf.SmoothStep(0,1,Mathf.InverseLerp(3.1f,6.2f,RoadDistance(x,z))));
            if(Mathf.Abs(x-35)<2.8f || (z>0 && Mathf.Abs(x-21.5f)<2.8f)) mask=0;
            for(int dx=-2;dx<=2;dx++) for(int dz=-2;dz<=2;dz++)
                if(villageLaneCells.Contains(new Vector2Int(Mathf.RoundToInt(x)+dx,Mathf.RoundToInt(z)+dz)))
                    mask=0;
            float noise= Mathf.PerlinNoise(x*.045f+12,z*.045f+8)*.72f+
                Mathf.PerlinNoise(x*.11f+5,z*.11f+9)*.28f;
            float h=-.16f+mask*Mathf.Pow(noise,1.45f)*1.7f;
            v.Add(new Vector3(x,h,z));uv.Add(new Vector2(x/4f,z/4f));
            if(i<nx && j<nz)
            {
                int n=j*(nx+1)+i;
                t.Add(n);t.Add(n+nx+1);t.Add(n+1);
                t.Add(n+1);t.Add(n+nx+1);t.Add(n+nx+2);
            }
        }
        var mesh=new Mesh {name="Village ground contours"};
        mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.SetTriangles(t,0);
        mesh.RecalculateNormals();mesh.RecalculateBounds();
        var obj=new GameObject("Rolling village ground");obj.transform.SetParent(transform,false);
        obj.AddComponent<MeshFilter>().sharedMesh=mesh;
        obj.AddComponent<MeshRenderer>().sharedMaterial=Mat("637443",Hex("505d34"));
        obj.AddComponent<MeshCollider>().sharedMesh=mesh;
    }

    void BasketballCourt()
    {
        var p=CourtCenter;
        var v=new List<Vector3>();var uv=new List<Vector2>();var tris=new List<int>();
        const int sides=48,rings=5;
        v.Add(p+new Vector3(0,.015f,0));uv.Add(new Vector2(.5f,.5f));
        for(int k=1;k<=rings;k++) for(int j=0;j<sides;j++)
        {
            float a=j*2*Mathf.PI/sides, s=(float)k/rings;
            float cx=Mathf.Cos(a),cz=Mathf.Sin(a);
            float x=Mathf.Sign(cx)*Mathf.Pow(Mathf.Abs(cx),.45f)*4.2f*s;
            float z=Mathf.Sign(cz)*Mathf.Pow(Mathf.Abs(cz),.45f)*5.7f*s;
            float y=k==rings?-.16f:.015f;
            v.Add(p+new Vector3(x,y,z));uv.Add(new Vector2(x/3f,z/3f));
        }
        for(int j=0;j<sides;j++)
        {
            int next=(j+1)%sides;
            tris.Add(0);tris.Add(1+next);tris.Add(1+j);
            for(int k=0;k<rings-1;k++)
            {
                int a=1+k*sides+j,b=1+k*sides+next,c=a+sides,d=b+sides;
                tris.Add(a);tris.Add(b);tris.Add(c);tris.Add(b);tris.Add(d);tris.Add(c);
            }
        }
        var floor=new Mesh {name="Packed dirt court"};
        floor.SetVertices(v);floor.SetUVs(0,uv);floor.SetTriangles(tris,0);floor.RecalculateNormals();
        var obj=new GameObject("Dirt basketball court");obj.transform.SetParent(transform,false);
        obj.AddComponent<MeshFilter>().sharedMesh=floor;obj.AddComponent<MeshRenderer>().sharedMaterial=M("8c7350");
        obj.AddComponent<MeshCollider>().sharedMesh=floor;
        for(int i=0;i<95;i++)
        {
            float a=R(0,Mathf.PI*2);
            var stone=p+new Vector3(Mathf.Cos(a)*R(4.3f,5.1f),-.13f,Mathf.Sin(a)*R(5.7f,6.6f));
            RiverStone(stone,R(.035f,.12f),Hex(i%2==0?"887354":"a18b69"));
        }

        var post=p+new Vector3(0,0,4.8f);
        Box(post+Vector3.up*1.8f,new Vector3(.25f,3.8f,.25f),"65503b",true).name="Wooden basketball post";
        Beam(post+new Vector3(0,2.1f,0),post+new Vector3(0,2.9f,-.65f),.12f,"695640");
        for(int j=0;j<4;j++)
            Box(p+new Vector3(0,2.65f+j*.25f,4.12f),new Vector3(1.55f,.235f,.10f),"80694b",true);
        Box(p+new Vector3(0,2.62f,3.97f),new Vector3(.25f,.18f,.35f),"765440");
        var rv=new List<Vector3>();var rt=new List<int>();
        Vector3 center=p+new Vector3(0,2.62f,3.62f);
        const int around=24,tube=6;
        for(int i=0;i<around;i++) for(int j=0;j<tube;j++)
        {
            float a=i*2*Mathf.PI/around,b=j*2*Mathf.PI/tube;
            float r=.23f+.025f*Mathf.Cos(b);
            rv.Add(center+new Vector3(Mathf.Cos(a)*r,.025f*Mathf.Sin(b),Mathf.Sin(a)*r));
            int n=i*tube+j,m=i*tube+(j+1)%tube, q=((i+1)%around)*tube+j,s=((i+1)%around)*tube+(j+1)%tube;
            rt.Add(n);rt.Add(m);rt.Add(q);rt.Add(m);rt.Add(s);rt.Add(q);
        }
        var rim=new Mesh {name="Basketball rim"};rim.SetVertices(rv);rim.SetTriangles(rt,0);rim.RecalculateNormals();
        var ring=new GameObject("Steel basketball ring");ring.transform.SetParent(transform,false);
        ring.AddComponent<MeshFilter>().sharedMesh=rim;ring.AddComponent<MeshRenderer>().sharedMaterial=M("a45b32");
    }
}
