using UnityEngine;

public partial class TulayGame
{
    // The plots replace unused building pads. Work in map coordinates for large
    // areas and in metres for individual plants, trellises and roadside props.
    void PlantSpillway()
    {
        var random=new System.Random(1627);
        var lots=world.VillageLots(true);
        for(int i=TulayWorld.NeighborhoodCount;i<lots.Count;i++)
            KitchenGarden(TulayWorld.MapPosition(lots[i]),i,random);
        PaddyMosaic(random);
        RiverReeds(random);
        ProduceStand();
        BambooWindbreak(random);
    }

    void KitchenGarden(Vector3 center,int index,System.Random random)
    {
        var m=new TulayDetailMesh();
        float Roll() => (float)random.NextDouble();
        int crop=index%3;
        int baseColor=crop==0?0x59763a:crop==1?0x77953c:0x406132;
        // Raised beds with a centre walkway.
        for(int row=0;row<6;row++)
        {
            float x=(row-2.5f)*1.15f+(row<3?-.25f:.25f);
            m.Box(x,-.051f,0,.94f,.24f,6.7f,0x765438+row*0x020202);
            for(int j=0;j<9;j++)
            {
                float z=-2.97f+j*.74f+Roll()*.12f;
                var root=new Vector3(x+.15f*(Roll()-.5f),.06f,z);
                float height=.26f+Roll()*.29f+crop*.1f;
                for(int k=0;k<7;k++)
                {
                    float a=k*2.4f+Roll()*.32f;
                    var dir=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                    var edge=Vector3.Cross(Vector3.up,dir)*.13f;
                    var mid=root+dir*.18f+Vector3.up*height*.73f;
                    var tip=root+dir*(.28f+.15f*Roll())+Vector3.up*height*(.45f+Roll()*.7f);
                    int shade=baseColor+random.Next(6)*0x070804;
                    m.Panel(root,mid-edge,tip,mid+edge,shade,0);
                }
                if(crop==2 && j%2==0)
                    m.Round(x,height*.73f,z-.19f,.076f,.068f,.076f,0xcd5029,-1,5);
            }
        }
        // Bamboo A-frames supporting long bean vines at the back of each plot.
        for(int j=0;j<5;j++)
        {
            float x=-3.4f+j*1.7f;
            var top=new Vector3(x,1.96f,3.86f);
            m.Beam(new Vector3(x,-.15f,3.19f),top,.065f,0x998053);
            m.Beam(new Vector3(x,-.15f,4.53f),top,.065f,0xb69a65);
            if(j==4) break;
            m.Beam(top,top+Vector3.right*1.7f,.067f,0xad905b);
            for(int k=0;k<5;k++)
            {
                var vine=top+Vector3.right*(k*.34f);
                m.Beam(vine,vine+new Vector3(0,-2.1f,-.63f),.024f,0x697134);
                for(int l=0;l<4;l++)
                {
                    var p=vine+new Vector3(0,-l*.24f,-l*.073f);
                    var edge=Vector3.right*(.13f+Roll()*.12f);
                    m.Triangle(p-edge,p+edge,p+new Vector3(.08f,-.34f,-.19f),baseColor+random.Next(5)*0x070904);
                }
            }
        }
        var plot=m.Build(transform,"Gulayan",center,canopy);
        plot.localRotation=Quaternion.Euler(0,(index%4)*90,0);
    }

