using UnityEngine;
using System.Collections.Generic;

// A compact, fictionalized layout based on the supplied Spillway map.
public partial class TulayWorld
{
    void Group(string label, System.Action build)
    {
        int first=transform.childCount;
        build();
        var group=new GameObject(label);
        group.transform.SetParent(transform,false);
        while(transform.childCount > first+1)
            transform.GetChild(first).SetParent(group.transform,true);
    }

    void Cottage(Vector3 p, string wall, string roofColor, bool plaster)
    {
        void B(Vector3 v, Vector3 s, string c, bool solid=false) { Box(p+v,s,c,solid); }
        B(new Vector3(0,.08f,0),new Vector3(10,.16f,10),"80705b",true);
        B(new Vector3(0,1.65f,4.8f),new Vector3(10,3.2f,.2f),wall,true);
        foreach(float side in new[]{-1f,1f})
        {
            float x=side*4.9f;
            B(new Vector3(x,.65f,0),new Vector3(.2f,1.2f,9.6f),wall,true);
            B(new Vector3(x,2.9f,0),new Vector3(.2f,.7f,9.6f),wall,true);
            foreach(var section in new[]{new Vector2(-4.8f,-3.1f),new Vector2(-1.5f,1.5f),new Vector2(3.1f,4.8f)})
                B(new Vector3(x,1.85f,(section.x+section.y)/2),new Vector3(.2f,1.2f,section.y-section.x),wall,true);
            foreach(float z in new[]{-2.3f,2.3f})
            {
                B(new Vector3(x,1.85f,z),new Vector3(.045f,1.10f,1.48f),"425854");
                foreach(float edge in new[]{- .8f,.8f})
                    B(new Vector3(x,1.85f,z+edge),new Vector3(.28f,1.3f,.10f),"65503b");
                foreach(float y in new[]{1.25f,2.45f})
                    B(new Vector3(x,y,z),new Vector3(.32f,.10f,1.7f),"65503b");
                B(new Vector3(x,1.85f,z),new Vector3(.22f,1.15f,.065f),"80694b");
                B(new Vector3(x,1.85f,z),new Vector3(.22f,.065f,1.5f),"80694b");
            }
        }
        // Front wall sections leave a real doorway and two open window frames.
        foreach(float x in new[]{-4.5f,-1.25f,1.25f,4.5f})
            B(new Vector3(x,1.65f,-2.8f),new Vector3(.22f,3.2f,.22f),"65503b",true);
        foreach(float x in new[]{-2.85f,2.85f})
        {
            B(new Vector3(x,1.85f,-2.77f),new Vector3(2.85f,1.25f,.045f),"425854");
            B(new Vector3(x,.62f,-2.8f),new Vector3(3.1f,1.05f,.18f),wall,true);
            B(new Vector3(x,2.98f,-2.8f),new Vector3(3.1f,.45f,.18f),wall,true);
            B(new Vector3(x,1.85f,-2.8f),new Vector3(.09f,1.35f,.12f),"8d7656");
            B(new Vector3(x,1.85f,-2.9f),new Vector3(3.0f,.075f,.12f),"8d7656");
            B(new Vector3(x,1.24f,-2.88f),new Vector3(3.2f,.12f,.28f),"80694b");
        }
        foreach(float x in new[]{-4.6f,4.6f})
            B(new Vector3(x,1.65f,-4.65f),new Vector3(.2f,3.2f,.2f),"63523d",true);
        B(new Vector3(0,3.2f,-4.65f),new Vector3(9.6f,.22f,.22f),"62503c");
        B(new Vector3(0,3.03f,-2.8f),new Vector3(2.5f,.36f,.22f),"62503c");
        Door(p+new Vector3(-1.13f,.17f,-2.8f),1,0);
        Door(p+new Vector3(1.13f,.17f,-2.8f),-1,-75);
        for(int side=-1;side<=1;side+=2)
        {
            var roof=Box(p+new Vector3(side*2.65f,3.98f,0),new Vector3(5.8f,.16f,11.2f),roofColor);
            roof.transform.rotation=Quaternion.Euler(0,0,-side*17);
            // Raised seams suggest corrugated galvanized roofing.
            for(int j=-9;j<=9;j++)
            {
                var seam=Box(p+new Vector3(side*2.65f,4.08f,j*.56f),new Vector3(5.75f,.035f,.035f),
                    j%5==0?"765440":roofColor);
                seam.transform.rotation=roof.transform.rotation;
            }
        }
        B(new Vector3(0,4.82f,0),new Vector3(.25f,.16f,11.3f),roofColor);
        if(plaster)
        {
            B(new Vector3(-3.6f,.52f,-4.05f),new Vector3(1.2f,.14f,.65f),"77553b");
            foreach(float x in new[]{-4f,-3.2f})
                B(new Vector3(x,.31f,-4.05f),new Vector3(.12f,.45f,.48f),"684a34");
        }
    }

