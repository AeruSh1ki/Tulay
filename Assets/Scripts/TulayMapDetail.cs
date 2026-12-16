using UnityEngine;
using System.Collections.Generic;

public partial class TulayWorld
{
    readonly HashSet<Vector2Int> villageLaneCells=new HashSet<Vector2Int>();
    void RiverStone(Vector3 p,float radius,Color color)
    {
        int sides=6;
        var ring=new Vector3[sides];
        for(int j=0;j<sides;j++)
        {
            float a=j*Mathf.PI*2/sides;
            ring[j]=p+new Vector3(Mathf.Cos(a)*radius*R(.75f,1.2f),
                R(-.08f,.08f)*radius,Mathf.Sin(a)*radius*R(.7f,1.15f));
        }
        var top=p+new Vector3(radius*.12f,radius*R(.35f,.8f),0);
        for(int j=0;j<sides;j++)
            LeafTriangle(ring[j],ring[(j+1)%sides],top,color*(.76f+j*.04f));
    }

    Material channelCurrent;

    // Assign after loading so previously baked villages also get the current.
    internal void StartRiverCurrent()
    {
        var channel=transform.Find("Nagas Bridge and river/River channel");
        if (!channel) return;
        var surface=channel.GetComponent<MeshRenderer>();
        var shader=Resources.Load<Shader>("TulayCurrent");
        if (!shader || !shader.isSupported) return;
        var original=surface.sharedMaterial;
        var slopes=original.HasProperty("_BumpMap") ? original.GetTexture("_BumpMap") : null;
        if (!slopes) slopes=M("45616a").GetTexture("_BumpMap");
        channelCurrent=new Material(shader) { mainTexture=slopes };
        surface.sharedMaterial=channelCurrent;
    }

    // Village bank cross-section. Z is in map units, height in metres.
    internal const float DryingHeight=2.55f, DryingFront=34.85f, DryingBack=37.45f, RiprapToe=39.4f;

    void VillageRiprap(float x)
    {
        const float depth=DryingBack-DryingFront, mid=(DryingFront+DryingBack)/2;
        const float cap=.18f, baseY=-.2f;
        Box(new Vector3(x,(DryingHeight-cap+baseY)/2,mid),
            new Vector3(6,DryingHeight-cap-baseY,depth),"686b61",true).name="Riprap retaining wall";
        Box(new Vector3(x,DryingHeight-cap/2,mid),
            new Vector3(6,cap,depth),"77786a",true).name="Palay drying walk";

        // Put the top face exactly between the lip and the riverbed.
        float run=RiprapToe-DryingBack, drop=DryingHeight+.15f;
        var rotation=Quaternion.Euler(Mathf.Atan2(drop,run)*Mathf.Rad2Deg,0,0);
        var center=new Vector3(x,(DryingHeight-.15f)/2,(DryingBack+RiprapToe)/2);
        var slab=Box(center-rotation*Vector3.up*.1f,
            new Vector3(6,.2f,Mathf.Sqrt(run*run+drop*drop)),"686b61",true);
        slab.transform.localRotation=rotation;
        slab.name="Village riprap slope";
    }

