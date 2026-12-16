using UnityEngine;

internal static class TulayCoachwork
{
    const int Glass=0x25404a, Seal=0x20262a, Steel=0xa49e90, Amber=0xef8c29;

    // Wheel axis is local Y before mounting. Face the hub details outwards.
    internal static TulayDetailMesh Wheel(float radius,float halfWidth,int side,bool utility)
    {
        var m=new TulayDetailMesh();
        float face=-side*halfWidth;
        m.Round(0,0,0,radius,halfWidth*.85f,radius,0x242429,1,20);
        m.Round(0,face*.82f,0,radius,.18f*halfWidth,radius,0x343438,1,20);
        m.Round(0,face,0,radius*.65f,.012f,radius*.65f,Steel,1,16);
        m.Round(0,face*1.08f,0,radius*.52f,.012f,radius*.52f,0x403e3c,1,16);
        int count=utility?8:5;
        for(int i=0;i<count;i++)
        {
            float angle=360f*i/count;
            var rotation=Quaternion.Euler(0,angle,0);
            var point=rotation*new Vector3(0,face*1.18f,radius*.36f);
            m.Box(point,new Vector3(radius*.14f,.022f,radius*.42f),rotation,utility?0x908d83:0xcac6bc);
        }
        m.Round(0,face*1.24f,0,radius*.19f,.025f,radius*.19f,Steel,1,10);
        return m;
    }

    internal static TulayDetailMesh Car(bool pickup,int paint,float axle)
    {
        var m=new TulayDetailMesh();
        float belt=pickup?.98f:.84f;
        float roof=pickup?1.64f:1.41f;
        float rear=pickup?-.58f:-1.59f;
        float pillar=pickup?-.5f:-.92f;
        // Chamfered corners, shoulder line and sloping bonnet.
        float[] stations={-2.15f,-1.92f,-1.34f,1.12f,1.91f,2.15f};
        float[] widths={.77f,.9f,.91f,.91f,.88f,.74f};
        float[] heights={belt-.06f,belt,belt,belt,belt-.065f,belt-.13f};
        for(int i=0;i<stations.Length-1;i++)
        {
            Vector3 Edge(int k,int side,float inset,float y) =>
                new Vector3(side*(widths[k]-inset),y,stations[k]);
            int j=i+1;
            m.Panel(Edge(i,-1,.07f,heights[i]),Edge(j,-1,.07f,heights[j]),
                Edge(j,1,.07f,heights[j]),Edge(i,1,.07f,heights[i]),paint,0);
            foreach(int s in new[]{-1,1})
            {
                var a=Edge(i,s,0,heights[i]-.09f);
                var b=Edge(j,s,0,heights[j]-.09f);
                var c=Edge(i,s,.07f,heights[i]);
                var d=Edge(j,s,.07f,heights[j]);
                m.Panel(a,b,d,c,paint+0x100e09,0);
                m.Panel(a,Edge(i,s,.02f,.29f),Edge(j,s,.02f,.29f),b,paint,0);
            }
        }
        m.Box(0,.31f,0,1.55f,.14f,4.13f,Seal);
        m.Box(0,(belt+.13f)*.5f,2.136f,1.48f,belt-.39f,.035f,paint);
        m.Box(0,(belt+.2f)*.5f,-2.136f,1.54f,belt-.32f,.035f,paint);
        m.Box(0,roof,(pillar+.54f)/2,1.41f,.09f,.59f-pillar,paint);
        foreach(int s in new[]{-1,1})
        {
            var a=new Vector3(s*.8f,belt,rear);
            var b=new Vector3(s*.68f,roof,pillar);
            var c=new Vector3(s*.68f,roof,.54f);
            var d=new Vector3(s*.8f,belt,1.12f);
            m.Panel(a,b,c,d,Glass,0);
            m.Beam(a,b,pickup?.09f:.14f,paint);
            m.Beam(c,d,.065f,paint);
            m.Beam(a,d,.035f,Steel);
            m.Beam(b,c,.056f,paint);
            m.Beam(Vector3.Lerp(b,a,.2f),Vector3.Lerp(c,d,.2f),.023f,0x54717a);
            if (!pickup) m.Beam(new Vector3(s*.8f,belt,-.18f),new Vector3(s*.68f,roof,-.18f),.075f,Seal);
            m.Box(s*.915f,.45f,0,.04f,.058f,1.9f,Seal);
            m.Box(s*.917f,belt-.18f,-.04f,.03f,.041f,.173f,Steel);
            m.Box(s*.923f,belt+.067f,.79f,.25f,.115f,.15f,paint);
            m.Box(s*.925f,belt+.067f,.71f,.19f,.077f,.019f,0x7294a0);
            foreach(int end in new[]{-1,1})
            {
                float z=end*axle;
                for(int k=0;k<10;k++)
                {
                    Vector3 Arch(int n) => new Vector3(s*.913f,.32f+.38f*Mathf.Sin(n*Mathf.PI/10),
                        z+.394f*Mathf.Cos(n*Mathf.PI/10));
                    m.Beam(Arch(k),Arch(k+1),.053f,pickup?Seal:paint);
                }
            }
            m.Box(s*.57f,belt-.245f,2.165f,.353f,.143f,.05f,0xffebbd,0,184);
            m.Box(s*.747f,belt-.245f,2.158f,.068f,.14f,.05f,Amber);
            m.Box(s*.605f,belt-.192f,-2.164f,.298f,.18f,.042f,0xb32619,0,114);
            m.Box(s*.605f,belt-.229f,-2.19f,.26f,.031f,.018f,Amber);
            m.Box(0,.34f,s*2.154f,1.61f,.125f,.107f,pickup?Steel:Seal);
            m.Box(0,.42f,s*2.21f,.42f,.12f,.024f,0xe2dbc4);
        }
        void GlassPanel(float z,float top)
        {
            m.Panel(new Vector3(-.8f,belt,z),new Vector3(-.68f,roof,top),
                new Vector3(.68f,roof,top),new Vector3(.8f,belt,z),0x395562,0);
        }
        GlassPanel(1.12f,.54f);
        GlassPanel(rear,pillar);
        m.Box(0,belt-.258f,2.164f,.78f,.19f,.043f,Seal);
        for(int i=0;i<3;i++) m.Box(0,belt-.32f+i*.06f,2.19f,.723f,.016f,.014f,Steel);
        if (pickup)
        {
            m.Box(0,belt+.008f,-1.306f,1.58f,.022f,1.42f,0x37383a);
            foreach(int s in new[]{-1,1})
            {
                m.Box(.82f*s,belt+.07f,-1.36f,.12f,.19f,1.54f,paint);
                m.Box(.82f*s,belt+.176f,-1.36f,.133f,.024f,1.54f,Seal);
                m.Beam(new Vector3(.72f*s,belt,-1.21f),new Vector3(.72f*s,roof,-.65f),.055f,Steel);
            }
            m.Box(0,roof,-.65f,1.48f,.055f,.055f,Steel);
            m.Box(0,belt+.032f,-2.085f,1.57f,.23f,.105f,paint);
            m.Box(0,belt+.04f,-2.151f,.24f,.06f,.03f,Seal);
        }
        return m;
    }
}
