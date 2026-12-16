using UnityEngine;
using static UnityEngine.Mathf;

// A separate sculpt in the figure's local frame. The inherited rig still
// drives the tilt and the reaching arm, with no changes to Mark's own mesh.
internal static class TulayRiverStranger
{
    const float Width=.113f, Height=.157f;
    static float Sq(float a) => a*a;
    static float Falloff(float d) => Exp(-d*d);
    static float Oval(float x,float y,float w,float h) => Exp(-Sq(x/w)-Sq(y/h));
    static float Smooth(float from,float to,float x) => SmoothStep(0,1,InverseLerp(from,to,x));

    public static Transform Build(Transform body,Material skin)
    {
        var head=TulayCharacters.FindBone(body,"Head");
        // Shrink only the vertices weighted to the borrowed head. Parent the
        // replacement afterwards, retaining its world size and the head pivot.
        head.localScale*=.005f;
        var mesh=new TulayDetailMesh();
        mesh.Grid(112,96,Surface);
        Eye(mesh,-1);
        Eye(mesh,1);
        Teeth(mesh);
        var face=mesh.Build(body,"Ang estranghero",new Vector3(0,1.61f,.012f),skin);
        face.SetParent(head,true);
        return face;
    }

    // Folded black mantle, with a little of the ship's gold on the fastening.
    public static void Collar(Transform body,Material surface)
    {
        var mantle=new TulayDetailMesh();
        Vector3 Fold(float angle,float v)
        {
            float r=1+.032f*Sin(16*angle+v*2)+.034f*Sin(angle*9);
            float x=Lerp(.29f,.128f,Pow(v,.44f))*Sin(angle)*r;
            float y=Lerp(.63f,1.48f,v)-.077f*Max(Cos(angle),0)*v;
            float z=Lerp(.203f,.129f,v)*Cos(angle)*r;
            return new Vector3(x,y,z);
        }
        mantle.Grid(64,18,(u,v)=>{
            float a=(u-.5f)*PI*2;
            byte c=(byte)(13+6*Cos(a*16+2*v));
            return (Fold(a,v),new Color32(c,(byte)(c+2),(byte)(c+9),0));
        });
        for(int s=-1;s<=1;s+=2)
        {
            for(int i=0;i<15;i++)
            {
                Vector3 Hem(float t) => Fold(s*t*1.54f,.789f+.168f*t)+new Vector3(s*t,0,1-t)*.021f;
                mantle.Beam(Hem(i/15f),Hem((i+1)/15f),.009f,0x956124,142);
            }
        }
        mantle.Round(0,1.239f,.179f,.034f,.044f,.013f,0xb5823c,-1,11,142);
        mantle.Round(0,1.239f,.192f,.02f,.028f,.009f,0x211714);
        mantle.Build(body,"Kuwelyo",Vector3.zero,surface);
    }

