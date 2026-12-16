using UnityEngine;
using System.Collections.Generic;

public partial class TulayGame
{
    Mesh hullMesh;
    void BuildGoldenBoat()
    {
        boat=new GameObject("Golden boat");
        boat.transform.position=new Vector3(300,0,28);
        var gold=world.Mat("boat gold",new Color(.67f,.40f,.10f));
        gold.SetFloat("_Glossiness",.52f);
        var wood=world.Mat("boat wood",new Color(.39f,.23f,.075f));
        var lamp=world.Mat("boat lamp",new Color(.85f,.55f,.15f));
        lamp.EnableKeyword("_EMISSION");lamp.SetColor("_EmissionColor",new Color(1.5f,.75f,.18f));
        var v=new List<Vector3>();var tris=new List<int>();
        const int stations=13,section=5;
        float Width(float t) => .06f+1.65f*Mathf.Pow(Mathf.Max(0,Mathf.Sin(t*Mathf.PI)),.72f);
        float Rim(float t) => .72f+1.05f*Mathf.Pow(Mathf.Abs(t*2-1),5);
        for(int i=0;i<stations;i++)
        {
            float t=(float)i/(stations-1),z=Mathf.Lerp(-6,6,t),w=Width(t),y=Rim(t);
            v.Add(new Vector3(-w,y,z));v.Add(new Vector3(-w*.72f,-.16f,z));
            v.Add(new Vector3(0,-.62f,z));v.Add(new Vector3(w*.72f,-.16f,z));
            v.Add(new Vector3(w,y,z));
            if(i==stations-1) continue;
            for(int j=0;j<section-1;j++)
            {
                int n=i*section+j;
                tris.Add(n);tris.Add(n+1);tris.Add(n+section);
                tris.Add(n+1);tris.Add(n+section+1);tris.Add(n+section);
            }
        }
        hullMesh=new Mesh {name="Pointed boat hull"};
        hullMesh.SetVertices(v);hullMesh.SetTriangles(tris,0);
        hullMesh.RecalculateNormals();hullMesh.RecalculateBounds();
        var hull=new GameObject("Gilded hull");hull.transform.SetParent(boat.transform,false);
        hull.AddComponent<MeshFilter>().sharedMesh=hullMesh;
        hull.AddComponent<MeshRenderer>().sharedMaterial=gold;
        void Part(Vector3 local,Vector3 size,Material mat,Quaternion rotation)
        {
            var obj=world.Shape(PrimitiveType.Cube,boat.transform.TransformPoint(local),size,mat);
            obj.transform.rotation=rotation;obj.transform.SetParent(boat.transform,true);
        }
        void Rail(Vector3 a,Vector3 b,float width,Material mat)
        {
            var d=b-a;
            Part((a+b)*.5f,new Vector3(width,d.magnitude,width),mat,Quaternion.FromToRotation(Vector3.up,d));
        }
        foreach(float side in new[]{-1f,1f})
            for(int i=0;i<stations-1;i++)
            {
                float a=(float)i/(stations-1),b=(float)(i+1)/(stations-1);
                Rail(new Vector3(side*Width(a),Rim(a),Mathf.Lerp(-6,6,a)),
                     new Vector3(side*Width(b),Rim(b),Mathf.Lerp(-6,6,b)),.13f,gold);
            }
        for(int i=0;i<22;i++)
        {
            float t=(i+.5f)/22,z=Mathf.Lerp(-6,6,t);
            Part(new Vector3(0,.28f,z),new Vector3(Width(t)*1.55f,.12f,.51f),wood,Quaternion.identity);
        }
        foreach(float z in new[]{-3.2f,0,3.2f})
        {
            Rail(new Vector3(-1.2f,.48f,z),new Vector3(1.2f,.48f,z),.14f,gold);
            Rail(new Vector3(0,.35f,z),new Vector3(0,2.2f,z),.085f,gold);
            Part(new Vector3(0,2.15f,z),new Vector3(.30f,.38f,.30f),lamp,Quaternion.identity);
            Part(new Vector3(0,2.38f,z),new Vector3(.40f,.08f,.40f),gold,Quaternion.identity);
        }
        var glow=new GameObject("Boat lantern").AddComponent<Light>();boatGlow=glow;
        glow.transform.SetParent(boat.transform,false);glow.transform.localPosition=new Vector3(0,2.3f,0);
        glow.type=LightType.Point;glow.color=new Color(1,.62f,.22f);
        glow.range=16;glow.intensity=3;glow.enabled=performance==null || !performance.LowPower;
    }
}