    void Door(Vector3 hinge,int direction,float angle)
    {
        var rotation=Quaternion.Euler(0,angle,0);
        Vector3 Point(float x,float y,float z) => hinge+rotation*new Vector3(direction*x,y,z);
        var panel=Box(Point(.55f,1.37f,0),new Vector3(1.1f,2.74f,.10f),"65503b",true);
        panel.name="Wooden door"; panel.transform.rotation=rotation;
        for(int i=0;i<5;i++)
        {
            var plank=Box(Point(.11f+i*.22f,1.37f,-.058f),new Vector3(.018f,2.68f,.012f),"483c2d");
            plank.transform.rotation=rotation;
        }
        var knob=Shape(PrimitiveType.Sphere,Point(.93f,1.26f,-.12f),Vector3.one*.14f,M("a58b53"));
        knob.name="Door handle";
    }

    void Footpath(Vector3 a, Vector3 b, float width, string color)
    {
        Vector3 d=b-a;
        var path=Box((a+b)*.5f,new Vector3(width,.045f,d.magnitude+.15f),color);
        path.transform.rotation=Quaternion.LookRotation(d.normalized,Vector3.up);
    }

    void BridgeAndRoad()
    {
        // The highway crosses the river north/south. Rails follow the road edges.
        const float fill=HighwayHeight+.13f;
        const float baseY=fill*.5f-.15f;
        const float slabY=HighwayHeight-.08f;
        const float paintY=HighwayHeight+.007f;
        Box(new Vector3(58,baseY,-6),new Vector3(10,fill,87),"686b61",true);
        Box(new Vector3(58,baseY,95),new Vector3(10,fill,70),"686b61",true);
        Box(new Vector3(58,slabY,-6),new Vector3(9,.16f,87),"77766d",true);
        Box(new Vector3(58,slabY,95),new Vector3(9,.16f,70),"77766d",true);
        Box(new Vector3(58,slabY,49),new Vector3(10,.16f,25),"77766d",true);
        for(int side=-1;side<=1;side+=2)
        {
            float x=58+side*4.8f;
            for(int j=0;j<=8;j++)
                Box(new Vector3(x,HighwayHeight+.64f,37+j*3),new Vector3(.24f,1.15f,.24f),"77776d",true);
            Box(new Vector3(x,HighwayHeight+.91f,49),new Vector3(.19f,.22f,25),"858479",true);
            Box(new Vector3(x,HighwayHeight+.47f,49),new Vector3(.13f,.12f,25),"66675f");
            Box(new Vector3(58+side*4.15f,paintY,-6),new Vector3(.10f,.012f,85),"a5a18b");
            Box(new Vector3(58+side*4.15f,paintY,49),new Vector3(.10f,.012f,24),"a5a18b");
        }
        for(int z=-48;z<130;z+=7)
        {
            float y=paintY;
            Box(new Vector3(58,y,z),new Vector3(.12f,.012f,2.8f),"a29e89");
        }
        RiverAndRiprap();
    }

    void Field(Vector3 p, float width, float depth, int index)
    {
        string[] soil={"746343","6e603f","536436","5c6c3c"};
        Box(p+new Vector3(0,-.07f,0),new Vector3(width,.12f,depth),soil[index%soil.Length]);
        Box(p+new Vector3(0,-.005f,-depth/2),new Vector3(width,.12f,.24f),"746341");
        Box(p+new Vector3(-width/2,-.005f,0),new Vector3(.24f,.12f,depth),"746341");
    }

    void UtilityPole(Vector3 p, Vector3? previous)
    {
        Box(p+Vector3.up*3.8f,new Vector3(.27f,7.6f,.27f),"6e6656",true);
        Box(p+Vector3.up*7.05f,new Vector3(1.9f,.16f,.18f),"66503b");
        for(int j=-1;j<=1;j++)
        {
            var top=p+new Vector3(j*.7f,7.35f,0);
            Shape(PrimitiveType.Sphere,top,new Vector3(.16f,.25f,.16f),M("b2a58c"));
            if(previous.HasValue) Beam(previous.Value+new Vector3(j*.7f,7.35f,0),top,.035f,"282925");
        }
    }

