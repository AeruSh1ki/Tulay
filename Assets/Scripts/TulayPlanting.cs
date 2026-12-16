using UnityEngine;

public partial class TulayGame
{
    Texture2D foliageGrain;

    // A shared repeating texture with mipmaps keeps fine markings stable in the flyover.
    static Texture2D FoliageGrain()
    {
        const int size=128;
        var texture=new Texture2D(size,size,TextureFormat.RGBA32,true,true)
        {
            name="Spillway • leaf grain", wrapMode=TextureWrapMode.Repeat,
            filterMode=FilterMode.Trilinear
        };
        var pixels=new Color32[size*size];
        var rng=new System.Random(74);
        for (int y=0;y<size;y++)
        for (int x=0;x<size;x++)
        {
            float u=x*2*Mathf.PI/size, v=y*2*Mathf.PI/size;
            float veins=Mathf.Pow(.5f+.5f*Mathf.Cos(12*v+3*Mathf.Cos(4*u)),10);
            float cloud=Mathf.Sin(3*u+Mathf.Sin(v*4))*Mathf.Cos(5*v+Mathf.Sin(2*u));
            float grain=(float)rng.NextDouble()-.5f;
            byte tone=(byte)(121+45*cloud+48*veins+32*grain);
            pixels[y*size+x]=new Color32(tone,tone,tone,255);
        }
        texture.SetPixels32(pixels);
        texture.Apply(true,true);
        return texture;
    }

    static void Blossom(TulayDetailMesh mesh,Vector3 center,float radius,int color,float angle)
    {
        var tilt=Quaternion.Euler(26+12*Mathf.Sin(angle),angle*Mathf.Rad2Deg,0);
        for(int i=0;i<5;i++)
        {
            var rotation=tilt*Quaternion.Euler(0,72*i,0);
            var tip=rotation*Vector3.forward*radius;
            var side=rotation*Vector3.right*(radius*.35f);
            var mid=center+tip*.64f+Vector3.up*radius*.18f;
            mesh.Panel(center,mid-side,center+tip,mid+side,color,0);
        }
        var stamen=center+tilt*Vector3.up*radius*.32f;
        mesh.Beam(center,stamen,radius*.21f,0xf4bc53);
    }

    static void Shrub(TulayDetailMesh mesh,Vector3 root,float height,int petals,System.Random rng)
    {
        float Pick() => (float)rng.NextDouble();
        float phase=Pick()*6.28f;
        int green=Pick()<.5f?0x365a32:0x526834;
        for(int i=0;i<7;i++)
        {
            float angle=phase+i*2.4f;
            var outward=new Vector3(Mathf.Sin(angle),0,Mathf.Cos(angle));
            var tip=root+height*(outward*(.18f+.24f*Pick())+Vector3.up*(.49f+.51f*Pick()));
            mesh.Beam(root,tip,.016f*height,0x5b5130);
            for(int j=0;j<6;j++)
            {
                var basePoint=Vector3.Lerp(root,tip,.28f+.135f*j);
                var direction=Quaternion.Euler(0,j*137,0)*outward;
                var cross=Vector3.Cross(Vector3.up,direction)*(.067f*height);
                var end=basePoint+(direction*.19f+Vector3.up*(.04f+.13f*Pick()))*height;
                var ridge=(basePoint+end)*.5f+Vector3.up*(.041f*height);
                int shade=green+j*0x060703;
                mesh.Triangle(basePoint,ridge-cross,end,shade);
                mesh.Triangle(basePoint,end,ridge+cross,shade+0x0b1004);
            }
            if (i%2==0) Blossom(mesh,tip,.043f+.042f*Pick(),petals,angle);
        }
    }

    void PlantFrontage(Transform house,int number)
    {
        var rng=new System.Random(137*number);
        var garden=new TulayDetailMesh();
        int petals=(number%4) switch
        {
            0=>0xd94c38, 1=>0xf3dfac, 2=>0xda7384, _=>0xf2a134
        };
        int count=3+rng.Next(4);
        for(int i=0;i<count;i++)
        {
            int side=i%2==0?-1:1;
            float x=side*(1.42f+i/2*.59f);
            float z=-4.15f-.36f*(float)rng.NextDouble();
            var origin=house.TransformPoint(new Vector3(x,1.4f,z));
            if (!Physics.Raycast(origin,Vector3.down,out var hit,3,Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore)) continue;
            var root=house.InverseTransformPoint(hit.point);
            if (root.y>.35f) continue;
            float height=.38f+.32f*(i/2)+.25f*(float)rng.NextDouble();
            Shrub(garden,root-Vector3.up*.035f,height,petals,rng);
        }
        garden.Build(house,"Gumamela • front garden",Vector3.zero,canopy);
    }
}