    void RiverAndRiprap()
    {
        // Exposed gravel bed and a winding low-water channel.
        Box(new Vector3(-23,-.075f,49),new Vector3(183,.12f,25),"86775e");
        var vertices=new List<Vector3>();var uv=new List<Vector2>();var tris=new List<int>();
        const int steps=100;
        for(int i=0;i<=steps;i++)
        {
            float x=-114.5f+i*1.83f;
            float center=49+Mathf.Sin(x*.065f)*3.2f+(Mathf.PerlinNoise(x*.045f,2)-.5f)*2;
            float width=3.6f+Mathf.Sin(x*.11f+.6f)*1.1f;
            vertices.Add(new Vector3(x,.012f,center-width));
            vertices.Add(new Vector3(x,.012f,center+width));
            uv.Add(new Vector2(i/4f,0));uv.Add(new Vector2(i/4f,2));
            if(i<steps)
            {
                int n=i*2;
                tris.Add(n);tris.Add(n+1);tris.Add(n+2);
                tris.Add(n+1);tris.Add(n+3);tris.Add(n+2);
            }
        }
        var mesh=new Mesh {name="Winding river channel"};
        mesh.SetVertices(vertices);mesh.SetUVs(0,uv);mesh.SetTriangles(tris,0);
        mesh.RecalculateNormals();mesh.RecalculateBounds();
        var water=new GameObject("River channel");water.transform.SetParent(transform,false);
        water.AddComponent<MeshFilter>().sharedMesh=mesh;
        var waterMat=M("45616a");waterMat.SetFloat("_Glossiness",.4f);
        water.AddComponent<MeshRenderer>().sharedMaterial=waterMat;

        // Sloped concrete revetments, interrupted at the highway crossing.
        foreach(int bank in new[]{-1,1})
        {
            float z=49+bank*11.9f;
            for(float x=-111.5f;x<51;x+=6)
            {
                if(bank<0)
                {
                    VillageRiprap(x);
                    continue;
                }
                var slab=Box(new Vector3(x,.49f,z),new Vector3(5.98f,.22f,4.15f),"686b61",true);
                slab.transform.rotation=Quaternion.Euler(bank*-18,0,0);
                slab.name="Concrete riprap panel";
                float crest=z+bank*1.9f;
                Box(new Vector3(x,.43f,crest),new Vector3(5.99f,1.05f,1.05f),"686b61",true);
                Box(new Vector3(x,1.07f,crest),new Vector3(5.99f,.18f,.45f),"77786a",true);
            }
            for(int i=0;i<850;i++)
            {
                float x=R(-114,52),toe=z-bank*2.1f+R(-.55f,.55f);
                RiverStone(new Vector3(x,.025f,toe),R(.12f,.42f),Hex(i%2==0?"736b55":"8b8069"));
            }
        }
        for(int i=0;i<3400;i++)
        {
            float x=R(-114,52),z=R(38,60);
            float center=49+Mathf.Sin(x*.065f)*3.2f+Mathf.Sin(x*.14f)*.7f;
            if(Mathf.Abs(z-center)<3.8f && rng.NextDouble()<.85) continue;
            RiverStone(new Vector3(x,.015f,z),R(.035f,.18f),
                Hex(i%3==0?"9c9079":i%3==1?"746c5b":"887b64"));
        }
    }

    // Approximate the blue route on the marked aerial image in world coordinates.
    internal IReadOnlyList<Vector2> VillageRoadPoints => roadKnots;
    readonly Vector2[] roadKnots={
        new Vector2(-93,23),new Vector2(-77,23),new Vector2(-70,21),
        new Vector2(-64.5f,13),new Vector2(-46,3.5f),new Vector2(-37,3.5f),
        new Vector2(-28,8),new Vector2(-20,17),new Vector2(-14,21),
        new Vector2(-8,21),new Vector2(0,18),new Vector2(8.5f,18),
        new Vector2(15,22),new Vector2(22,28),new Vector2(27,31.5f),
        new Vector2(36,31.5f),new Vector2(46,32),new Vector2(53.7f,32)
    };
    float RoadDistance(float x,float z)
    {
        var p=new Vector2(x,z);float best=float.MaxValue;
        for(int i=0;i<roadKnots.Length-1;i++)
        {
            var a=roadKnots[i];var d=roadKnots[i+1]-a;
            float f=Mathf.Clamp01(Vector2.Dot(p-a,d)/d.sqrMagnitude);
            best=Mathf.Min(best,(p-a-d*f).sqrMagnitude);
        }
        return Mathf.Sqrt(best);
    }
    internal static float AccessHeight(float x) =>
        Mathf.SmoothStep(.035f,HighwayHeight,Mathf.InverseLerp(35,51.5f,x));