    readonly List<Vector3> leafVertices=new List<Vector3>();
    readonly List<int> leafTriangles=new List<int>();
    readonly List<Color> leafColors=new List<Color>();

    void RoadsideShed(Vector3 p)
    {
        Box(p+new Vector3(0,.03f,0),new Vector3(5,.12f,4),"75664f");
        foreach(float x in new[]{-2.3f,2.3f})
            foreach(float z in new[]{-1.8f,1.8f})
                Box(p+new Vector3(x,1.35f,z),new Vector3(.16f,2.7f,.16f),"65503b",true);
        for(int j=0;j<7;j++)
            Box(p+new Vector3(0,.3f+j*.33f,1.8f),new Vector3(4.6f,.19f,.10f),"695640");
        for(int side=-1;side<=1;side+=2)
        {
            var rotation=Quaternion.Euler(0,0,-side*19);
            var roof=Box(p+new Vector3(side*1.3f,3.1f,0),new Vector3(2.9f,.10f,4.5f),"765943");
            roof.transform.rotation=rotation;
            for(int j=-7;j<=7;j++)
            {
                var seam=Box(p+new Vector3(side*1.3f,3.16f,j*.29f),new Vector3(2.88f,.035f,.035f),
                    j%4==0?"80634a":"695747");
                seam.transform.rotation=rotation;
            }
        }
    }

    void VergeGrass()
    {
        for(int i=0;i<9000;i++)
        {
            float x=R(43,72),z=R(19,65);
            if(Mathf.Abs(x-58)<5.2f || (z>35 && z<63) || (z>28 && z<35 && x<54)) continue;
            Vector3 p=new Vector3(x,-.06f,z);
            Color c=Hex(i%3==0?"66723b":i%3==1?"506234":"758048");
            for(int j=0;j<3;j++)
            {
                Vector3 s=new Vector3(R(-.06f,.06f),0,R(-.06f,.06f));
                LeafTriangle(p-s,p+s,p+new Vector3(s.x*2,R(.14f,.48f),s.z*2),c);
            }
        }
    }

    void YardFence(Vector3 a,Vector3 b)
    {
        int count=Mathf.CeilToInt(Vector3.Distance(a,b)/1.8f);
        for(int i=0;i<=count;i++)
        {
            var p=Vector3.Lerp(a,b,(float)i/count);
            Box(p+Vector3.up*.6f,new Vector3(.12f,1.2f,.12f),"63523d",true);
        }
        Beam(a+Vector3.up*.42f,b+Vector3.up*.42f,.075f,"695640");
        Beam(a+Vector3.up*.91f,b+Vector3.up*.91f,.075f,"695640");
    }

    void BananaPlant(Vector3 p)
    {
        Beam(p,p+Vector3.up*1.8f,.18f,"69744b");
        for(int j=0;j<7;j++)
        {
            float a=(j*51+R(-9,9))*Mathf.Deg2Rad;
            var d=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
            var s=new Vector3(-d.z,0,d.x);
            var start=p+Vector3.up*R(1.2f,1.85f);
            float length=R(1.2f,2f);
            Color c=Hex(j%2==0?"536b35":"698042");
            for(int k=0;k<4;k++)
            {
                float t=k/4f,u=(k+1)/4f;
                Vector3 m=start+d*(length*t)+Vector3.up*(1.3f*t-1.2f*t*t);
                Vector3 n=start+d*(length*u)+Vector3.up*(1.3f*u-1.2f*u*u);
                float w=.36f*Mathf.Sin((t+.08f)*Mathf.PI);
                float v=.36f*Mathf.Sin((u+.02f)*Mathf.PI);
                LeafTriangle(m,n,m+s*w-Vector3.up*.06f,c);
                LeafTriangle(n,n+s*v-Vector3.up*.06f,m+s*w-Vector3.up*.06f,c);
                LeafTriangle(m,m-s*w-Vector3.up*.06f,n,c*.8f);
                LeafTriangle(n,m-s*w-Vector3.up*.06f,n-s*v-Vector3.up*.06f,c*.8f);
            }
        }
    }