    void PaddyMosaic(System.Random random)
    {
        const float scale=TulayWorld.MapSpread;
        int[] tones={0x99933f,0x768b39,0x586b32,0xab984f,0x838836,0x626d39};
        // Continue the existing field boundaries into the southern and eastern flats.
        void Block(int first,int last,int bottom,int top)
        {
            var m=new TulayDetailMesh();
            for(int i=first;i<=last;i++)
            for(int j=bottom;j<=top;j++)
            {
                float x=(-90+i*22)*scale,z=(-46-j*24)*scale;
                int shade=tones[random.Next(tones.Length)];
                float divide=random.Next(-7,8);
                for(int k=0;k<2;k++)
                {
                    float lo=k==0?-11.83f*scale:divide+.19f;
                    float hi=k==0?divide-.19f:11.83f*scale;
                    float y=z+(lo+hi)*.5f;
                    bool flooded=random.Next(6)==0;
                    if(k==1) shade=tones[random.Next(tones.Length)];
                    m.Box(x,-.07f,y,21.66f*scale,.18f,hi-lo,flooded?0x62766a:shade);
                    for(int r=0;r<22;r++)
                    {
                        float rx=x+(r-10.5f)*1.49f;
                        float h=flooded?.08f:.14f+random.Next(9)*.014f;
                        int c=flooded?0x718647:shade+0x090b04;
                        var a=new Vector3(rx,h,z+lo+.22f);
                        var b=new Vector3(rx,h,z+hi-.22f);
                        var offset=new Vector3(flooded?.13f:.51f,-h,0);
                        m.Panel(a+offset,a,b,b+offset,c,0);
                        offset.x=-offset.x;
                        m.Panel(a,a+offset,b+offset,b,c-0x151809,0);
                    }
                }
                m.Box(x,.04f,z+divide,22*scale,.15f,.38f,0x88713e);
                m.Box(x+10.91f*scale,.02f,z,.28f,.19f,24*scale,0x84713b);
                m.Box(x,.016f,z+11.94f*scale,22*scale,.18f,.34f,0x596332);
            }
            m.Build(transform,"Palayan • irrigation beds",Vector3.zero,canopy);
        }
        Block(-2,6,0,2);
        Block(8,9,-2,2);
        Block(-3,-1,-2,-1);
        // Low green plots just below the approach, visible from the bus stop.
        var terraces=new TulayDetailMesh();
        for(int j=0;j<4;j++)
        {
            float x=40.7f*scale,z=(-27+j*11)*scale;
            int green=j%2==0?0x7e9d39:0x689033;
            terraces.Box(x,-.095f,z,13.2f*scale,.19f,10.76f*scale,green);
            terraces.Box(x,.015f,z+5.44f*scale,13.3f*scale,.21f,.29f,0x887c45);
            for(int k=0;k<34;k++)
            {
                var a=new Vector3(x+(k-16.5f)*.59f,.21f,z-8.2f);
                var b=a+Vector3.forward*16.4f;
                var edge=new Vector3(.26f,-.21f,0);
                terraces.Panel(a+edge,a,b,b+edge,green+0x0e0b02,0);
                edge.x=-edge.x;
                terraces.Panel(a,a+edge,b+edge,b,green-0x121004,0);
            }
        }
        terraces.Build(transform,"Palayan • below the turnoff",Vector3.zero,canopy);
        // Broken belts of trees beyond the fields soften the flat horizon.
        for(int side=0;side<3;side++)
        {
            var m=new TulayDetailMesh();
            for(int i=0;i<104;i++)
            {
                float t=i/103f;
                float depth=random.Next(-8,9)+6*Mathf.Sin(t*21);
                float x=side==0?-236+434*t:side==1?-237+depth:211+depth;
                float z=side==0?-174+depth:-167+210*t;
                float h=6+random.Next(7)+4*Mathf.Sin(t*15+side);
                int col=0x394e31+random.Next(6)*0x050702;
                m.Round(x,h*.34f,z,5.7f,h*.58f,5.6f,col,-1,6);
                m.Round(x+2,h*.68f,z+2,3.7f,h*.44f,4.1f,col+0x131709,-1,5);
            }
            m.Build(transform,"Distant groves",Vector3.zero,canopy);
        }
    }

    void RiverReeds(System.Random random)
    {
        foreach(int bank in new[]{-1,1})
        {
            var m=new TulayDetailMesh();
            for(int i=0;i<86;i++)
            {
                float x=-110+i*1.88f;
                if(random.Next(4)==0) continue;
                float z=49+Mathf.Sin(x*.065f)*3.2f+(Mathf.PerlinNoise(x*.045f,2)-.5f)*2;
                float edge=3.6f+Mathf.Sin(x*.11f+.6f)*1.1f;
                var patch=TulayWorld.MapPosition(new Vector3(x,-.027f,z+bank*(edge+.68f)));
                for(int j=0;j<14;j++)
                {
                    var p=patch+new Vector3(random.Next(-15,16)*.1f,0,random.Next(-6,7)*.1f);
                    float height=random.Next(3,11)*.096f;
                    for(int k=0;k<5;k++)
                    {
                        float a=k*2.4f+j;
                        var tip=p+new Vector3(.24f*Mathf.Cos(a),height,.26f*Mathf.Sin(a));
                        var edgeDir=new Vector3(-Mathf.Sin(a),0,Mathf.Cos(a))*.068f;
                        m.Triangle(p-edgeDir,p+edgeDir,tip,0x607038+random.Next(6)*0x080701);
                    }
                }
            }
            m.Build(transform,"Tambo • riverside reeds",Vector3.zero,canopy);
        }
    }