    void VillageRoad()
    {
        // A continuous gravel road connects the village to the elevated highway.
        var points=new List<Vector2>();
        for(int i=0;i<roadKnots.Length-1;i++)
        {
            Vector2 a=roadKnots[Mathf.Max(0,i-1)],b=roadKnots[i],
                c=roadKnots[i+1],d=roadKnots[Mathf.Min(roadKnots.Length-1,i+2)];
            int steps=Mathf.CeilToInt(Vector2.Distance(b,c));
            for(int j=0;j<steps;j++)
            {
                float u=(float)j/steps,u2=u*u,u3=u2*u;
                points.Add(.5f*((2*b)+(-a+c)*u+(2*a-5*b+4*c-d)*u2+(-a+3*b-3*c+d)*u3));
            }
        }
        points.Add(roadKnots[roadKnots.Length-1]);
        var v=new List<Vector3>();var uv=new List<Vector2>();var t=new List<int>();
        float length=0;
        for(int i=0;i<points.Count;i++)
        {
            var p=points[i];float y=AccessHeight(p.x);
            var tangent=(points[Mathf.Min(i+1,points.Count-1)]-points[Mathf.Max(i-1,0)]).normalized;
            var side=new Vector2(-tangent.y,tangent.x);
            if(i>0) length+=Vector2.Distance(points[i-1],p);
            void V(float offset,float height)
            {
                var q=p+side*offset;v.Add(new Vector3(q.x,height,q.y));
            }
            float mouth=Mathf.SmoothStep(0,1,Mathf.InverseLerp(47,53.5f,p.x));
            float pavement=1.65f+.94f*mouth;
            float toe=2.8f+1.52f*Mathf.InverseLerp(.035f,HighwayHeight,y);
            V(-toe,-.16f);V(-pavement,y);V(pavement,y);V(toe,-.16f);
            for(int k=0;k<4;k++) uv.Add(new Vector2(length/4f,k/3f));
            if(i==points.Count-1) continue;
            for(int k=0;k<3;k++)
            {
                int n=i*4+k;
                t.Add(n);t.Add(n+1);t.Add(n+4);t.Add(n+1);t.Add(n+5);t.Add(n+4);
            }
        }
        var mesh=new Mesh {name="Village road and raised entrance"};
        mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.SetTriangles(t,0);
        mesh.RecalculateNormals();mesh.RecalculateBounds();
        var road=new GameObject("Village road to tulay");road.transform.SetParent(transform,false);
        road.AddComponent<MeshFilter>().sharedMesh=mesh;
        road.AddComponent<MeshRenderer>().sharedMaterial=M("766345");
        road.AddComponent<MeshCollider>().sharedMesh=mesh;

        var rv=new List<Vector3>();var ru=new List<Vector2>();var rt=new List<int>();
        for(int i=0;i<points.Count;i++)
        {
            var p=points[i]; if(p.x>41) break;
            var tangent=(points[Mathf.Min(i+1,points.Count-1)]-points[Mathf.Max(i-1,0)]).normalized;
            var side=new Vector2(-tangent.y,tangent.x);
            for(int track=-1;track<=1;track+=2)
            {
                float offset=track*.82f, width=.09f+.035f*Mathf.Sin(i*1.3f);
                foreach(float q in new[]{offset-width,offset+width})
                {
                    var pos=p+side*q;rv.Add(new Vector3(pos.x,AccessHeight(p.x)+.012f,pos.y));
                    ru.Add(new Vector2(i*.25f,q));
                }
            }
            if(i==0) continue;
            int n=rv.Count-8;
            for(int track=0;track<2;track++)
            {
                int k=n+track*2;
                rt.Add(k);rt.Add(k+1);rt.Add(k+4);rt.Add(k+1);rt.Add(k+5);rt.Add(k+4);
            }
        }
        var ruts=new Mesh {name="Worn wheel tracks"};
        ruts.SetVertices(rv);ruts.SetUVs(0,ru);ruts.SetTriangles(rt,0);ruts.RecalculateNormals();
        var tracks=new GameObject("Dirt wheel tracks");tracks.transform.SetParent(transform,false);
        tracks.AddComponent<MeshFilter>().sharedMesh=ruts;tracks.AddComponent<MeshRenderer>().sharedMaterial=M("6c593f");
        for(int i=0;i<points.Count-1;i++)
        {
            var p=points[i];var d=(points[i+1]-p).normalized;
            var side=new Vector2(-d.y,d.x);
            for(int j=0;j<2;j++)
            {
                var q=p+side*R(-2.3f,2.3f);
                RiverStone(new Vector3(q.x,AccessHeight(p.x)+.008f,q.y),R(.025f,.075f),Hex("958365"));
            }
        }
    }

    internal const int NeighborhoodCount = 22;