    void YardDetails()
    {
        foreach(var p in new[]{BebeHome,NetnetHome,GrandparentsHome})
        {
            YardFence(p+new Vector3(-7,0,-4),p+new Vector3(-7,0,7));
            YardFence(p+new Vector3(7,0,-4),p+new Vector3(7,0,7));
            for(int i=0;i<4;i++) BananaPlant(p+new Vector3(R(-9,-7),0,R(-3,9)));
            for(int i=0;i<3;i++) BananaPlant(p+new Vector3(R(8,10),0,R(-2,8)));
            if(p!=BebeHome) for(int i=0;i<3;i++)
            {
                var pot=p+new Vector3(-3.8f+i*.6f,.28f,-4);
                Shape(PrimitiveType.Cylinder,pot,new Vector3(.38f,.25f,.38f),M("765440"));
                var c=Hex("526b37");
                for(int j=0;j<7;j++)
                {
                    float a=j*2*Mathf.PI/7;
                    Vector3 d=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                    LeafTriangle(pot+Vector3.up*.2f,pot+Vector3.up*.5f+d*.08f,
                        pot+Vector3.up*.38f+d*.3f,c);
                }
            }
        }
        // Small banana groves at the bridge approach, kept clear of the road.
        for(int i=0;i<24;i++) BananaPlant(new Vector3(R(39,46),0,R(18,27)));
        for(int i=0;i<14;i++) BananaPlant(new Vector3(R(68,75),0,R(18,34)));
    }

    void YardGroundCover()
    {
        var homes=new List<Vector3>(VillageLots()){BebeHome,NetnetHome,GrandparentsHome};
        for(int i=0;i<12500;i++)
        {
            float x=R(-72,41),z=R(-36,34);
            bool inside=false;
            foreach(var home in homes)
                if(Mathf.Abs(x-home.x)<5.5f && Mathf.Abs(z-home.z)<5.5f) {inside=true;break;}
            if(inside || z>27 || RoadDistance(x,z)<3.1f ||
                (Mathf.Abs(x-CourtCenter.x)<4.7f && Mathf.Abs(z-CourtCenter.z)<6.2f)) continue;
            var p=new Vector3(x,-.10f,z);
            Color c=Hex(i%3==0?"64723d":i%3==1?"485b31":"586938");
            float h=R(.12f,.38f);
            for(int j=0;j<2;j++)
            {
                float dx=R(-.12f,.12f),dz=R(-.12f,.12f);
                LeafTriangle(p+new Vector3(-.035f,0,0),p+new Vector3(.035f,0,0),
                    p+new Vector3(dx,h,dz),c);
            }
        }
    }

    void DistantTreeLine()
    {
        for(int i=0;i<850;i++)
        {
            float x=R(-140,110),z=R(68,109);
            if(Mathf.Abs(x-58)<7) continue;
            float h=R(3,7),radius=R(1.2f,2.5f);
            Color c=Color.Lerp(Hex("34452b"),Hex("53613a"),(float)rng.NextDouble());
            Vector3 center=new Vector3(x,h*.58f,z);
            var rings=new Vector3[3,7];
            for(int k=0;k<3;k++)
                for(int j=0;j<7;j++)
                {
                    float a=(j+k*.3f)*2*Mathf.PI/7;
                    float r=radius*(k==1?1f:k==0?.65f:.58f)*R(.82f,1.14f);
                    rings[k,j]=center+new Vector3(Mathf.Cos(a)*r,(k-1)*h*.20f+R(-.2f,.2f),Mathf.Sin(a)*r);
                }
            for(int j=0;j<7;j++)
            {
                int n=(j+1)%7;
                for(int k=0;k<2;k++)
                {
                    Color shade=c*(.78f+k*.15f+R(-.05f,.05f));
                    LeafTriangle(rings[k,j],rings[k,n],rings[k+1,j],shade);
                    LeafTriangle(rings[k,n],rings[k+1,n],rings[k+1,j],shade*.96f);
                }
                LeafTriangle(rings[2,j],rings[2,n],new Vector3(x,h,z),c);
            }
        }
    }

