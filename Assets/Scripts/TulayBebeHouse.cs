using UnityEngine;

public partial class TulayWorld
{
    void BebeHouse()
    {
        var p=BebeHome;
        void B(Vector3 at,Vector3 size,string color,bool solid=false)
        { Box(p+at,size,color,solid); }
        void Tilt(Vector3 at,Vector3 size,string color,Quaternion rotation)
        { var o=Box(p+at,size,color);o.transform.rotation=rotation; }
        const string wall="858b90", trim="d0d0c9", edge="585e63", stone="777a7b", roof="666a70";
        B(new Vector3(0,.06f,0),new Vector3(10,.2f,10),stone,true);
        B(new Vector3(0,1.75f,4.8f),new Vector3(10,3.25f,.2f),wall,true);
        foreach(float x in new[]{-4.9f,4.9f})
        {
            B(new Vector3(x,.66f,1),new Vector3(.2f,1.02f,7.6f),wall,true);
            B(new Vector3(x,2.97f,1),new Vector3(.2f,.76f,7.6f),wall,true);
            foreach(var span in new[]{new Vector2(-2.8f,-1.65f),new Vector2(-.15f,1.15f),new Vector2(2.65f,4.8f)})
                B(new Vector3(x,1.82f,(span.x+span.y)/2),new Vector3(.2f,1.3f,span.y-span.x),wall,true);
            float side=Mathf.Sign(x);
            foreach(float z in new[]{-.9f,1.9f})
            {
                B(new Vector3(x,1.82f,z),new Vector3(.045f,1.25f,1.46f),"435456");
                foreach(float dz in new[]{-.76f,.76f})
                    B(new Vector3(x+side*.10f,1.82f,z+dz),new Vector3(.16f,1.4f,.10f),trim);
                foreach(float y in new[]{1.17f,2.48f})
                    B(new Vector3(x+side*.10f,y,z),new Vector3(.20f,.11f,1.62f),trim);
                for(int j=-2;j<=2;j++)
                    B(new Vector3(x+side*.15f,1.82f,z+j*.24f),new Vector3(.06f,1.25f,.045f),"78908d");
                B(new Vector3(x+side*.15f,1.82f,z),new Vector3(.06f,.055f,1.5f),"78908d");
            }
        }
        void Front(float left,float right,float bottom,float top)
        { B(new Vector3((left+right)/2,(bottom+top)/2,-2.8f),new Vector3(right-left,top-bottom,.2f),wall,true); }
        Front(-4.9f,-3.28f,.15f,3.35f);
        Front(-1.92f,.85f,.15f,3.35f);
        Front(4.2f,4.9f,.15f,3.35f);
        Front(.85f,4.2f,.15f,1.15f);
        Front(.85f,4.2f,2.62f,3.35f);
        Front(-3.28f,-1.92f,2.72f,3.35f);
        Door(p+new Vector3(-3.25f,.16f,-2.8f),1,-80);

        // The broad barred window on the right of the porch.
        B(new Vector3(2.52f,1.88f,-2.76f),new Vector3(3.22f,1.42f,.07f),"435456");
        foreach(float x in new[]{.88f,4.17f})
            B(new Vector3(x,1.88f,-2.96f),new Vector3(.13f,1.57f,.23f),trim);
        foreach(float y in new[]{1.15f,2.62f})
            B(new Vector3(2.52f,y,-2.97f),new Vector3(3.48f,.13f,.25f),trim);
        for(int j=0;j<9;j++)
        {
            float x=1.08f+j*.36f;
            B(new Vector3(x,1.88f,-3.03f),new Vector3(.045f,1.37f,.06f),"78908d");
            if(j<8)
            {
                Tilt(new Vector3(x+.18f,1.92f,-3.06f),new Vector3(.05f,.53f,.05f),"78908d",Quaternion.Euler(0,0,32));
                Tilt(new Vector3(x+.18f,1.92f,-3.065f),new Vector3(.05f,.53f,.05f),"78908d",Quaternion.Euler(0,0,-32));
            }
        }
        for(int j=0;j<16;j++)
        {
            float t=(j+.5f)/16, x=.85f+t*3.35f;
            float y=2.68f+.22f*Mathf.Sin(t*Mathf.PI);
            B(new Vector3(x,y,-2.96f),new Vector3(.24f,.10f,.22f),trim);
        }
        // Porch columns and low masonry bases.
        foreach(float x in new[]{-4.65f,-.55f})
        {
            B(new Vector3(x,.49f,-4.72f),new Vector3(.76f,.72f,.76f),stone,true);
            B(new Vector3(x,.89f,-4.72f),new Vector3(.84f,.12f,.84f),trim);
            B(new Vector3(x,2.12f,-4.72f),new Vector3(.32f,2.4f,.32f),trim,true);
            B(new Vector3(x,2.98f,-4.72f),new Vector3(.48f,.18f,.48f),trim);
        }
        B(new Vector3(-4.65f,.5f,-3.75f),new Vector3(.18f,.7f,1.8f),stone,true);
        B(new Vector3(-.55f,.5f,-3.75f),new Vector3(.18f,.7f,1.8f),stone,true);
        for(int j=0;j<18;j++)
        {
            float t=(j+.5f)/18, x=-4.65f+t*4.1f;
            float y=2.85f+.57f*Mathf.Pow(Mathf.Sin(t*Mathf.PI),.7f);
            float next=2.85f+.57f*Mathf.Pow(Mathf.Sin(Mathf.Min(1,t+1/18f)*Mathf.PI),.7f);
            float angle=Mathf.Atan2(next-y,4.1f/18)*Mathf.Rad2Deg;
            Tilt(new Vector3(x,y,-4.72f),new Vector3(.29f,.16f,.35f),trim,Quaternion.Euler(0,0,angle));
            B(new Vector3(x,(y+3.6f)/2,-4.65f),new Vector3(.24f,3.6f-y,.24f),wall);
        }
        var mainRot=Quaternion.Euler(-5,0,0);
        var mainCenter=new Vector3(0,3.65f,1.15f);
        B(new Vector3(-4.95f,3.32f,1),new Vector3(.15f,.25f,7.7f),edge);
        Tilt(mainCenter,new Vector3(10.65f,.16f,8.5f),roof,mainRot);
        for(int j=-23;j<=23;j++)
            Tilt(mainCenter+mainRot*new Vector3(j*.22f,.10f,0),new Vector3(.035f,.045f,8.45f),roof,mainRot);
        for(int side=-1;side<=1;side+=2)
        {
            var rot=Quaternion.Euler(0,0,-side*27);
            var center=new Vector3(-2.6f+side*1.18f,4.18f,-4.05f);
            Tilt(center,new Vector3(2.75f,.14f,3.4f),roof,rot);
            for(int j=-7;j<=7;j++)
                Tilt(center+rot*new Vector3(0,.09f,j*.22f),new Vector3(2.73f,.04f,.035f),roof,rot);
        }
        // Gable fascia and circular vent.
        var gable=new Mesh {name="Porch gable"};
        gable.vertices=new[]{new Vector3(-5,3.55f,-5.72f),new Vector3(-2.6f,4.79f,-5.72f),
            new Vector3(-.2f,3.55f,-5.72f)};
        gable.uv=new[]{Vector2.zero,new Vector2(.5f,1),Vector2.right};
        gable.triangles=new[]{0,1,2};gable.RecalculateNormals();gable.RecalculateBounds();
        var gableObj=new GameObject("Gray porch gable");gableObj.transform.SetParent(transform,false);
        gableObj.transform.position=p;
        gableObj.AddComponent<MeshFilter>().sharedMesh=gable;
        gableObj.AddComponent<MeshRenderer>().sharedMaterial=M(wall);
        B(new Vector3(0,3.65f,4.8f),new Vector3(10,.65f,.2f),wall,true);
        foreach(float x in new[]{-4.9f,4.9f})
            for(int j=0;j<12;j++)
            {
                float z=-2.8f+j*.65f,h=.05f+j*.045f;
                B(new Vector3(x,3.35f+h/2,z),new Vector3(.2f,h,.67f),wall);
            }
        for(int side=-1;side<=1;side+=2)
            Tilt(new Vector3(-2.6f+side*1.18f,4.1f,-5.73f),new Vector3(2.7f,.17f,.16f),edge,
                Quaternion.Euler(0,0,-side*27));
        Shape(PrimitiveType.Sphere,p+new Vector3(-2.6f,4.12f,-5.73f),new Vector3(.43f,.43f,.10f),M(trim));
        Shape(PrimitiveType.Sphere,p+new Vector3(-2.6f,4.12f,-5.79f),new Vector3(.25f,.25f,.07f),M(edge));
        // Steps, bench and a row of potted plants.
        B(new Vector3(-2.6f,.035f,-5.25f),new Vector3(2.6f,.16f,1.0f),stone,true);
        B(new Vector3(-4.05f,.56f,-3.65f),new Vector3(.42f,.13f,1.45f),"77553b",true);
        foreach(float z in new[]{-4.2f,-3.1f})
            B(new Vector3(-4.05f,.32f,z),new Vector3(.28f,.4f,.22f),"684a34");
        for(int j=0;j<7;j++)
        {
            var pot=p+new Vector3(.65f+j*.59f,.33f,-3.22f);
            Shape(PrimitiveType.Cylinder,pot,new Vector3(.32f,.18f,.32f),M("765440"));
            for(int k=0;k<4;k++)
            {
                float a=k*1.57f;
                var leaf=Shape(PrimitiveType.Sphere,pot+new Vector3(Mathf.Cos(a)*.09f,.26f,Mathf.Sin(a)*.09f),
                    new Vector3(.12f,.33f,.12f),M("526b37"));
                leaf.transform.rotation=Quaternion.Euler(Mathf.Sin(a)*30,0,Mathf.Cos(a)*30);
            }
        }
    }
}