    internal List<Vector3> VillageLots(bool includeGardens=false)
    {
        var lots=new List<Vector3>();
        var reserved=new[]{BebeHome,NetnetHome,GrandparentsHome};
        var random=new System.Random(1337);
        for(int attempt=0;attempt<2500 && lots.Count<31;attempt++)
        {
            var p=new Vector3(-75+(float)random.NextDouble()*109,0,-29+(float)random.NextDouble()*55);
            bool clear=true;
            foreach(var home in reserved)
                if(Mathf.Abs(p.x-home.x)<10 && Mathf.Abs(p.z-home.z)<10) clear=false;
            if(Mathf.Abs(p.x-CourtCenter.x)<9 && Mathf.Abs(p.z-CourtCenter.z)<11) clear=false;
            if(RoadDistance(p.x,p.z)<7.2f) clear=false;
            foreach(var home in lots)
                if(Mathf.Abs(p.x-home.x)<9 && Mathf.Abs(p.z-home.z)<10) clear=false;
            if(p.x>32 || (p.z>0 && Mathf.Abs(p.x-21.5f)<4.8f) || Mathf.Abs(p.x-35)<4.8f) clear=false;
            if(clear) lots.Add(p);
        }
        // Keep the approach and view of Bebe's front porch clear.
        bool PorchApproach(Vector3 p) => Mathf.Abs(p.x-BebeHome.x)<8 &&
            p.z<BebeHome.z-5 && p.z>BebeHome.z-17;
        for(int i=0;i<lots.Count;i++)
        {
            if(!PorchApproach(lots[i])) continue;
            for(int attempt=0;attempt<2500;attempt++)
            {
                var p=new Vector3(-75+(float)random.NextDouble()*109,0,-29+(float)random.NextDouble()*55);
                bool clear=!PorchApproach(p) && p.x<=32 && RoadDistance(p.x,p.z)>=7.2f &&
                    !(Mathf.Abs(p.x-CourtCenter.x)<9 && Mathf.Abs(p.z-CourtCenter.z)<11);
                foreach(var home in reserved)
                    if(Mathf.Abs(p.x-home.x)<10 && Mathf.Abs(p.z-home.z)<10) clear=false;
                for(int j=0;j<lots.Count;j++) if(j!=i &&
                    Mathf.Abs(p.x-lots[j].x)<9 && Mathf.Abs(p.z-lots[j].z)<10) clear=false;
                if(clear) { lots[i]=p;break; }
            }
        }
        // Preserve the original random sequence and porch relocation before trimming.
        if (!includeGardens && lots.Count > NeighborhoodCount) lots.RemoveRange(NeighborhoodCount, lots.Count - NeighborhoodCount);
        return lots;
    }