    void LeafTriangle(Vector3 a,Vector3 b,Vector3 c,Color color)
    {
        int n=leafVertices.Count;
        leafVertices.Add(a); leafVertices.Add(b); leafVertices.Add(c);
        leafTriangles.Add(n); leafTriangles.Add(n+1); leafTriangles.Add(n+2);
        leafColors.Add(color); leafColors.Add(color); leafColors.Add(color);
    }
    void Coconut(Vector3 p)
    {
        float h=R(6.2f,10f);
        Vector3 crown=p+new Vector3(.65f,h,0);
        Beam(p,crown,.25f,"705a3e");
        for(int j=0;j<9;j++)
        {
            float a=(j*40f+R(-8,8))*Mathf.Deg2Rad;
            Vector3 forward=new Vector3(Mathf.Sin(a),0,Mathf.Cos(a));
            Vector3 side=new Vector3(forward.z,0,-forward.x);
            Color col=Hex(j%2==0?"485e30":"566b39");
            float length=R(2.0f,3.0f);
            for(int k=0;k<7;k++)
            {
                float t=k/7f, u=(k+1)/7f;
                Vector3 A=crown+forward*(length*t)+Vector3.up*(.65f*t-1.5f*t*t);
                Vector3 B=crown+forward*(length*u)+Vector3.up*(.65f*u-1.5f*u*u);
                float spread=.65f*Mathf.Sin((t+.08f)*Mathf.PI);
                LeafTriangle(A,B,A+side*spread-forward*.25f-Vector3.up*.13f,col);
                LeafTriangle(B,A,B-side*spread-forward*.2f-Vector3.up*.13f,col*.85f);
            }
        }
    }
    void FinishLeaves()
    {
        var mesh=new Mesh { name="Coconut fronds", indexFormat=UnityEngine.Rendering.IndexFormat.UInt32 };
        mesh.SetVertices(leafVertices);mesh.SetTriangles(leafTriangles,0);mesh.SetColors(leafColors);
        mesh.RecalculateNormals();mesh.RecalculateBounds();
        var obj=new GameObject("Coconut fronds");obj.transform.SetParent(transform,false);
        obj.AddComponent<MeshFilter>().sharedMesh=mesh;
        obj.AddComponent<MeshRenderer>().sharedMaterial=new Material(Shader.Find("Sprites/Default"));
    }
    // North-up reference, measured west and south from Nagas Bridge I.
    // One map pixel is one world metre here. Heights are scaled for the village.
    static readonly Vector2 Malinao = new Vector2(476,95);
    static readonly Vector2 WildBoar = new Vector2(390,140);
    static readonly Vector2[] MalinaoSpur = {
        Malinao, new Vector2(481,35), new Vector2(423,7), new Vector2(382,-2),
        new Vector2(313,-51), new Vector2(239,-115)
    };
    static readonly Vector2[] WildBoarSpur = {
        new Vector2(449,154), WildBoar, new Vector2(340,103), new Vector2(274,64)
    };
    static readonly Vector2[] SanBernardoValley = {
        new Vector2(454,129), new Vector2(424,128), new Vector2(417,107),
        new Vector2(392,82), new Vector2(374,66), new Vector2(348,51),
        new Vector2(339,31), new Vector2(319,18), new Vector2(292,-8),
        new Vector2(258,4), new Vector2(230,15), new Vector2(178,40), new Vector2(137,32)
    };

    static float RidgeWeight(Vector2 point,Vector2[] path,float width)
    {
        float nearest=float.PositiveInfinity;
        for(int i=1;i<path.Length;i++)
        {
            Vector2 segment=path[i]-path[i-1], offset=point-path[i-1];
            float along=Mathf.Clamp01(Vector2.Dot(offset,segment)/segment.sqrMagnitude);
            nearest=Mathf.Min(nearest,(offset-along*segment).sqrMagnitude);
        }
        return Mathf.Exp(-nearest/(width*width));
    }

