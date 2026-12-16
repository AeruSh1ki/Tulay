using UnityEngine;
using System.Collections.Generic;

public partial class TulayWorld
{
    // Each house type shares its meshes across the neighborhood.
    sealed class HouseMesh
    {
        readonly List<Vector3> v=new List<Vector3>();
        readonly List<Vector2> uv=new List<Vector2>();
        readonly List<int> t=new List<int>();
        public void Box(Vector3 p,Vector3 size,Quaternion rotation)
        {
            Vector3 s=size*.5f;
            var c=new[]{new Vector3(-s.x,-s.y,-s.z),new Vector3(-s.x,s.y,-s.z),
                new Vector3(s.x,s.y,-s.z),new Vector3(s.x,-s.y,-s.z),
                new Vector3(-s.x,-s.y,s.z),new Vector3(-s.x,s.y,s.z),
                new Vector3(s.x,s.y,s.z),new Vector3(s.x,-s.y,s.z)};
            int[,] faces={{0,1,2,3},{7,6,5,4},{4,5,1,0},{3,2,6,7},{1,5,6,2},{4,0,3,7}};
            for(int f=0;f<6;f++)
            {
                int n=v.Count;
                for(int j=0;j<4;j++) v.Add(p+rotation*c[faces[f,j]]);
                float u=Vector3.Distance(c[faces[f,1]],c[faces[f,2]])/1.6f;
                float w=Vector3.Distance(c[faces[f,0]],c[faces[f,1]])/1.6f;
                uv.Add(new Vector2(0,0));uv.Add(new Vector2(0,w));
                uv.Add(new Vector2(u,w));uv.Add(new Vector2(u,0));
                t.Add(n);t.Add(n+1);t.Add(n+2);t.Add(n);t.Add(n+2);t.Add(n+3);
            }
        }
        public Mesh Finish(string name)
        {
            var mesh=new Mesh {name=name};
            if(v.Count>65535) mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.SetTriangles(t,0);
            mesh.RecalculateNormals();mesh.RecalculateBounds();return mesh;
        }
    }
    readonly Dictionary<int,Dictionary<string,Mesh>> houseTypes=new Dictionary<int,Dictionary<string,Mesh>>();