    void VillageLanes(MeshFilter existing = null)
    {
        var homes=VillageLots(true);
        int firstGarden=Mathf.Min(NeighborhoodCount,homes.Count);
        var gardens=homes.GetRange(firstGarden,homes.Count-firstGarden);
        homes.RemoveRange(firstGarden,gardens.Count);
        homes.Add(BebeHome);homes.Add(NetnetHome);homes.Add(GrandparentsHome);
        var vertices=new List<Vector3>();var uv=new List<Vector2>();var triangles=new List<int>();
        void Lane(Vector3 a,Vector3 b,float width)
        {
            Vector3 side=Vector3.Cross(Vector3.up,(b-a).normalized)*width*.5f;
            int n=vertices.Count;
            a.y=b.y=-.105f;
            vertices.Add(a-side);vertices.Add(a+side);vertices.Add(b-side);vertices.Add(b+side);
            uv.Add(new Vector2(0,0));uv.Add(new Vector2(1,0));uv.Add(new Vector2(0,1));uv.Add(new Vector2(1,1));
            triangles.Add(n);triangles.Add(n+2);triangles.Add(n+1);
            triangles.Add(n+1);triangles.Add(n+2);triangles.Add(n+3);
        }
        const int width=116,height=65;
        var distance=new int[width,height];
        var queue=new Queue<Vector2Int>();
        int X(int i)=>i-79;
        int Z(int j)=>j-34;
        bool Blocked(int i,int j)
        {
            // A garden is smaller than a house. Preserve the path in front of Netnet's.
            foreach(var p in gardens)
                if(Mathf.Abs(X(i)-p.x)<3.3f && Mathf.Abs(Z(j)-p.z)<3.3f) return true;
            foreach(var p in homes)
            {
                bool large=p==BebeHome || p==NetnetHome || p==GrandparentsHome;
                if(Mathf.Abs(X(i)-p.x)<(large?5.8f:3.8f) &&
                   Mathf.Abs(Z(j)-p.z)<(large?5.8f:4.4f)) return true;
            }
            if(Mathf.Abs(X(i)-CourtCenter.x)<4.8f && Mathf.Abs(Z(j)-CourtCenter.z)<6.5f) return true;
            return false;
        }
        for(int i=0;i<width;i++) for(int j=0;j<height;j++) distance[i,j]=-1;
        for(int i=0;i<width;i++) for(int j=0;j<height;j++)
            if(RoadDistance(X(i),Z(j))<1.5f && !Blocked(i,j))
            { distance[i,j]=0;queue.Enqueue(new Vector2Int(i,j)); }
        var dirs=new[]{Vector2Int.up,Vector2Int.left,Vector2Int.right,Vector2Int.down};
        while(queue.Count>0)
        {
            var a=queue.Dequeue();
            foreach(var d in dirs)
            {
                var b=a+d;
                if(b.x<0 || b.x>=width || b.y<0 || b.y>=height ||
                   distance[b.x,b.y]>=0 || Blocked(b.x,b.y)) continue;
                distance[b.x,b.y]=distance[a.x,a.y]+1;queue.Enqueue(b);
            }
        }
        var used=new HashSet<string>();
        foreach(var home in homes)
        {
            bool large=home==BebeHome || home==NetnetHome || home==GrandparentsHome;
            float entryX=home.x+(home==BebeHome?-2.6f:0);
            int i=Mathf.Clamp(Mathf.RoundToInt(entryX+79),0,width-1);
            int j=Mathf.Clamp(Mathf.RoundToInt(home.z-(large?7:5)+34),0,height-1);
            if(distance[i,j]<0) continue;
            Lane(new Vector3(entryX,0,home.z+(large?-5.1f:-3.5f)),new Vector3(X(i),0,Z(j)),1.05f);
            while(distance[i,j]>0)
            {
                bool moved=false;
                foreach(var d in dirs)
                {
                    int ni=i+d.x,nj=j+d.y;
                    if(ni<0 || ni>=width || nj<0 || nj>=height || distance[ni,nj]!=distance[i,j]-1) continue;
                    string key=i+","+j+":"+ni+","+nj;
                    if(used.Add(key)) Lane(new Vector3(X(i),0,Z(j)),new Vector3(X(ni),0,Z(nj)),1.05f);
                    villageLaneCells.Add(new Vector2Int(X(i),Z(j)));
                    villageLaneCells.Add(new Vector2Int(X(ni),Z(nj)));
                    i=ni;j=nj;moved=true;break;
                }
                if(!moved) break;
            }
        }
        var mesh=new Mesh {name="Village foot lanes"};
        mesh.SetVertices(vertices);mesh.SetUVs(0,uv);mesh.SetTriangles(triangles,0);
        mesh.RecalculateNormals();mesh.RecalculateBounds();
        if (existing)
        {
            existing.sharedMesh = mesh;
            existing.gameObject.AddComponent<TulayOwnedMesh>().Mesh = mesh;
            return;
        }
        var obj=new GameObject("Foot lanes");obj.transform.SetParent(transform,false);
        obj.AddComponent<MeshFilter>().sharedMesh=mesh;obj.AddComponent<MeshRenderer>().sharedMaterial=M("766345");
    }

    void SmallHome(Vector3 p,int i)
    {
        VernacularHome(p,i);
    }

    void VillageHomes()
    {
        var lots=VillageLots();
        for(int i=0;i<lots.Count;i++) SmallHome(lots[i],i);
        foreach(var p in lots)
        {
            for(int j=0;j<2;j++) BananaPlant(p+new Vector3(-4.1f,0,R(-2,3)));
        }
    }

