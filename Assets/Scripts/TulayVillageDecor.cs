using UnityEngine;

public partial class TulayGame
{
    Material windowGlass;

    void DressVillage()
    {
        DressCourt();
        DressBridge();
        var homes=world.transform.Find("Purok homes");
        if(homes!=null)
        {
            int index=0;
            foreach(Transform house in homes)
            {
                if(!house.name.Contains(" house ") || ++index%3==0) continue;
                foreach(var part in house.GetComponentsInChildren<MeshFilter>())
                {
                    if(part.sharedMesh==null || !part.sharedMesh.name.EndsWith(" 425854")) continue;
                    var pane=part.GetComponent<Renderer>();
                    if(windowGlass==null)
                    {
                        windowGlass=new Material(wardrobe.Paint);
                        windowGlass.EnableKeyword("WINDOW");
                    }
                    pane.sharedMaterial=windowGlass;
                }
            }
        }
        var yard=new TulayDetailMesh();
        yard.Box(9.35f,1.47f,-6.35f,.13f,3,.13f,0x5b422f);
        yard.Beam(new Vector3(9.35f,2.43f,-6.35f),new Vector3(8.83f,2.83f,-6.35f),.063f,0x563524);
        yard.Box(9.04f,2.84f,-6.35f,.95f,.08f,.08f,0x674a32);
        yard.Round(8.8f,2.65f,-6.35f,.226f,.119f,.226f,0x4d4237,.3f);
        yard.Round(8.8f,2.49f,-6.35f,.099f,.13f,.099f,0xffd691,-1,8,255);
        Garland(yard,new Vector3(-4.6f,3.21f,-5.48f),new Vector3(4.62f,3.25f,-3.9f),14,false);
        Border(yard,new Vector3(5.6f,0,-3.4f),new Vector3(5.6f,0,4.7f),38);
        Border(yard,new Vector3(-5.23f,0,-4.55f),new Vector3(-5.23f,0,4.6f),42);
        Border(yard,new Vector3(.51f,0,-5.34f),new Vector3(5.52f,0,-5.34f),32);
        yard.Build(transform,"Bebe • bakuran",Bebe,wardrobe.Paint);
        var garden=new TulayDetailMesh();
        for(int s=-1;s<=1;s+=2)
            Border(garden,new Vector3(s*1.95f,0,-5.4f),new Vector3(s*5.29f,0,-5.4f),30);
        Garland(garden,new Vector3(-4.57f,3,-4.78f),new Vector3(4.59f,3,-4.78f),11,false);
        garden.Build(transform,"Santor • bakuran",Grandparents,wardrobe.Paint);
    }

    static void Garland(TulayDetailMesh m,Vector3 a,Vector3 b,int count,bool flags)
    {
        var previous=a;
        int[] colors={0xbd4c38,0xd59436,0x417d7c,0xecd6a1,0x9e473e};
        for(int i=1;i<=count;i++)
        {
            float t=(float)i/count;
            var p=Vector3.Lerp(a,b,t)-Vector3.up*(Mathf.Sin(t*Mathf.PI)*.52f);
            m.Beam(previous,p,.016f,0x342e26);
            var mid=(p+previous)*.5f;
            if(flags) m.Triangle(Vector3.Lerp(mid,previous,.72f),Vector3.Lerp(mid,p,.72f),
                mid+new Vector3(.035f,-.365f,.13f*Mathf.Cos(i)),colors[i%colors.Length]);
            else
            {
                m.Box(mid.x,mid.y-.058f,mid.z,.038f,.118f,.038f,0x42342a);
                m.Round(mid.x,mid.y-.151f,mid.z,.059f,.073f,.059f,
                    i%4==0?0xf5994f:0xffdf97,-1,6,230);
            }
            previous=p;
        }
    }

