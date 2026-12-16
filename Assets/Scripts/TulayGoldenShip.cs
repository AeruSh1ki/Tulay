using UnityEngine;
using static UnityEngine.Mathf;

// Local X runs from the bow to the stern. Both sides of the ship are built,
// so the camera can move around the rig and see between the layers of canvas.
internal sealed class TulayGoldenShip
{
    const int Brass=0xe7a245, Gilt=0xffc96b, Bronze=0x9a541e;
    const int Oak=0x37221e, Rope=0x765134, Cord=0x47322a;
    const byte Metal=145, Flame=255;
    readonly TulayDetailMesh hull=new();
    readonly TulayDetailMesh rig=new();
    readonly TulayDetailMesh canvas=new();
    readonly TulayDetailMesh halos=new();

    static Color32 Paint(int rgb,byte finish=0) =>
        new((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,finish);

    public Transform Build(Transform parent,Vector3 at,Material surface,Material fabric,Material light)
    {
        Vessel();
        Figurehead();
        Mast(-1.74f,16.46f,1);
        Mast(4.18f,14.96f,.85f);
        Stays();
        var root=hull.Build(parent,"Barkong ginto",at,surface);
        rig.Build(root,"Mga palo at lubid",Vector3.zero,surface);
        canvas.Build(root,"Mga layag",Vector3.zero,fabric);
        var glow=halos.Build(root,"Sinag ng mga parol",Vector3.zero,light);
        glow.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        return root;
    }

    static float Height(float x) =>
        1.87f+.43f*Pow(x/10,2)+1.05f*Pow(Max(0,-x*.1f),5)+.48f*Pow(Max(0,x*.1f),6);

    static Vector3 Side(float x,int s,float t)
    {
        float bow=Clamp01((x+10)/7);
        float width=2.34f*Pow(Sin(bow*PI*.5f),.77f)*(1-.26f*Pow(Max(0,x*.1f),4));
        float bottom=Pow(1-t,2);
        return new Vector3(x+bottom*(x<0?.74f:-.66f),
            Lerp(-.69f,Height(x),t),s*(.018f+width*(1-.51f*bottom)));
    }

    static Vector3 Rail(float x,int s,float lift=0) => Side(x,s,1)+Vector3.up*lift;

    void Vessel()
    {
        int[] boards={0x120f18,0x17151b,0x292128,0x201c22,0x241c23,0x18131c,0x282328,0x17151c};
        for(int s=-1;s<=1;s+=2)
        {
            for(int j=0;j<boards.Length;j++)
            {
                int wood=boards[j];
                hull.Grid(36,1,(u,v)=>(Side(20*u-10,s,(j+v)/boards.Length),Paint(wood)));
            }
            for(int j=0;j<36;j++)
            {
                float a=20*j/36f-10,b=20*(j+1)/36f-10;
                void Band(float y,float size,int tint)
                {
                    var off=Vector3.forward*s*.018f;
                    hull.Beam(Side(a,s,y)+off,Side(b,s,y)+off,size,tint,Metal);
                }
                Band(.29f,.057f,Bronze);
                Band(.63f,.069f,Brass);
                Band(.93f,.047f,Brass);
                Band(1,.11f,Gilt);
                hull.Beam(Rail(a,s,.37f),Rail(b,s,.37f),.045f,Gilt,Metal);
                hull.Beam(Rail(a,s),Rail(a,s,.37f),.048f,Brass,Metal);
            }

            for(int j=0;j<8;j++)
            {
                float x=-5.94f+j*1.68f;
                var p=Side(x,s,.78f);
                float z=p.z+s*.084f;
                hull.Box(p.x,p.y,z,.37f,.434f,.13f,0x6c3918,0,Metal);
                hull.Box(p.x,p.y,z+s*.075f,.265f,.331f,.035f,0xffac3a,0,Flame);
                hull.Box(p.x,p.y,z+s*.099f,.026f,.35f,.035f,Bronze);
                if(s<0) Halo(new Vector3(p.x,p.y,z-.14f),.78f);
            }

            // Swept gilded trails above the waterline, with small curling vine ends.
            foreach(float x in new[]{-7.3f,-3.4f,1.61f,6.73f})
            for(int sign=-1;sign<=1;sign+=2)
            {
                Vector3 Point(float t)
                {
                    float angle=t*5.67f;
                    float r=1-.84f*t;
                    float px=x+sign*(.54f-.51f*Cos(angle)*r);
                    return Side(px,s,.781f+.095f*Sin(angle)*r)+Vector3.forward*(s*.086f);
                }
                for(int j=0;j<10;j++) hull.Beam(Point(j/10f),Point((j+1)/10f),.032f,Gilt,Metal);
            }

            foreach(float x in new[]{-8.91f,-8.16f,-5.69f,-.53f,1.62f,5.94f})
                Lantern(Rail(x,s,.37f),s<0);
            // Raised stern gallery, fitted to the changing beam of the hull.
            for(int i=0;i<5;i++)
            {
                float x=7.08f+i*.579f;
                float z=Rail(x,s).z;
                hull.Box(x,2.69f,z,.648f,1.55f,.21f,Oak);
                hull.Box(x,2.746f,z+s*.13f,.394f,.733f,.043f,0xffb34f,0,Flame);
                hull.Round(x,3.092f,z+s*.13f,.196f,.205f,.036f,0xffd17a,-1,8,Flame);
                hull.Box(x,2.77f,z+s*.177f,.034f,.926f,.037f,Bronze);
                hull.Box(x,2.82f,z+s*.174f,.421f,.039f,.056f,Bronze);
                hull.Box(x-.278f,2.78f,z+s*.19f,.078f,1.35f,.097f,Gilt,0,Metal);
                if(s<0) Halo(new Vector3(x,2.84f,z-.25f),.96f);
            }
            for(int i=0;i<6;i++)
            {
                float x=6.8f+i*.622f;
                var p=new Vector3(x,3.56f,Rail(x,s).z);
                hull.Beam(p,p+Vector3.up*.34f,.045f,Gilt,Metal);
                if(i%2==1) Lantern(p+Vector3.up*.34f,s<0);
            }
            hull.Beam(new Vector3(6.73f,3.91f,2.36f*s),new Vector3(10,3.91f,1.76f*s),.077f,Brass,Metal);
            foreach(float y in new[]{2.26f,3.36f,3.52f})
                hull.Beam(new Vector3(6.72f,y,s*2.52f),new Vector3(10,y,s*1.94f),.105f,Brass,Metal);
        }
        hull.Grid(38,3,(u,v)=>(Vector3.Lerp(Rail(20*u-10,-1),Rail(20*u-10,1),v),Paint(0x654126)));
        hull.Grid(2,8,(u,v)=>(Vector3.Lerp(Side(10,-1,v),Side(10,1,v),u),Paint(0x221b1b)));
        hull.Box(8.39f,2.98f,0,3.23f,1.06f,3.55f,0x251a1c);
        hull.Box(8.39f,3.51f,0,3.32f,.13f,3.85f,Bronze,0,Metal);
        hull.Box(10,3.49f,0,.09f,.1f,3.88f,Gilt,0,Metal);
        for(int i=-2;i<=2;i++)
        {
            hull.Box(10.02f,3,i*.62f,.062f,.67f,.39f,0xffc968,0,Flame);
            hull.Box(10.07f,3,i*.62f,.042f,.68f,.04f,Oak);
        }
        for(int i=-3;i<=3;i++) hull.Box(i*1.49f,2.03f,0,.24f,.24f,3.97f,Oak);
    }

    void Halo(Vector3 center,float radius)
    {
        halos.Grid(1,1,(u,v)=>(center+new Vector3((u-.5f)*radius*2,(v-.5f)*radius*2,0),
                               Paint(0xff9e35,255)));
    }

    void Lantern(Vector3 p,bool light)
    {
        hull.Beam(p,p+Vector3.up*.31f,.055f,Brass,Metal);
        p.y+=.42f;
        hull.Round(p.x,p.y,p.z,.107f,.17f,.107f,0xffedb2,1.18f,6,Flame);
        hull.Round(p.x,p.y+.242f,p.z,.157f,.095f,.157f,Brass,.035f,6,Metal);
        hull.Box(p.x,p.y-.174f,p.z,.241f,.059f,.247f,Brass,0,Metal);
        if(light) Halo(p-Vector3.forward*.167f,1.12f);
    }

    void Figurehead()
    {
        // A curved tube forms the S of the swan's neck, from breast to crown.
        Vector3 Neck(float t)
        {
            float i=1-t;
            return new Vector3(-10.42f,3.08f,0)*(i*i*i)+new Vector3(-11.81f,3.4f,0)*(3*i*i*t)
                +new Vector3(-10.23f,4.64f,0)*(3*i*t*t)+new Vector3(-11.17f,4.58f,0)*(t*t*t);
        }
        hull.Grid(12,22,(u,v)=>{
            var tangent=(Neck(v+.005f)-Neck(v-.005f)).normalized;
            var normal=Vector3.Cross(Vector3.forward,tangent);
            float angle=u*2*PI;
            float r=.094f+.22f*Pow(1-v,3)+.067f*Pow(v,8);
            return (Neck(v)+(Cos(angle)*normal+Sin(angle)*Vector3.forward)*r,Paint(Gilt,Metal));
        });
        void Gild(Vector3 center,Vector3 radii)
        {
            hull.Grid(20,10,(u,v)=>{
                float a=2*PI*u, b=PI*(v-.5f);
                var d=new Vector3(Cos(b)*Cos(a),Sin(b),Cos(b)*Sin(a));
                return (center+Vector3.Scale(radii,d),Paint(Gilt,Metal));
            });
        }
        Gild(new Vector3(-11.19f,4.56f,0),new Vector3(.221f,.157f,.176f));
        hull.Grid(9,5,(u,v)=>{
            float a=2*PI*u;
            return (new Vector3(-11.32f-.36f*v,4.52f-.185f*v+.062f*Cos(a)*(1-.85f*v),
                                .104f*Sin(a)*(1-.94f*v)),Paint(0x9f5c20,Metal));
        });
        Gild(new Vector3(-10.03f,3.05f,0),new Vector3(.89f,.476f,.539f));
        // Sweep the gilding down from the breast into the stem.
        hull.Grid(14,18,(u,v)=>{
            float a=2*PI*u,r=.025f+.176f*v*v;
            return (new Vector3(-9.54f-.48f*v-.29f*Pow(v,4)+r*Cos(a),
                .17f+2.81f*v,r*1.09f*Sin(a)),Paint(Brass,Metal));
        });
        for(int s=-1;s<=1;s+=2)
        {
            hull.Round(-11.24f,4.59f,s*.162f,.043f,.046f,.026f,0x181215);
            // Individual swept feathers project over the bow on both sides.
            for(int i=0;i<8;i++)
            {
                int k=i;
                hull.Grid(12,4,(u,v)=>{
                    float x=-10.49f+(.95f+.173f*k)*u;
                    float y=3.12f+.06f*k+.45f*Sin(u*2.67f)-.55f*u+.21f*u*u;
                    float w=Sin(PI*u)*.127f;
                    float z=.39f+.097f*k*u+.137f*Sin(PI*v)*Sin(PI*u);
                    return (new Vector3(x,y+w*(v*2-1),s*z),Paint(k%2==0?Brass:Gilt,Metal));
                });
            }
        }
        rig.Beam(new Vector3(-9.19f,3.39f,0),new Vector3(-15.91f,7.11f,0),.151f,Oak);
        rig.Beam(new Vector3(-9.19f,3.468f,0),new Vector3(-15.91f,7.187f,0),.049f,Brass,Metal);
        rig.Beam(new Vector3(-15.76f,7.1f,0),new Vector3(-16.28f,7.37f,0),.096f,Gilt,Metal);
    }

    void Line(Vector3 a,Vector3 b,float sag=.032f,float width=.027f,int color=Rope)
    {
        int pieces=sag>.09f?6:2;
        var last=a;
        for(int j=1;j<=pieces;j++)
        {
            float t=(float)j/pieces;
            var p=Vector3.Lerp(a,b,t)-Vector3.up*(4*t*(1-t)*sag);
            rig.Beam(last,p,width,color);
            last=p;
        }
    }

    void Mast(float x,float top,float scale)
    {
        var p=new Vector3(x,top,0);
        rig.Round(x,(top+2)*.5f,0,.19f,(top-2)*.5f,.19f,Oak,.38f,10);
        rig.Beam(new Vector3(x,2,-.165f),p-Vector3.forward*.055f,.04f,Brass,Metal);
        rig.Round(x,top+.09f,0,.145f,.199f,.145f,Gilt,-1,10,Metal);
        rig.Round(x,top+.39f,0,.051f,.174f,.051f,Gilt,.025f,7,Metal);

        // Four stacked yards braced diagonally across the ship, with a curved
        // foot and a bulging belly on each panel. UVs pin the fabric at the spars.
        float[] heights={.349f,.557f,.731f,.873f,.991f};
        for(int k=0;k<4;k++)
        {
            float bottom=(top-.87f)*heights[k], upper=(top-.87f)*heights[k+1];
            float span=(5.22f-.76f*k)*scale;
            var axis=new Vector3(.875f,.098f,.412f).normalized;
            var center=new Vector3(x,upper,0);
            rig.Beam(center-axis*(span+.38f),center+axis*(span+.38f),.051f,Gilt,Metal);
            if(k==3)
            {
                Line(p,center-axis*span,0,.022f,Brass);
                Line(p,center+axis*span,0,.022f,Brass);
            }
            if(k==1 || k==2)
            {
                rig.Round(x,upper+.34f,0,.459f,.107f,.459f,Oak,1.27f,10);
                rig.Round(x,upper+.445f,0,.61f,.034f,.61f,Brass,1,10,Metal);
            }
            Vector3 Sheet(float u,float v)
            {
                float a=2*u-1,b=Sin(v*PI),arch=1-a*a;
                float half=span*(1+.17f*(1-v)-.059f*b);
                float swell=arch*.16f+b*(.69f+.48f*arch);
                return new Vector3(x,Lerp(bottom,upper-.041f,v)+arch*Lerp(.623f,.013f,v),0)
                    +axis*(a*half)+new Vector3(-.39f,.035f,-.91f)*swell;
            }
            canvas.Grid(24,9,(u,v)=>(Sheet(u,v),Paint(0xffdd97,0)));
            Line(Sheet(0,0),Sheet(0,1),.073f);
            Line(Sheet(1,0),Sheet(1,1),.073f);
            for(int i=0;i<16;i++)
            {
                float u=i/16f,v=(i+1)/16f;
                rig.Beam(Sheet(u,0),Sheet(v,0),.032f,Bronze,Metal);
            }
        }
        for(int s=-1;s<=1;s+=2)
        {
            var left=Rail(x-1.04f,s,.1f);
            var right=Rail(x+1.22f,s,.1f);
            // Terminate the rope ladders below the billowing courses.
            var cleat=new Vector3(x,top*.351f,s*.13f);
            for(int k=0;k<=5;k++)
                Line(Vector3.Lerp(left,right,k/5f),cleat,0,.028f,Cord);
            for(int j=1;j<=9;j++)
            {
                float f=j/11f;
                rig.Beam(Vector3.Lerp(left,cleat,f),Vector3.Lerp(right,cleat,f),.026f,Cord);
            }
            Line(Rail(x-2.65f,s,.26f),cleat,.09f);
            Line(Rail(x+3.19f,s,.26f),cleat,.1f);
            Line(cleat,p,.035f);
        }
    }

    void Stays()
    {
        var prow=new Vector3(-16.14f,7.28f,0);
        var top=new Vector3(-1.74f,16.46f,0);
        Line(prow,top,.12f,.028f,Brass);
        Line(prow,new Vector3(-9.72f,2.95f,0),.643f);
        Line(top,new Vector3(4.18f,14.96f,0),.34f);
        Line(new Vector3(4.18f,14.96f,0),Rail(9.86f,1),.32f);
        for(int i=0;i<2;i++)
        {
            var a=i==0?new Vector3(-14.45f,7.17f,0):new Vector3(-11.69f,5.84f,0);
            var b=i==0?new Vector3(-4.15f,14.22f,0):new Vector3(-3.56f,12.36f,0);
            var c=i==0?new Vector3(-8.66f,7.69f,-.04f):new Vector3(-6.87f,5.33f,-.15f);
            Line(a,b,0,.026f,Brass);
            Line(a,top,.14f);
            Line(a,new Vector3(a.x,7.06f-(a.x+15.91f)*.554f,0),0,.028f,Brass);
            Line(c,Rail(-8,-1),.13f);
            canvas.Grid(19,12,(u,v)=>{
                var foot=Vector3.Lerp(a,c,u)+Vector3.up*(.71f*Sin(u*PI));
                var pt=Vector3.Lerp(foot,b,v);
                float air=Sin(PI*u)*Sin(PI*(v*.84f+.16f));
                pt+=new Vector3(-.35f,0,-1.26f)*air;
                pt.x-=.76f*Sin(v*PI)*u;
                return (pt,Paint(0xffdc9a,55));
            });
        }
        // Set the spanker off the far quarter so the lowest square sail
        // stays in front of it, even at the crest of each wind gust.
        var corner=new Vector3(11.05f,10.08f,4.19f);
        var heel=new Vector3(12.68f,4.94f,4.49f);
        var gaff=new Vector3(4.25f,8.34f,.3f);
        var boom=new Vector3(4.41f,4.18f,.3f);
        rig.Beam(gaff,corner,.062f,Brass,Metal);
        rig.Beam(boom,heel,.084f,Bronze,Metal);
        Line(corner,new Vector3(4.18f,14.96f,0),.24f);
        Line(heel,Rail(9,1),.36f);
        canvas.Grid(19,12,(u,v)=>{
            var pt=Vector3.Lerp(Vector3.Lerp(boom,heel,u),Vector3.Lerp(gaff,corner,u),v);
            pt.z+=Sin(PI*u)*Sin(PI*v)*.88f;
            pt.x-=Sin(PI*v)*.35f;
            pt.y+=Sin(PI*u)*(1-v)*.51f;
            return (pt,Paint(0xffcf86,100));
        });
    }
}