    void VillageTrees()
    {
        var homes=VillageLots(true);
        homes.Add(BebeHome);homes.Add(NetnetHome);homes.Add(GrandparentsHome);
        var trees=new List<Vector3>();
        for(int attempt=0;attempt<650 && trees.Count<110;attempt++)
        {
            var p=new Vector3(R(-80,40),0,R(-34,28));
            bool clear=true;
            foreach(var home in homes)
                if(Mathf.Abs(p.x-home.x)<5.2f && Mathf.Abs(p.z-home.z)<6.2f) clear=false;
            if(Mathf.Abs(p.x-CourtCenter.x)<6 && Mathf.Abs(p.z-CourtCenter.z)<8) clear=false;
            if(Mathf.Abs(p.x-BebeHome.x)<8.5f && p.z<BebeHome.z-4 && p.z>BebeHome.z-17) clear=false;
            if(RoadDistance(p.x,p.z)<3.5f) clear=false;
            foreach(var t in trees) if(Vector3.Distance(p,t)<3.3f) clear=false;
            if(Mathf.Abs(p.x-35)<2 || (p.z>0 && Mathf.Abs(p.x-21.5f)<2)) clear=false;
            if(DistanceToPath(p.x,p.z,35,-19,58,49)<2.5f) clear=false;
            for(int dx=-1;dx<=1;dx++) for(int dz=-1;dz<=1;dz++)
                if(villageLaneCells.Contains(new Vector2Int(Mathf.RoundToInt(p.x)+dx,Mathf.RoundToInt(p.z)+dz))) clear=false;
            if(!clear) continue;
            trees.Add(p);
            if(trees.Count%4==0)
            {
                PapayaTree(p);
                continue;
            }
            float h=R(3.4f,6.4f);
            Beam(p,p+Vector3.up*h*.72f,.22f,"705a3e");
            bool mango=trees.Count%3==0;
            for(int cluster=0;cluster<3;cluster++)
            {
                float angle=cluster*2.094f+R(-.3f,.3f);
                Vector3 center=p+new Vector3(Mathf.Cos(angle)*.75f,h*R(.69f,.86f),Mathf.Sin(angle)*.75f);
                float radius=R(1.05f,1.85f);
                Color col=Hex(cluster==0?"526638":cluster==1?"435a30":"60733e");
                var ring=new Vector3[7];
                for(int j=0;j<7;j++)
                {
                    float a=j*2*Mathf.PI/7;
                    ring[j]=center+new Vector3(Mathf.Cos(a)*radius*R(.8f,1.1f),
                        R(-.18f,.18f),Mathf.Sin(a)*radius*R(.8f,1.1f));
                }
                for(int j=0;j<7;j++)
                {
                    int next=(j+1)%7;
                    Vector3 upper=center+(ring[j]-center)*.55f+Vector3.up*radius*.55f;
                    Vector3 upperNext=center+(ring[next]-center)*.55f+Vector3.up*radius*.55f;
                    LeafTriangle(ring[j],ring[next],upper,col*R(.88f,1.08f));
                    LeafTriangle(ring[next],upperNext,upper,col);
                    LeafTriangle(upper,upperNext,center+Vector3.up*radius*.72f,col*1.04f);
                    LeafTriangle(ring[(j+1)%7],ring[j],center-Vector3.up*radius*.5f,col*.72f);
                }
                if(mango)
                    for(int j=0;j<3;j++)
                        Fruit(center+new Vector3(R(-.8f,.8f),-radius*.4f,R(-.8f,.8f)),.09f,Hex("858044"));
            }
        }
    }

    void Fruit(Vector3 p,float size,Color col)
    {
        for(int j=0;j<6;j++)
        {
            float a=j*Mathf.PI/3,b=(j+1)*Mathf.PI/3;
            Vector3 u=p+new Vector3(Mathf.Cos(a)*size,0,Mathf.Sin(a)*size);
            Vector3 v=p+new Vector3(Mathf.Cos(b)*size,0,Mathf.Sin(b)*size);
            LeafTriangle(u,v,p+Vector3.up*size*1.35f,col);
            LeafTriangle(v,u,p-Vector3.up*size*1.35f,col*.76f);
        }
    }

    void PapayaTree(Vector3 p)
    {
        float h=R(3.1f,4.6f);
        Beam(p,p+Vector3.up*h,.13f,"69744b");
        for(int j=0;j<8;j++)
        {
            float a=j*2.399f;
            Vector3 d=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
            Vector3 s=new Vector3(-d.z,0,d.x);
            Vector3 start=p+Vector3.up*(h-j*.06f);
            Vector3 end=start+d*R(.8f,1.35f)+Vector3.up*(.35f-j*.08f);
            Color c=Hex(j%2==0?"61783b":"4e6831");
            LeafTriangle(start-s*.025f,start+s*.025f,end,c);
            for(int k=-2;k<=2;k++)
            {
                Vector3 tip=end+d*(.34f-Mathf.Abs(k)*.06f)+s*k*.17f-Vector3.up*.08f;
                LeafTriangle(end-d*.24f,end+s*k*.065f,tip,c);
                LeafTriangle(end-d*.24f,tip,end+s*(k+.5f)*.065f,c*.82f);
            }
        }
        for(int j=0;j<5;j++)
        {
            float a=j*1.2566f;
            Fruit(p+new Vector3(Mathf.Cos(a)*.16f,h-.5f-j*.11f,Mathf.Sin(a)*.16f),.13f,Hex("718044"));
        }
    }
}