    Dictionary<string,Mesh> HouseType(int type, bool open=false)
    {
        var cacheKey = open ? type + 6 : type;
        if(houseTypes.TryGetValue(cacheKey,out var existing)) return existing;
        var parts=new Dictionary<string,HouseMesh>();
        void B(Vector3 p,Vector3 s,string color,Quaternion rotation=default(Quaternion))
        {
            if(rotation.x==0 && rotation.y==0 && rotation.z==0 && rotation.w==0) rotation=Quaternion.identity;
            if(!parts.TryGetValue(color,out var part)) parts[color]=part=new HouseMesh();
            part.Box(p,s,rotation);
        }
        string[] wall={"80694b","bd995e","aa925f","76644e","967e52","82735e"};
        string[] trim={"65503b","80694b","705a3e","63523d","705a3e","65503b"};
        string[] roof={"78685b","665344","a58b58","77523d","675344","765440"};
        bool raised=type==2 || type==3 || type==4;
        bool woven=type==2 || type==4;
        bool shed=type==1 || type==5;
        float floor=raised?.78f:.16f, top=floor+2.4f;
        B(new Vector3(0,floor-.09f,-.2f),new Vector3(6.15f,.18f,7.1f),trim[type]);
        if(raised)
        {
            foreach(float x in new[]{-2.75f,2.75f})
                foreach(float z in new[]{-3.35f,.2f,3.1f})
                    B(new Vector3(x,(floor-.2f)/2,z),new Vector3(.24f,floor+.3f,.24f),trim[type]);
            for(int j=0;j<3;j++)
                B(new Vector3(0,(j+1)*floor/6,-4.5f+j*.34f),
                    new Vector3(1.3f,(j+1)*floor/3,.4f),trim[type]);
        }
        // Wall panels are made of individual boards or woven bamboo sheets.
        void Panel(float x,float z,float width,float bottom,float height,bool alongX)
        {
            Vector3 At(float offset,float y) => alongX?new Vector3(x+offset,y,z):new Vector3(x,y,z+offset);
            Vector3 Size(float w,float h,float depth) => alongX?new Vector3(w,h,depth):new Vector3(depth,h,w);
            if(type==5 && bottom==floor && height>.7f)
            {
                B(At(0,bottom+.3f),Size(width,.6f,.16f),"827c6d");
                bottom+=.6f;height-=.6f;
            }
            if(woven)
            {
                B(At(0,bottom+height/2),Size(width,height,.09f),wall[type]);
                int count=Mathf.Max(1,Mathf.CeilToInt(width/.8f));
                for(int j=0;j<=count;j++)
                    B(At(-width/2+width*j/count,bottom+height/2),Size(.045f,height,.14f),trim[type]);
                B(At(0,bottom+.04f),Size(width,.07f,.15f),trim[type]);
            }
            else if(type==1 || type==5)
            {
                int count=Mathf.CeilToInt(height/.24f);
                for(int j=0;j<count;j++)
                    B(At(0,bottom+(j+.5f)*height/count),Size(width,height/count-.008f,.12f),wall[type]);
            }
            else
            {
                int count=Mathf.CeilToInt(width/.3f);
                for(int j=0;j<count;j++)
                    B(At(-width/2+(j+.5f)*width/count,bottom+height/2),
                        Size(width/count-.008f,height,.12f),j%5==0?trim[type]:wall[type]);
            }
        }
        Panel(0,3.15f,5.5f,floor,2.4f,true);
        Panel(-2.75f,.4f,5.5f,floor,2.4f,false);
        Panel(2.75f,.4f,5.5f,floor,2.4f,false);
        foreach(float x in new[]{-1.7f,1.7f})
        {
            Panel(x,-2.35f,2.1f,floor,.88f,true);
            Panel(x,-2.35f,2.1f,floor+1.88f,.52f,true);
            foreach(float edge in new[]{-.85f,.85f})
                Panel(x+edge,-2.35f,.4f,floor+.88f,1f,true);
            foreach(float y in new[]{floor+.88f,floor+1.88f})
                B(new Vector3(x,y,-2.4f),new Vector3(1.4f,.09f,.19f),trim[type]);
            B(new Vector3(x,floor+1.38f,-2.4f),new Vector3(.065f,1f,.16f),trim[type]);
            // Recessed panes and a projecting sill make the opening readable at a distance.
            B(new Vector3(x,floor+1.38f,-2.31f),new Vector3(1.27f,.91f,.035f),"425854");
            B(new Vector3(x,floor+.84f,-2.47f),new Vector3(1.52f,.10f,.34f),trim[type]);
            for(int bar=-2;bar<=2;bar++)
                B(new Vector3(x+bar*.24f,floor+1.38f,-2.51f),
                    new Vector3(.034f,.96f,.06f),trim[type]);
            if(type%2==0)
                B(new Vector3(x-.47f,floor+1.38f,-2.5f),new Vector3(.42f,.9f,.10f),trim[type],
                    Quaternion.Euler(0,18,0));
        }
        foreach(float side in new[]{-1f,1f})
        {
            float x=side*2.84f;
            foreach(float z in new[]{-.9f,1.65f})
            {
                B(new Vector3(x,floor+1.4f,z),new Vector3(.07f,1.05f,1.20f),trim[type]);
                B(new Vector3(x+side*.05f,floor+1.4f,z),new Vector3(.04f,.85f,1f),"425854");
                B(new Vector3(x+side*.08f,floor+1.4f,z),new Vector3(.06f,.9f,.065f),trim[type]);
                B(new Vector3(x+side*.09f,floor+.88f,z),new Vector3(.28f,.09f,1.32f),trim[type]);
            }
        }
        B(new Vector3(0,floor+1.4f,3.24f),new Vector3(1.5f,1.1f,.10f),trim[type]);
        B(new Vector3(0,floor+1.4f,3.30f),new Vector3(1.28f,.88f,.06f),"425854");
        B(new Vector3(0,floor+1.4f,3.34f),new Vector3(.065f,.92f,.07f),trim[type]);
        B(new Vector3(0,floor+2.28f,-2.35f),new Vector3(1.3f,.24f,.16f),trim[type]);
        if (!open) B(new Vector3(0,floor+1.07f,-2.35f),new Vector3(1.14f,2.14f,.12f),trim[type]);
        if (!open) B(new Vector3(.4f,floor+1,-2.44f),new Vector3(.12f,.10f,.12f),"a58b53");
        foreach(float x in new[]{-2.75f,2.75f})
            foreach(float z in new[]{-2.35f,3.15f})
                B(new Vector3(x,floor+1.2f,z),new Vector3(.16f,2.4f,.16f),trim[type]);
        if(shed)
        {
            var rot=Quaternion.Euler(-7,0,0);
            Vector3 center=new Vector3(0,top+.55f,-.1f);
            B(center,new Vector3(6.5f,.14f,7.7f),roof[type],rot);
            for(int j=-14;j<=14;j++)
                B(center+rot*new Vector3(j*.22f,.09f,0),new Vector3(.035f,.045f,7.65f),roof[type],rot);
            Panel(0,3.15f,5.5f,top,.4f,true);
        }
        else
        {
            float angle=type==2?37:type==4?16:type==3?29:23;
            float slope=Mathf.Tan(angle*Mathf.Deg2Rad);
            float half=3.25f,slant=half/Mathf.Cos(angle*Mathf.Deg2Rad);
            for(int side=-1;side<=1;side+=2)
            {
                var rot=Quaternion.Euler(0,0,-side*angle);
                var center=new Vector3(side*half/2,top+half*slope/2,.35f);
                B(center,new Vector3(slant+.12f,.15f,6.8f),roof[type],rot);
                if(type==2)
                {
                    // Overlapping thatch courses and uneven eave fringe.
                    for(int row=0;row<6;row++) for(int j=0;j<22;j++)
                    {
                        float x=side*(row+.5f)*half/6;
                        float z=-2.95f+(j+.5f)*6.8f/22;
                        float jitter=Mathf.Sin(row*29+j*17)*.045f;
                        B(new Vector3(x,top+(half-Mathf.Abs(x))*slope+.10f,z),
                            new Vector3(slant/6+.16f,.12f,.31f+jitter),j%5==0?"90794e":roof[type],rot);
                    }
                    for(int j=0;j<38;j++)
                    {
                        float z=-3.02f+j*.18f, fringe=.22f+Mathf.Abs(Mathf.Sin(j*3.7f))*.25f;
                        B(new Vector3(side*3.22f,top-fringe*.35f,z),
                            new Vector3(.10f,fringe,.13f),j%4==0?"90794e":roof[type],
                            Quaternion.Euler(0,0,side*12));
                    }
                }
                else
                    for(int j=0;j<=30;j++)
                        B(center+rot*new Vector3(0,.09f,-3.3f+j*.22f),
                            new Vector3(slant+.1f,.045f,.04f),roof[type],rot);
            }
            for(int j=-10;j<=10;j++)
            {
                float x=j*.26f, h=(half-Mathf.Abs(x))*slope;
                if(h>.08f)
                    foreach(float z in new[]{-2.35f,3.15f})
                        B(new Vector3(x,top+h/2,z),new Vector3(.25f,h,.10f),wall[type]);
            }
            if(type!=4)
            {
                // A separate low porch roof over the entry.
                var porchRot=Quaternion.Euler(-13,0,0);
                B(new Vector3(0,top-.18f,-3.15f),new Vector3(6.15f,.12f,1.65f),roof[type],porchRot);
                foreach(float x in new[]{-2.75f,2.75f})
                    B(new Vector3(x,floor+1.05f,-3.45f),new Vector3(.13f,2.1f,.13f),trim[type]);
            }
            if(type==3)
            {
                var lean=Quaternion.Euler(0,0,-15);
                B(new Vector3(3.25f,top-.30f,.65f),new Vector3(1.75f,.12f,4.8f),roof[type],lean);
                foreach(float z in new[]{-1.4f,2.7f})
                    B(new Vector3(3.85f,1.25f,z),new Vector3(.12f,2.5f,.12f),trim[type]);
            }
        }
        if(type==0 || type==3 || type==4)
        {
            float side=type==0?3.45f:-3.45f;
            foreach(float z in new[]{-2.3f,2.5f})
                B(new Vector3(side,1.05f,z),new Vector3(.09f,2.1f,.09f),trim[type]);
            B(new Vector3(side,2.02f,.1f),new Vector3(.025f,.025f,4.8f),trim[type]);
            string[] cloth={"59758a","a85d4d","c3b69a","737e52"};
            for(int j=0;j<5;j++)
                B(new Vector3(side,1.72f,-1.8f+j*.78f),new Vector3(.045f,.55f+(j%2)*.18f,.54f),cloth[(j+type)%4]);
        }
        var result=new Dictionary<string,Mesh>();
        foreach(var pair in parts) result[pair.Key]=pair.Value.Finish("House type "+type+" "+pair.Key);
        houseTypes[cacheKey]=result;return result;
    }