    // Screen the empty shoulder behind the arrival shot with small bamboo stands.
    void BambooWindbreak(System.Random rng)
    {
        foreach(int side in new[]{-1,1})
        {
            var m=new TulayDetailMesh();
            for(int j=0;j<18;j++)
            {
                float z=-45+j*4.4f;
                if(side<0 && z>14) break;
                float x=side<0?rng.Next(43,51):rng.Next(68,77);
                var root=TulayWorld.MapPosition(new Vector3(x,-.2f,z));
                for(int k=0;k<6;k++)
                {
                    float a=k*2.4f+j;
                    var outwards=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                    var start=root+outwards*.52f;
                    float height=rng.Next(45,96)*.1f;
                    Vector3 Cane(float t) => start+Vector3.up*height*t+outwards*(2*t*t);
                    for(int r=0;r<5;r++)
                    {
                        var tip=Cane((r+1)*.2f);
                        m.Beam(Cane(r*.2f),tip,.086f,r%2==0?0x7e8b42:0x919950);
                        if(r<2) continue;
                        for(int b=0;b<4;b++)
                        {
                            float angle=a+b*1.57f+r*.7f;
                            var dir=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle));
                            var edge=Vector3.Cross(Vector3.up,dir);
                            var end=tip+dir*(.79f+.28f*(b%2))+Vector3.up*.36f;
                            m.Triangle(tip-edge*.047f,tip+edge*.047f,end,0x758536);
                            for(int l=0;l<4;l++)
                            {
                                var p=Vector3.Lerp(tip,end,.25f+l*.23f);
                                var q=p+dir*.53f+edge*(l%2==0?.29f:-.29f)-Vector3.up*(.17f+l*.056f);
                                m.Triangle(p-edge*.13f,p+edge*.13f,q,0x455e29+rng.Next(6)*0x0a0a04);
                            }
                        }
                    }
                }
            }
            m.Build(transform,"Kawayan",Vector3.zero,canopy);
        }
    }

    void ProduceStand()
    {
        var m=new TulayDetailMesh();
        // Across the highway from the bus stop. The counter faces the shoulder.
        var site=TulayWorld.MapPosition(new Vector3(65,-.14f,29));
        foreach(int side in new[]{-1,1})
        {
            m.Box(-1,1.12f,side*2,.09f,2.24f,.09f,0x967449);
            m.Box(1,1.36f,side*2,.09f,2.72f,.09f,0x967449);
            m.Box(-.68f,.42f,side*1.59f,.75f,.84f,.13f,0x77543b);
        }
        for(int i=0;i<11;i++)
        {
            int color=i%2==0?0xc45935:0xefd6a0;
            float z=(i-5)*.43f;
            m.Box(new Vector3(0,2.49f,z),new Vector3(3,.06f,.43f),Quaternion.Euler(0,0,13),color);
            m.Box(-1.45f,2.03f,z,.045f,.28f,.43f,color);
        }
        m.Box(-.68f,.88f,0,1,.11f,3.95f,0x99693b);
        for(int i=0;i<5;i++)
        {
            float z=(i-2)*.76f;
            m.Box(-.68f,1,z,.88f,.15f,.72f,0xc69755);
            for(int j=0;j<9;j++)
                m.Round(-.93f+j%3*.24f,1.12f,z+(j/3-1)*.2f,.106f,.105f,.096f,
                    i%2==0?0xf6a528:0x94a33a,-1,6);
        }
        var stand=m.Build(transform,"Prutasan",site,wardrobe.Paint);
        Solid(stand,new Vector3(-.68f,.55f,0),new Vector3(1,1.1f,3.95f));
    }
}
