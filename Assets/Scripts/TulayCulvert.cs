using UnityEngine;

public partial class TulayGame
{
    Material runoff;
    AudioSource inletSound, outletSound;

    void BuildCulvert()
    {
        const float x=43*TulayWorld.MapSpread;
        var inlet=new Vector3(x,.19f,28.12f*BankScale);
        var outlet=new Vector3(x,.14f,39.63f*BankScale);
        runoff=new Material(Resources.Load<Shader>("TulayRunoff"));
        inletSound=DrainMouth(inlet,-1);
        outletSound=DrainMouth(outlet,1);
        DrainChannel(inlet,false);
        DrainChannel(outlet,true);
        UpdateDrainage();
    }

    AudioSource DrainMouth(Vector3 lip,int direction)
    {
        var mesh=new TulayDetailMesh();
        const float radius=.57f;
        Vector3 Face(float x,float y,float depth) => new Vector3(x,y+radius,direction*depth);
        Vector3 Circle(float angle,float r,float depth) =>
            Face(Mathf.Cos(angle)*r,Mathf.Sin(angle)*r,depth);
        Vector3 Edge(float angle)
        {
            float x=Mathf.Cos(angle), y=Mathf.Sin(angle);
            float distance=Mathf.Min(1.04f/Mathf.Abs(x),.84f/Mathf.Abs(y));
            return Face(x*distance,y*distance,0);
        }
        // Split the concrete face at its corners so the pipe has a continuous rim.
        float corner=Mathf.Atan2(.84f,1.04f);
        float[] corners={-corner,corner,Mathf.PI-corner,Mathf.PI+corner,2*Mathf.PI-corner};
        for(int i=0;i<32;i++)
        {
            float Angle(int j) => Mathf.Lerp(corners[i/8],corners[i/8+1],(i%8+j)/8f);
            float a=Angle(0), b=Angle(1);
            int stone=0x918e80+(i%3)*0x030302;
            mesh.Panel(Edge(a),Edge(b),Circle(b,.69f,0),Circle(a,.69f,0),stone,0);
            mesh.Panel(Circle(a,.69f,0),Circle(b,.69f,0),Circle(b,.66f,.096f),Circle(a,.66f,.096f),0x777366,0);
            mesh.Panel(Circle(a,.66f,.096f),Circle(b,.66f,.096f),Circle(b,radius,.096f),Circle(a,radius,.096f),0xb9b3a0,0);
            mesh.Panel(Circle(a,radius,.096f),Circle(b,radius,.096f),Circle(b,radius,-.23f),Circle(a,radius,-.23f),0x373933,0);
            mesh.Triangle(Face(0,0,-.23f),Circle(a,radius,-.23f),Circle(b,radius,-.23f),0x0d1011);
        }
        mesh.Box(0,.54f,-direction*1.44f,2.08f,1.78f,2.4f,0x77766b);
        mesh.Box(0,1.42f,-direction*1.27f,2.18f,.14f,2.68f,0xa29e8e);
        foreach(int side in new[]{-1,1})
        {
            mesh.Box(side*.95f,.55f,-direction*.17f,.18f,1.7f,.33f,0x888578);
            for(int i=0;i<8;i++)
            {
                float height=1.24f-.085f*i;
                mesh.Box(side*(.82f+.041f*i),height*.5f-.36f,direction*(.11f+i*.21f),
                    .21f,height,.22f,0x858273);
            }
            mesh.Beam(new Vector3(side*.82f,.927f,0),new Vector3(side*1.14f,.25f,direction*1.68f),.22f,0xaaa58e);
            for(int i=0;i<6;i++)
                mesh.Round(side*(.8f+.04f*i),.12f+i*.028f,.017f*direction,.05f,.13f,.023f,0x565b32,-1,6);
        }
        var root=mesh.Build(transform,direction<0?"Village drain inlet":"Riprap outfall",lip,wardrobe.Paint);
        Solid(root,new Vector3(0,.55f,-direction*1.3f),new Vector3(2.08f,1.85f,2.6f));
        foreach(int side in new[]{-1,1})
            Solid(root,new Vector3(side*.98f,.12f,direction*.83f),new Vector3(.29f,.85f,1.66f));
        var source=root.gameObject.AddComponent<AudioSource>();
        source.clip=riverClip;
        source.spatialBlend=1;
        source.loop=true;
        source.rolloffMode=AudioRolloffMode.Linear;
        source.minDistance=1.3f;
        source.maxDistance=13;
        source.volume=0;
        source.Play();
        return source;
    }

    void DrainChannel(Vector3 lip,bool outflow)
    {
        var stream=new TulayDetailMesh();
        var stones=new TulayDetailMesh();
        var random=new System.Random(outflow?231:178);
        float Roll() => (float)random.NextDouble();
        Vector3 PathPoint(float u)
        {
            if(!outflow)
            {
                float t=1-u;
                return new Vector3(-10*t*t*t,.07f+.058f*t,-.19f-1.99f*(1-Mathf.Pow(1-t,5)));
            }
            float drop=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.055f,.17f,u));
            return new Vector3(1.12f*Mathf.Sin(7*u)*drop,.068f-drop*(.145f+.061f*u),-.18f+14.2f*u);
        }
        Vector3 Edge(float u,float side)
        {
            Vector3 along=PathPoint(u+.001f)-PathPoint(u-.001f);
            var across=Vector3.Cross(Vector3.up,along).normalized;
            float width=outflow ? .36f+.36f*u+.07f*Mathf.Sin(15*u) : .38f-.24f*Mathf.Pow(1-u,6);
            return PathPoint(u)+across*(side*width);
        }
        stream.Grid(72,6,(u,v)=>(Edge(u,v*2-1),new Color32(255,255,255,outflow?(byte)255:(byte)0)));
        foreach(int side in new[]{-1,1})
        for(int i=0;i<64;i++)
        {
            float u=i/64f, v=(i+1)/64f;
            if(outflow && u>.91f) break;
            Vector3 Bed(float t,float offset,float height) => Edge(t,side*offset)+Vector3.up*height;
            stones.Panel(Bed(u,.72f,-.055f),Bed(v,.72f,-.055f),Bed(v,1.35f,.065f),Bed(u,1.35f,.065f),0x655844,0);
            stones.Panel(Bed(u,1.35f,.065f),Bed(v,1.35f,.065f),Bed(v,2.25f,-.56f),Bed(u,2.25f,-.56f),0x756345,0);
            var rock=Bed(u,1.25f+Roll()*.37f,.03f);
            float r=.066f+Roll()*.124f;
            stones.Round(rock.x,rock.y,rock.z,r,r*.68f,r*1.17f,i%4==0?0x62663c:0x807462,-1,5);
        }
        stones.Build(transform,"Drainage stones",lip,wardrobe.Paint);
        var surface=stream.Build(transform,"Runoff",lip,runoff);
        surface.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    void UpdateDrainage()
    {
        float volume=effectsVolume*(.12f+.48f*rainAmount);
        if(inletSound.gameObject.activeInHierarchy && !inletSound.isPlaying && !AudioListener.pause)
        {
            inletSound.Play();
            outletSound.Play();
        }
        inletSound.volume=volume*.65f;
        outletSound.volume=volume;
        inletSound.pitch=.85f+.25f*rainAmount;
        outletSound.pitch=1.17f+.29f*rainAmount;
    }
}