    static (Vector3 point,Color32 color) Surface(float u,float v)
    {
        // Concentrate the rings near the front. The skull closes at the back.
        float t=u*2-1, angle=t*1.29f+(PI-1.29f)*t*t*t*t*t;
        float y=v*2-1;
        float radius=Sqrt(Max(0,1-y*y));
        float jaw=1-.175f*Falloff((y+.374f)/.19f)-.077f*Falloff((y+.71f)/.15f)
                    -.067f*Falloff((y-.275f)/.12f)+.032f*Falloff((y+.036f)/.08f)+.038f*y;
        float x=Sin(angle)*radius*jaw;
        float z=.109f*Cos(angle)*radius;
        float front=Smooth(.04f,.57f,Cos(angle));
        float a=Abs(x);
        float rough=PerlinNoise(x*13+19,y*14+7)-.5f;
        float pit=PerlinNoise(x*37+41,y*40+32)-.5f;
        float h=y+.019f*x+.014f*rough+.008f*Sin(x*11);
        x*=1+front*.029f*rough;
        float eye=h-.19f-.16f*(a-.398f);
        float socket=Sqrt(Sq((a-.415f)/.379f)+Sq(eye/.189f))+.08f*rough;
        float brow=h-(.334f+.217f*(a-.27f)-.49f*Sq(a-.49f));
        float socketShade=Smooth(.72f,1.1f,socket);

        // Brow, temples, deep orbital cavities and two folds below each eye.
        float rise=.019f*Oval(a-.397f,brow,.39f,.067f);
        rise-=.036f*Falloff(socket/.82f);
        rise+=.011f*Falloff((socket-1.075f)/.159f);
        rise-=.014f*Oval(a-.83f,h-.16f,.13f,.17f);
        rise+=.024f*Oval(a-.565f,h+.062f,.224f,.104f);
        rise-=.021f*Oval(a-.58f,h+.324f,.175f,.16f);
        rise-=.004f*Oval(a-.44f,eye+.205f+.106f*Sq(a-.39f),.291f,.02f);

        // A narrow bridge with a broken silhouette over the dark nostrils.
        rise+=.023f*Oval(x,h-.081f,.135f,.26f);
        rise+=.039f*Oval(x+.012f,h+.124f,.15f,.11f);
        rise+=.014f*Oval(a-.114f,h+.166f,.058f,.048f);
        float nostril=Oval(a-.086f,h+.196f-.33f*(a-.1f),.051f,.036f);
        rise-=.014f*nostril;
        rise+=.012f*Oval(x,h+.242f,.04f,.062f);
        float crease=a-.176f+(.194f+h)*.815f;
        rise-=.009f*Oval(crease,h+.29f,.038f,.161f);
        rise+=.005f*Oval(crease-.06f,h+.31f,.053f,.17f);

        // The teeth occupy the cavity rather than lying on the surface.
        float lip=h+.521f+.04f*x+.023f*Sin(8*x);
        float opening=Sqrt(Pow(Abs(x)/.372f,2.5f)+Sq(lip/.174f))+.098f*rough;
        float mouth=Smooth(.81f,1.13f,opening);
        rise+=.023f*Oval(x,h+.476f,.49f,.243f);
        rise+=.008f*Falloff((opening-1.07f)/.147f);
        rise-=.061f*(1-mouth);
        rise+=.024f*Oval(x,h+.835f,.277f,.108f);

        // Vertical furrows above the nose and irregular ridges at the jaw.
        float forehead=Smooth(.31f,.408f,h)*(1-Smooth(.47f,.77f,h));
        float ridge=Sin(51*(a-.31f*h)+Sin(18*h+x)*.68f+rough*2);
        float fissure=Pow(Max(0,ridge),5)*forehead*Falloff(a/.46f);
        float tendon=Sin(87*a+27*h+rough*3)*Oval(a-.53f,h+.535f,.16f,.316f);
        rise-=.009f*fissure+.004f*tendon;
        rise+=.0027f*(rough+.46f*pit);
        z+=front*rise;
        float shade=.79f+rough*.44f+pit*.21f-.49f*fissure-.16f*tendon;
        shade-=.23f*Oval(a-.57f,h+.334f,.157f,.155f);
        shade-=.22f*Oval(crease,h+.313f,.049f,.156f);
        shade-=.24f*Falloff((opening-1.09f)/.189f);
        shade-=.18f*Oval(a-.76f,h-.31f,.11f,.26f);
        shade*=Lerp(.018f,1,socketShade*mouth)*(1-Smooth(.13f,.69f,nostril));
        shade=Lerp(.15f,shade,front);
        var color=new Color(Clamp01(shade),Clamp01(shade*.977f),Clamp01(shade*.878f),0);
        return (new Vector3(x*Width,y*Height,z),color);
    }

    static void Eye(TulayDetailMesh mesh,int s)
    {
        float x=s*.0455f, y=.0294f-s*.0019f;
        mesh.Round(x,y,.069f,.0238f,.016f,.019f,0x090a0b,-1,14);
        // Off-centre, cloudy irises. A ragged outer edge disappears into the sockets.
        mesh.Grid(28,9,(u,v)=>{
            float angle=u*PI*2;
            float r=v*(1+.097f*Sin(angle*6+s)+.064f*Cos(9*angle));
            var pos=new Vector3(x+.0118f*r*Cos(angle),y+.0091f*r*Sin(angle),
                                .0905f-.0046f*r*r);
            float dark=Smooth(.23f,.495f,r)*(1-Smooth(.60f,1,r));
            float value=.052f+dark*(.63f+.22f*Sin(angle*17)+.19f*Sin(angle*5));
            value*=(1-Smooth(.82f,1,r))*(.81f+.34f*Cos(angle+s));
            return (pos,new Color(value*.87f,value*.969f,value,1));
        });
        mesh.Round(x+.003f,y+.0032f,.091f,.0016f,.0017f,.0015f,0xe3e3d9,-1,8,255);
    }

    static void Teeth(TulayDetailMesh mesh)
    {
        for(int row=0;row<2;row++)
        for(int index=0;index<9;index++)
        {
            if((index==6 && row==0) || (index==2 && row==1)) continue;
            int i=index-4;
            float x=i*.00855f+(row==0?0:.0011f);
            float w=i==0 || i==-1?.0046f:.00355f;
            float length=(row==0?.0178f:.0118f)+.0038f*Sin(i*7.45f+row);
            float arch=Sq(i*.232f);
            float y=row==0?-.056f-.006f*arch:-.103f+.009f*arch;
            float z=(row==0?.103f:.084f)-.022f*arch;
            int sign=row==0?-1:1;
            float lean=.002f*Sin(i*2.2f);
            mesh.Grid(8,6,(u,v)=>{
                float size=1-.16f*v-.84f*Pow(v,9);
                float a=PI*2*u;
                var p=new Vector3(x+lean*v+w*size*Cos(a),y+sign*Min(v*1.146f,1)*length,
                    z+.0047f*size*Sin(a)-.002f*v);
                float c=(.22f+.71f*Smooth(.06f,.68f,v)-.08f*Cos(i*4))*(row==0?1:.33f);
                return (p,new Color(c,c*.945f,c*.77f,.5f));
            });
        }
    }
}
