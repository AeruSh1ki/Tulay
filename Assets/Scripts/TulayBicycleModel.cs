using UnityEngine;

public partial class TulayGame
{
    // Local +Z points down the road. Only the fork, wheels, crank and stand move.
    void BuildBicycle()
    {
        const int paint=0x248478, trim=0xe8cc89, iron=0x353639, silver=0xb5b5ab, leather=0x673d27;
        var frame=new TulayDetailMesh();
        var seat=new Vector3(0,.852f,-.196f);
        var bottom=new Vector3(0,.321f,-.066f);
        var headset=new Vector3(0,.912f,.385f);
        var crown=new Vector3(0,.735f,.432f);
        frame.Beam(bottom,seat,.047f,paint);
        frame.Beam(bottom,crown,.058f,paint);
        frame.Beam(seat,headset,.043f,paint);
        frame.Beam(crown,headset,.062f,paint);
        frame.Beam(Vector3.Lerp(seat,headset,.57f),Vector3.Lerp(seat,headset,.84f),.045f,trim);
        frame.Beam(seat,seat+new Vector3(0,.113f,-.026f),.029f,silver);
        frame.Round(0,.967f,-.221f,.116f,.047f,.14f,leather);
        frame.Round(0,.966f,-.107f,.062f,.041f,.108f,leather);
        frame.Beam(new Vector3(.077f,.374f,-BikeAxle),new Vector3(.077f,.405f,-.066f),.036f,paint);
        frame.Beam(new Vector3(.077f,.304f,-BikeAxle),new Vector3(.077f,.241f,-.066f),.013f,iron);
        for(int side=-1;side<=1;side+=2)
        {
            var hub=new Vector3(side*.063f,BikeRadius,-BikeAxle);
            frame.Beam(hub,seat,.023f,paint);
            frame.Beam(hub,bottom,.024f,paint);
            frame.Beam(hub,new Vector3(side*.083f,.747f,-.73f),.014f,iron);
            frame.Box(side*.083f,.747f,-.56f,.019f,.021f,.49f,iron);
        }
        for(int k=0;k<6;k++) frame.Box(0,.747f,-.79f+k*.09f,.176f,.019f,.016f,iron);
        frame.Box(0,.731f,-.811f,.107f,.055f,.028f,0xd52f17,0,96);
        frame.Build(bicycle,"Bakal na kuwadro",Vector3.zero,wardrobe.Paint);

        var fork=new TulayDetailMesh();
        var stem=new Vector3(0,1.107f,.36f);
        fork.Beam(headset,stem,.033f,silver);
        fork.Box(0,1.107f,.36f,.42f,.031f,.032f,silver);
        for(int side=-1;side<=1;side+=2)
        {
            fork.Beam(crown,new Vector3(side*.054f,BikeRadius,BikeAxle),.031f,paint);
            var elbow=new Vector3(side*.267f,1.156f,.302f);
            fork.Beam(stem+Vector3.right*(side*.198f),elbow,.029f,silver);
            fork.Beam(elbow,elbow+new Vector3(side*.133f,0,-.036f),.047f,leather);
            fork.Beam(elbow,elbow+new Vector3(side*.11f,-.044f,.055f),.013f,iron);
            fork.Beam(elbow,elbow+new Vector3(-side*.045f,-.19f,.13f),.007f,iron);
            fork.Beam(elbow+new Vector3(-side*.045f,-.19f,.13f),crown,.007f,iron);
        }
        fork.Round(-.19f,1.14f,.36f,.046f,.042f,.046f,trim);
        fork.Round(0,.94f,.48f,.069f,.068f,.073f,iron);
        fork.Round(0,.94f,.534f,.058f,.057f,.029f,0xffe5ab,-1,10,145);
        // Offset the vertices so the bars and front wheel pivot about the stem.
        frontFork=new GameObject("Manibela").transform;
        frontFork.SetParent(bicycle,false);
        frontFork.localPosition=crown;
        fork.Build(frontFork,"Preno at kampana",-crown,wardrobe.Paint);

        var wheel=new TulayDetailMesh();
        Vector3 Rim(float a,float r,float x=0) => new Vector3(x,r*Mathf.Cos(a),r*Mathf.Sin(a));
        for(int i=0;i<32;i++)
        {
            float a=i*Mathf.PI/16,b=(i+1)*Mathf.PI/16;
            void Band(float r,float x,float s,float y,int tint) =>
                wheel.Panel(Rim(a,r,x),Rim(b,r,x),Rim(b,s,y),Rim(a,s,y),tint,0);
            Band(BikeRadius,-.021f,BikeRadius,.021f,0x222324);
            Band(.286f,-.013f,.286f,.013f,silver);
            for(int side=-1;side<=1;side+=2)
            {
                Band(BikeRadius,.021f*side,.306f,.027f*side,0x303033);
                Band(.306f,.027f*side,.297f,.022f*side,trim);
                Band(.297f,.022f*side,.286f,.013f*side,silver);
            }
            if(i%2==0) wheel.Beam(Rim(a,.29f),Rim(a+.5f,.023f,i%4==0?.037f:-.037f),.006f,silver);
        }
        wheel.Beam(Vector3.left*.072f,Vector3.right*.072f,.041f,iron);
        wheel.Box(0,.235f,0,.019f,.072f,.03f,0xf89423);
        rearWheel=wheel.Build(bicycle,"Gulong",new Vector3(0,BikeRadius,-BikeAxle),wardrobe.Paint);
        frontWheel=new GameObject("Gulong").transform;
        frontWheel.SetParent(frontFork,false);
        frontWheel.localPosition=new Vector3(0,BikeRadius,BikeAxle)-crown;
        frontWheel.gameObject.AddComponent<MeshFilter>().sharedMesh=rearWheel.GetComponent<MeshFilter>().sharedMesh;
        frontWheel.gameObject.AddComponent<MeshRenderer>().sharedMaterial=wardrobe.Paint;

        var pedals=new TulayDetailMesh();
        for(int side=-1;side<=1;side+=2)
        {
            pedals.Beam(Vector3.right*(side*.085f),new Vector3(side*.085f,0,side*.16f),.028f,silver);
            pedals.Box(side*.15f,0,side*.16f,.13f,.029f,.072f,iron);
        }
        for(int i=0;i<16;i++) pedals.Beam(Rim(i*Mathf.PI/8,.08f,.077f),
            Rim((i+1)*Mathf.PI/8,.08f,.077f),.018f,silver);
        crank=pedals.Build(bicycle,"Pedal",bottom,wardrobe.Paint);
        var stand=new TulayDetailMesh();
        stand.Beam(new Vector3(-.05f,.316f,-.28f),new Vector3(-.22f,0,-.43f),.021f,iron);
        kickstand=stand.Build(bicycle,"Tukod",Vector3.zero,wardrobe.Paint);
    }
}