    static float MountainHeight(Vector2 point,float angle,int row)
    {
        float Hill(Vector2 center,float width,float depth)
        {
            Vector2 d=point-center;
            return Mathf.Exp(-d.x*d.x/(width*width)-d.y*d.y/(depth*depth));
        }
        float Summit(float height,Vector2 center,float top)
        {
            float d=Vector2.Distance(point,center);
            return Mathf.Lerp(height,top-.49f*d,Mathf.SmoothStep(0,1,(29-d)/22));
        }

        float relief=14+66*Hill(new Vector2(483,94),176,172)+15*Hill(new Vector2(401,6),121,87);
        relief+=21*RidgeWeight(point,MalinaoSpur,29)+15*RidgeWeight(point,WildBoarSpur,24);
        relief+=15*Hill(Malinao,38,40)+10*Hill(WildBoar,36,26);
        relief*=1-.53f*RidgeWeight(point,SanBernardoValley,14);

        // Fade into the existing foothills north of the mapped area.
        float fold=row+2.7f*Mathf.Sin(8*angle)+1.4f*Mathf.Cos(15*angle);
        float crest=Mathf.Exp(-Mathf.Pow((fold-29)/9.7f,2));
        float spur=Mathf.Exp(-Mathf.Pow((fold-14)/6.8f,2));
        float hills=(42+6*Mathf.Sin(5*angle)+3*Mathf.Sin(12*angle))*(crest+.31f*spur);
        float height=Mathf.Lerp(hills,relief,Mathf.SmoothStep(0,1,(-angle-.85f)/.4f));
        height+=4*Mathf.Sin(32*angle+row*.33f)+2*Mathf.Cos(57*angle-row*.62f)
            +1.4f*Mathf.Sin(114*angle+row*.98f);
        height=Summit(height,Malinao,119);
        return Summit(height,WildBoar,87);
    }

    void Mountains()
    {
        var vertices=new List<Vector3>();var triangles=new List<int>();var uv=new List<Vector2>();
        const int nx=180,nz=42;
        const float depth=.84f;
        var bridge=new Vector2(58,49);
        // Place a grid vertex on each summit. Concentrate the existing triangles
        // around the ravine, leaving the outer arc coarser.
        Vector2 Polar(Vector2 offset)
        {
            Vector2 local=bridge-offset/MapSpread;
            local.y/=depth;
            return new Vector2(Mathf.Atan2(local.x,local.y),local.magnitude);
        }
        Vector2 wild=Polar(WildBoar), main=Polar(Malinao);
        for(int z=0;z<=nz;z++)
        {
            float r=z<=11 ? Mathf.Lerp(160,wild.y,z/11f)
                : z<=25 ? Mathf.Lerp(wild.y,main.y,(z-11)/14f)
                : Mathf.Lerp(main.y,311.2f,(z-25)/(float)(nz-25));
            float fade=Mathf.SmoothStep(0,1,z/7f)*Mathf.SmoothStep(0,1,(nz-z)/8f);
            for(int x=0;x<=nx;x++)
            {
                float a=x<=42 ? Mathf.Lerp(-3.16f,-2.2f,x/42f)
                    : x<=70 ? Mathf.Lerp(-2.2f,wild.x,(x-42)/28f)
                    : x<=86 ? Mathf.Lerp(wild.x,main.x,(x-70)/16f)
                    : x<=125 ? Mathf.Lerp(main.x,-1.07f,(x-86)/39f)
                    : Mathf.Lerp(-1.07f,1.04f,(x-125)/(float)(nx-125));
                var local=new Vector2(r*Mathf.Sin(a),depth*r*Mathf.Cos(a));
                float h=-1+fade*MountainHeight((bridge-local)*MapSpread,a,z);
                vertices.Add(new Vector3(local.x,h,local.y));
                uv.Add(new Vector2(x/5f,z/6f));
                if(x<nx && z<nz)
                {
                    int n=z*(nx+1)+x;
                    triangles.Add(n);triangles.Add(n+nx+1);triangles.Add(n+1);
                    triangles.Add(n+1);triangles.Add(n+nx+1);triangles.Add(n+nx+2);
                }
            }
        }
        var mesh=new Mesh {name="Mountain terrain"};
        mesh.SetVertices(vertices);mesh.SetTriangles(triangles,0);mesh.SetUVs(0,uv);
        mesh.RecalculateNormals();mesh.RecalculateBounds();
        var obj=new GameObject("Mountain ridge");obj.transform.SetParent(transform,false);
        obj.AddComponent<MeshFilter>().sharedMesh=mesh;
        obj.AddComponent<MeshRenderer>().sharedMaterial=M("344738");
    }
    void Clouds()
    {
        for(int i=0;i<7;i++)
        {
            float x=-230+i*57, y=R(45,65), z=R(165,195);
            for(int j=0;j<4;j++)
            {
                var cloud=Shape(PrimitiveType.Sphere,new Vector3(x+j*5,y+R(-1,2),z+R(-3,3)),
                    new Vector3(R(9,17),R(2,5),R(8,15)),M("b0a99b"));
                cloud.name="Distant cloud";
                cloud.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            }
        }
    }