    void VernacularHome(Vector3 p,int index)
    {
        int type=index%6;
        string[] names={"Plank and tin","Low tin roof","Raised nipa","Raised timber","Bamboo and tin","Timber and concrete"};
        var root=new GameObject(names[type]+" house "+(index+1));
        root.transform.SetParent(transform,false);root.transform.position=p;
        root.transform.rotation=Quaternion.Euler(0,Mathf.Sin(index*4.1f)*13,0);
        root.transform.localScale=new Vector3(.98f+Mathf.Sin(index*2.3f)*.035f,
            1+Mathf.Sin(index*1.7f)*.04f,.98f+Mathf.Cos(index*2.1f)*.035f);
        string[] walls={"80694b","bd995e","aa925f","76644e","967e52","82735e"};
        string[] roofs={"78685b","665344","a58b58","77523d","675344","765440"};
        string[,] wallTones={{"80694b","756349","927d59"},{"bd995e","ac8954","b19a71"},
            {"aa925f","967e52","b09a68"},{"76644e","68563f","877657"},
            {"967e52","aa925f","88734e"},{"82735e","786957","91806a"}};
        string[,] roofTones={{"78685b","706353","856f5a"},{"665344","74604b","5e5146"},
            {"a58b58","987f4e","ad9563"},{"77523d","694c3b","806049"},
            {"675344","74604b","5f5145"},{"765440","695443","80634b"}};
        int tone=(index/6)%3;
        foreach(var part in HouseType(type))
        {
            var obj=new GameObject(part.Value.name);obj.transform.SetParent(root.transform,false);
            obj.AddComponent<MeshFilter>().sharedMesh=part.Value;
            string color=part.Key;
            if(color==walls[type]) color=wallTones[type,tone];
            else if(color==roofs[type]) color=roofTones[type,tone];
            obj.AddComponent<MeshRenderer>().sharedMaterial=M(color);
        }
        float floor=(type==2 || type==3 || type==4) ? .78f : .16f;
        void Collision(Vector3 center,Vector3 size)
        {
            var col=root.AddComponent<BoxCollider>();col.center=center;col.size=size;
        }
        Collision(new Vector3(0,floor-.09f,-.2f),new Vector3(6.15f,.18f,7.1f));
        Collision(new Vector3(0,floor+1.2f,3.15f),new Vector3(5.5f,2.4f,.14f));
        foreach(float x in new[]{-2.75f,2.75f})
            Collision(new Vector3(x,floor+1.2f,.4f),new Vector3(.14f,2.4f,5.5f));
        foreach(float x in new[]{-1.7f,1.7f})
        {
            Collision(new Vector3(x,floor+.44f,-2.35f),new Vector3(2.1f,.88f,.12f));
            Collision(new Vector3(x,floor+2.14f,-2.35f),new Vector3(2.1f,.52f,.12f));
        }
        Collision(new Vector3(0,floor+1.07f,-2.35f),new Vector3(1.14f,2.14f,.12f));
    }
}
