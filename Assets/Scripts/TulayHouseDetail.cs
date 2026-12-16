using UnityEngine;

public partial class TulayGame
{
    // A single opaque mesh per distant house keeps the village readable in the flyover.
    void FinishHouse(Transform house,int type,float floor,int number)
    {
        var trim = new TulayDetailMesh();
        int wood = type==2 || type==4 ? 0x795635 : 0x50392a;
        int accent = number%3==0 ? 0x557067 : number%3==1 ? 0x87503b : 0x987447;
        float top = floor+2.4f;
        trim.Box(0,top-.12f,-2.48f,5.64f,.12f,.14f,wood);
        foreach (int side in new[]{-1,1})
        {
            float x = side*1.7f;
            trim.Box(side*.66f,floor+1.08f,-2.44f,.105f,2.16f,.14f,wood);
            trim.Box(x,floor+1.94f,-2.54f,1.67f,.08f,.45f,accent);
            trim.Box(x,floor+.77f,-2.54f,1.58f,.09f,.23f,wood);
            foreach (int bracket in new[]{-1,1})
            {
                float post=x+bracket*.61f;
                trim.Beam(new Vector3(post,floor+1.69f,-2.43f),
                    new Vector3(post,floor+1.91f,-2.72f),.046f,wood);
            }
        }

        // Vary the porch planting without creating individual plant renderers.
        float potX = number%2==0 ? -2.22f : 2.22f;
        for (int i=0;i<2;i++)
        {
            float x=potX-Mathf.Sign(potX)*i*.42f;
            float y=floor+.3f-i*.06f;
            trim.Round(x,(floor+y)*.5f,-3.13f,.12f,(y-floor)*.5f,.12f,0x934e36,1.39f,8);
            trim.Round(x,y,-3.13f,.18f,.024f,.18f,0xb16e4d,1,8);
            var center=new Vector3(x,y,-3.13f);
            for (int j=0;j<10;j++)
            {
                float a=j*2.4f+number;
                var radial=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                var cross=Vector3.Cross(Vector3.up,radial)*.064f;
                var mid=center+radial*.105f+Vector3.up*(.12f+j*.024f);
                var tip=mid+radial*.14f+Vector3.up*(j*.025f-.1f);
                trim.Panel(center,mid+cross,tip,mid-cross,j%2==0?0x648641:0x3a6235,0);
            }
        }
        trim.Build(house,"Porch woodwork and garden",Vector3.zero,wardrobe.Paint);
        PlantFrontage(house,number);
        var near=house.GetComponentsInChildren<Renderer>();

        var shell=new TulayDetailMesh();
        int wall=type switch {
            0=>0x80694b,1=>0xbd995e,2=>0xaa925f,3=>0x76644e,4=>0x967e52,_=>0x82735e
        };
        int roof=type switch {
            0=>0x78685b,1=>0x665344,2=>0xa58b58,3=>0x77523d,4=>0x675344,_=>0x765440
        };
        shell.Box(0,floor+1.2f,.4f,5.5f,2.4f,5.5f,wall);
        shell.Box(0,floor-.09f,-.2f,6.15f,.18f,7.1f,wood);
        shell.Box(0,floor+1.06f,-2.38f,1.18f,2.12f,.1f,wood);
        foreach(int side in new[]{-1,1})
        {
            shell.Box(side*1.7f,floor+1.36f,-2.39f,1.37f,1,.1f,0x38504b);
            shell.Box(side*1.7f,floor+1.94f,-2.53f,1.67f,.09f,.45f,accent);
            if (floor>.5f)
                foreach(float z in new[]{-3.35f,3.1f})
                    shell.Box(side*2.75f,.26f,z,.24f,1,.24f,wood);
        }
        if(type==1 || type==5)
        {
            shell.Box(0,top+.22f,.4f,5.5f,.45f,5.5f,wall);
            shell.Box(new Vector3(0,top+.55f,-.1f),new Vector3(6.5f,.14f,7.7f),Quaternion.Euler(-7,0,0),roof);
        }
        else
        {
            float angle=type==2?37:type==4?16:type==3?29:23;
            float rise=3.25f*Mathf.Tan(angle*Mathf.Deg2Rad);
            float width=3.25f/Mathf.Cos(angle*Mathf.Deg2Rad);
            foreach (int side in new[]{-1,1})
            {
                shell.Box(new Vector3(side*1.625f,top+rise*.5f,.35f),new Vector3(width+.12f,.15f,6.8f),
                    Quaternion.Euler(0,0,-side*angle),roof);
                float z=.4f+side*2.75f;
                shell.Triangle(new Vector3(-2.75f,top,z),new Vector3(0,top+rise,z),new Vector3(2.75f,top,z),wall);
            }
            if(type!=4) shell.Box(new Vector3(0,top-.18f,-3.15f),new Vector3(6.15f,.12f,1.65f),
                Quaternion.Euler(-13,0,0),roof);
        }
        var far=shell.Build(house,"Distant home",Vector3.zero,wardrobe.Paint).GetComponent<Renderer>();
        var group=house.gameObject.AddComponent<LODGroup>();
        group.SetLODs(new[]{new LOD(.065f,near),new LOD(0,new Renderer[]{far})});
        group.RecalculateBounds();
    }
}