    // Spread the landscape in plan while retaining human-sized buildings.
    void SpreadVillage()
    {
        void KeepSize(Transform group,Vector3 pivot)
        {
            foreach(Transform child in group) child.localPosition-=pivot;
            group.localPosition=pivot;
            group.localScale=new Vector3(1/MapSpread,1,1/MapSpread);
        }
        var homes=transform.Find("Purok homes");
        KeepSize(homes.Find("Bebe house"),BebeHome);
        KeepSize(homes.Find("Netnet house"),NetnetHome);
        KeepSize(homes.Find("Grandparents house"),GrandparentsHome);
        foreach(Transform child in homes)
        {
            if(!child.name.EndsWith(" house") && child.name.Contains(" house "))
                child.localScale=Vector3.Scale(child.localScale,new Vector3(1/MapSpread,1,1/MapSpread));
        }
        KeepSize(transform.Find("Village basketball court"),CourtCenter);
        var yards=transform.Find("Household details");
        if(yards!=null)
            foreach(Transform child in yards)
                child.localScale=Vector3.Scale(child.localScale,new Vector3(1/MapSpread,1,1/MapSpread));
        transform.localScale=new Vector3(MapSpread,1,MapSpread);
    }

    public void Build()
    {
        var sky=Shader.Find("Skybox/Procedural");
        if(sky!=null)
        {
            skyMaterial=new Material(sky) {name="Spillway dusk sky"};
            skyMaterial.SetColor("_SkyTint",new Color(.46f,.48f,.49f));
            skyMaterial.SetColor("_GroundColor",new Color(.25f,.28f,.22f));
            skyMaterial.SetFloat("_AtmosphereThickness",.75f);
            skyMaterial.SetFloat("_Exposure",.85f);
        }
        Group("Land",()=>{
            Box(new Vector3(0,-.42f,10),new Vector3(450,.55f,330),"505d34",true);
            for(int x=0;x<7;x++) for(int z=0;z<2;z++)
                Field(new Vector3(-90+x*22,0,-46-z*24),21.5f,23.5f,x+z);
            VillageRoad();
            VillageLanes();
            VillageTerrain();
        });
        Group("Nagas Bridge and river",BridgeAndRoad);
        Group("Roadside shelters",()=>{
            RoadsideShed(new Vector3(47,0,25));
            RoadsideShed(new Vector3(68,0,35));
        });
        Group("Village basketball court",BasketballCourt);
        Group("Purok homes",()=>{
            Group("Bebe house",()=>{
                BebeHouse();
                Box(BebeHome+new Vector3(0,.78f,1),new Vector3(4,.15f,1.6f),"6c4c32",true);
                Box(BebeHome+new Vector3(0,.87f,1),new Vector3(3.8f,.025f,1.5f),"526531");
                for(int i=0;i<12;i++)
                    Shape(PrimitiveType.Sphere,BebeHome+new Vector3(R(-1.7f,1.7f),.98f,R(.4f,1.6f)),new Vector3(.22f,.13f,.23f),M("b49a64"));
            });
            Group("Grandparents house",()=>{
                Cottage(GrandparentsHome,"76644e","675344",false);
                Box(GrandparentsHome+new Vector3(-2,.48f,1),new Vector3(2.3f,.6f,3.1f),"574436",true);
                Box(GrandparentsHome+new Vector3(-2,.82f,1),new Vector3(2.2f,.22f,3),"8e8572",true);
            });
            Group("Netnet house",()=>Cottage(NetnetHome,"6e604d","665344",false));
            VillageHomes();
        });
        Group("Household details",HouseholdDetails);
        Group("Coconut trees",()=>{
            for(int i=0;i<42;i++) Coconut(new Vector3(R(-120,105),-.1f,R(65,110)));
            for(int i=0;i<16;i++) Coconut(new Vector3(R(-85,-48),-.1f,R(-43,34)));
            for(int i=0;i<8;i++) Coconut(new Vector3(R(72,95),-.1f,R(-40,35)));
            VergeGrass();
            YardDetails();
            YardGroundCover();
            VillageTrees();
            DistantTreeLine();
            FinishLeaves();
        });
        Group("Power lines",()=>{
            Vector3? prev=null;
            for(int i=0;i<7;i++)
            {
                var p=new Vector3(64,0,-40+i*27);
                UtilityPole(p,prev); prev=p;
            }
        });
        Group("Distant mountains",()=>{
            Mountains();
        });
        Group("Rice fields",Rice);
        SpreadVillage();
    }
}
