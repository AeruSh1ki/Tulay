using UnityEngine;

public partial class TulayGame
{
    void LaySupper()
    {
        var m=new TulayDetailMesh();
        foreach(int s in new[]{-1,1})
        {
            m.Round(s*2.55f,.46f,1,.31f,.05f,.31f,0x905936,1);
            for(int k=-1;k<=1;k+=2)
            {
                m.Box(k*1.82f,.313f,1+s*.98f,.18f,.31f,.315f,0x614029);
                for(int l=-1;l<=1;l+=2) m.Box(2.55f*s+k*.152f,.29f,1+l*.15f,.067f,.31f,.067f,0x624331);
            }
        }

        AddMealFood(m);
        m.Build(transform,"Salu-salo",Bebe,wardrobe.Paint);
    }

    static void AddMealFood(TulayDetailMesh m)
    {
        for(int i=0;i<10;i++)
        {
            float x=(i-4.5f)*.364f;
            // Overlapping banana leaves, centre ribs and an uneven line of rice.
            float y=.889f+i*.001f;
            m.Round(x,y,1,.237f,.008f,.743f,i%2==0?0x527732:0x638740,1,12,0,i%2==0?-6:5);
            m.Box(x,y+.009f,1,.013f,.007f,1.395f,0x9da653);
            for(int s=-1;s<=1;s+=2)
            {
                float z=1+s*.36f;
                m.Round(x,.948f,z,.193f,.073f,.117f,0xf4e1b7);
                for(int j=-2;j<=2;j++)
                    m.Round(x+j*.067f,.997f,z+.041f*Mathf.Cos(j*5+i),.061f,.027f,.049f,
                        j%2==0?0xffedcc:0xdbbf90,-1,6);
                if (i%2==0)
                {
                    float glass=x+.102f*s;
                    m.Round(glass,.983f,1+s*.608f,.052f,.085f,.052f,i%4==0?0x408587:0xb45932,1.18f);
                    m.Round(glass,1.069f,1+s*.608f,.055f,.004f,.055f,0x402322,1);
                }
            }
        }
        for(int i=-2;i<=2;i++)
        {
            float x=i*.7f;
            // Charred fish, calamansi, tomato and cucumber.
            m.Round(x,.965f,1,.237f,.067f,.092f,0xa45c2c);
            m.Triangle(new Vector3(x+.164f,.974f,1),new Vector3(x+.315f,.984f,1.084f),
                new Vector3(x+.315f,.984f,.916f),0x884227);
            m.Round(x-.172f,1.01f,1,.016f,.012f,.016f,0x322221);
            for(int k=-2;k<=2;k++)
                m.Box(x+.054f*k,1.032f-.004f*k*k,1,.018f,.011f,.118f,0x562a18,24);
            for(int s=-1;s<=1;s+=2)
            {
                m.Round(x+.27f*s,.954f,1+s*.145f,.06f,.057f,.06f,0x9da331);
                m.Round(x-.065f,.935f,1+s*.165f,.079f,.03f,.079f,0xe3522d,1);
                m.Round(x+.074f,.931f,1+s*.165f,.068f,.025f,.068f,0x4a712b,1);
                m.Round(x+.074f,.958f,1+s*.165f,.056f,.004f,.056f,0xc1cc79,1);
            }
        }
        foreach(int s in new[]{-1,1})
        {
            m.Round(1.78f*s,.945f,1,.111f,.052f,.111f,0xd1c5a2,1.23f);
            m.Round(1.78f*s,.999f,1,.12f,.004f,.12f,0x522912,1);
        }
    }
}
