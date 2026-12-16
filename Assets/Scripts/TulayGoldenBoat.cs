using UnityEngine;

public partial class TulayGame
{
    Transform ripples;

    void BuildGoldenBoat()
    {
        var hull=new TulayDetailMesh();
        const int segments=24;
        Vector3 Edge(int i,int s,float layer)
        {
            float t=(float)i/segments;
            float width=.023f+1.65f*Mathf.Pow(Mathf.Max(0,Mathf.Sin(t*Mathf.PI)),.72f);
            float rim=.72f+1.05f*Mathf.Pow(Mathf.Abs(t*2-1),5);
            return new Vector3(s*width*Mathf.Lerp(.52f,1,layer),Mathf.Lerp(-.39f,rim,layer),t*12-6);
        }
        int[] gold={0x6d3714,0xaa5215,0xdf8021,0x8e4717,0xd47a16,0xe69b32};
        for(int i=0;i<segments;i++)
        {
            for(int s=-1;s<=1;s+=2)
            {
                // Overlapping strakes and an inlaid rail follow the curve to the prow.
                for(int k=0;k<gold.Length;k++)
                {
                    float u=(float)k/gold.Length,v=(float)(k+1)/gold.Length;
                    var a=Edge(i,s,u); var b=Edge(i+1,s,u);
                    var c=Edge(i+1,s,v); var d=Edge(i,s,v);
                    hull.Panel(a,b,c,d,gold[k],(byte)(95+i%4*9));
                }
                hull.Beam(Edge(i,s,1),Edge(i+1,s,1),.105f,0xffc45a,196);
                hull.Beam(Edge(i,s,.61f),Edge(i+1,s,.61f),.043f,0xffcc62,188);
                var stud=Edge(i,s,.79f);
                hull.Round(stud.x,stud.y,stud.z,.055f,.066f,.063f,0xffdb74,-1,6,208);
            }
            if(i>1 && i<segments-2)
            {
                float width=Mathf.Min(Edge(i,1,.35f).x,Edge(i+1,1,.35f).x);
                hull.Box(0,.25f,i*.5f-5.75f,2*width,.085f,.475f,0x7d461b,0,118);
            }
        }

        var reflection=new TulayDetailMesh();
        foreach(float z in new[]{-3,0,3})
        {
            hull.Box(0,.52f,z,2.08f,.12f,.36f,0xc17a29,0,148);
            hull.Box(0,1.23f,z,.065f,1.76f,.065f,0x945128,0,154);
            hull.Round(0,2.17f,z,.19f,.234f,.19f,0xffe899,1,8,255);
            hull.Round(0,2.45f,z,.27f,.105f,.27f,0xdc8731,.16f,8,194);
            hull.Round(0,1.93f,z,.235f,.036f,.235f,0xb06221,1,8,164);
            for(int k=0;k<8;k++)
            {
                float a=k*Mathf.PI/4;
                hull.Box(.185f*Mathf.Cos(a),2.18f,z+.185f*Mathf.Sin(a),.022f,.5f,.022f,0x90522c,0,124);
            }
            // Broken reflections point toward the low camera. Keep them at water level.
            for(int k=0;k<23;k++)
            {
                float t=k/22f;
                float x=1.51f+t*3.94f+.13f*Mathf.Sin(k*7+z);
                reflection.Box(x,-.084f+.006f*Mathf.Cos(k),z-1.92f-5.62f*t,
                    .15f+.48f*Mathf.Abs(Mathf.Sin(2.15f*k)),.008f,.034f+.065f*t,
                    k%2==0?0xf39d34:0xd27c26, -25, (byte)(176-137*t));
            }
        }
        boat=hull.Build(transform,"Bangkang ginto",new Vector3(300,0,28),wardrobe.Paint).gameObject;
        ripples=reflection.Build(transform,"Kislap sa ilog",boat.transform.position,wardrobe.Paint);
        var glow=new GameObject("Boat lantern").AddComponent<Light>();
        boatGlow=glow;
        glow.transform.SetParent(boat.transform,false);
        glow.transform.localPosition=new Vector3(0,2.3f,0);
        glow.type=LightType.Point;
        glow.color=new Color(1,.62f,.22f);
        glow.range=14;
        glow.intensity=2;
        glow.enabled=!performance.LowPower;
    }

    void Drift()
    {
        float t=Time.time;
        boat.transform.localPosition=new Vector3(300,.037f*Mathf.Sin(1.9f*t),28);
        boat.transform.localRotation=Quaternion.Euler(.61f*Mathf.Sin(t),0,1.56f*Mathf.Sin(t*1.8f));
        ripples.localPosition=new Vector3(300+.055f*Mathf.Sin(t*2.36f),0,28+.11f*Mathf.Sin(t*3.6f));
    }
}