    static void Border(TulayDetailMesh m,Vector3 from,Vector3 to,int count)
    {
        var random=new System.Random(41+count+Mathf.RoundToInt(from.x*119+from.z*17));
        float Pick(float size) => (float)random.NextDouble()*size;
        for(int i=0;i<count;i++)
        {
            var p=Vector3.Lerp(from,to,Pick(1))+new Vector3(Pick(.84f)-.42f,-.045f,Pick(.84f)-.42f);
            float size=.14f+Pick(.69f);
            if (i%9==0)
            {
                Shrub(m,p,.54f+Pick(.69f),i%2==0?0xda4937:0xf3dba9,random);
                continue;
            }
            for(int j=0;j<8;j++)
            {
                var d=Quaternion.Euler(0,j*45+Pick(18),0)*Vector3.forward;
                var w=Vector3.Cross(d,Vector3.up)*size*.112f;
                var middle=p+(Vector3.up*.65f+d*.25f)*size;
                var end=p+(Vector3.up*(.5f+Pick(.68f))+d*(.39f+Pick(.36f)))*size;
                m.Triangle(p,middle-w,middle+w,j%2==0?0x445a2e:0x526837);
                m.Triangle(middle-w,end,middle+w,j%2==0?0x849044:0x69813e);
            }
            if(i%3==0)
            {
                var bud=p+Vector3.up*size;
                m.Beam(p,bud,.011f,0x597438);
                Blossom(m,bud,.035f+Pick(.051f),i%2==0?0xe58f24:0xd43f46,Pick(6.28f));
            }
        }
    }

    void DressCourt()
    {
        var m=new TulayDetailMesh();
        // Twine net on a single wooden backboard. The playing surface stays dirt.
        Vector3 Net(int j,float y,float radius) =>
            new Vector3(0,y,3.62f)+Quaternion.Euler(0,j*18,0)*Vector3.right*radius;
        for(int i=0;i<20;i+=2)
        {
            for(int s=-1;s<=1;s+=2)
            {
                m.Beam(Net(i,2.62f,.225f),Net(i+s,2.42f,.167f),.012f,0xb9aa88);
                m.Beam(Net(i+s,2.42f,.167f),Net(i,2.23f,.117f),.011f,0xae9769);
            }
        }
        foreach(int s in new[]{-1,1}) m.Box(.322f*s,2.907f,4.06f,.046f,.494f,.03f,0xf3d8a5);
        foreach(float y in new[]{2.68f,3.132f}) m.Box(0,y,4.06f,.677f,.043f,.03f,0xe6c997);
        m.Round(-1.25f,.161f,3.01f,.143f,.143f,.143f,0xba5427,-1,12);
        for(int i=0;i<2;i++)
        {
            Vector3 Ball(int j)=>new Vector3(-1.25f,.161f,3.01f)+
                Quaternion.Euler(0,i*90+24,j*15)*Vector3.up*.146f;
            for(int k=0;k<24;k++) m.Beam(Ball(k),Ball(k+1),.011f,0x38241d);
        }
        foreach(int s in new[]{-1,1})
        {
            m.Box(4.43f*s,1.92f,5.65f,.12f,4,.12f,0x785136);
            Border(m,new Vector3(s*4.65f,0,2.35f),new Vector3(s*4.65f,0,5.83f),22);
            m.Box(4.55f*s,.455f,-3.1f,.478f,.095f,2.59f,0x965632);
            foreach(int k in new[]{-1,1}) m.Box(4.55f*s,.218f,-3.1f+k,.34f,.43f,.16f,0x66472d);
        }
        Garland(m,new Vector3(-4.43f,3.87f,5.65f),new Vector3(4.43f,3.87f,5.65f),19,true);
        var court=m.Build(transform,"Paligid ng court",TulayWorld.MapPosition(TulayWorld.CourtCenter),wardrobe.Paint);
        foreach(int s in new[]{-1,1}) Solid(court,new Vector3(s*4.55f,.25f,-3.1f),new Vector3(.47f,.49f,2.59f));
    }

    void DressBridge()
    {
        var m=new TulayDetailMesh();
        for(int s=-1;s<=1;s+=2)
        {
            float x=s*4.8f*TulayWorld.MapSpread;
            for(int i=-4;i<=4;i++)
            {
                float z=i*3*TulayWorld.MapSpread;
                m.Box(x,1.83f,z,.39f,.115f,.39f,0xeaa355,0,144);
                if(i%4!=0) continue;
                m.Box(x,3.15f,z,.135f,4.71f,.135f,0x787771);
                m.Beam(new Vector3(x,4.93f,z),new Vector3(x-s*.89f,5.72f,z),.097f,0x696861);
                m.Box(x-s*.46f,5.67f,z,1.25f,.108f,.11f,0x6b6c68);
                m.Box(x-s*1.16f,5.62f,z,.742f,.161f,.36f,0x43443e);
                m.Box(x-s*1.16f,5.524f,z,.61f,.115f,.337f,0xffdb94,0,248);
            }
        }
        m.Build(transform,"Nagas • ilaw sa tulay",TulayWorld.MapPosition(new Vector3(58,DeckY-.66f,49)),wardrobe.Paint);
    }
}
