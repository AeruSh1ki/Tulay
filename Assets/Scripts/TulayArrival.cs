using System.Collections;
using UnityEngine;

public partial class TulayGame
{
    const int ArrivalSave = 4, InvitationSave = 5;
    readonly Vector3 arrivalPoint = TulayWorld.MapPosition(new Vector3(52,HighwayY+.06f,32));
    readonly GameObject[] hosts = new GameObject[2];
    BoxCollider welcomeTarget;
    float locationOpacity;
    bool arriving, flying;

    Transform ProvincialBus(Transform[] wheels, out Transform door)
    {
        var m = new TulayDetailMesh();
        var root=new GameObject("Antonina Line 2828").transform;
        root.SetParent(transform,false);
        root.position=new Vector3(Crossing.x-3.15f,HighwayY,47.6f);
        const int white=0xfaf9f1, silver=0xadb5c1, black=0x111724, blue=0x264574;
        const int red=0xd62d21, green=0x00825b, dark=0x063e37, yellow=0xffda17;
        void Label(Vector3 at,string text,float width,int side,Color color)
        {
            PaintedSign(root,at,text,width);
            var label=root.GetChild(root.childCount-1);
            label.localRotation=Quaternion.Euler(0,-90*side,0);
            var letters=label.GetComponent<TextMesh>();
            letters.color=color;
            letters.fontStyle=FontStyle.Bold;
        }
        Color ink=new Color(.8f,.09f,.045f);
        m.Box(0,.53f,0,2.4f,.36f,9,silver);
        m.Box(0,3.29f,.16f,2.4f,.14f,8.67f,white);
        m.Box(0,3.42f,.35f,1.69f,.15f,3.7f,silver);
        for(int i=0;i<6;i++) m.Box(0,3.50f,.28f+i*.19f,1.27f,.012f,.09f,black);
        m.Box(0,1.9f,4.42f,2.4f,2.78f,.17f,white);
        m.Box(0,2.62f,4.52f,2.22f,1.02f,.05f,blue);
        m.Box(0,1.51f,4.52f,1.68f,.62f,.05f,silver);
        for(int i=0;i<6;i++) m.Box(0,1.3f+i*.08f,4.56f,1.54f,.04f,.02f,black);

        // Sweep the windshield and bumper around the corners of the coach.
        float[] levels={.34f,.61f,.84f,1.16f,1.52f,2.57f,2.95f,3.23f,3.36f};
        float[] nose={-4.59f,-4.68f,-4.7f,-4.72f,-4.73f,-4.68f,-4.56f,-4.36f,-4.17f};
        int[] bands={silver,white,white,black,0x203044,0x344d6c,0x545867,silver};
        Vector3 Nose(int row,int column)
        {
            float u=column/5f;
            return new Vector3(1.22f*u,levels[row],nose[row]+.19f*u*u);
        }
        for(int j=0;j<bands.Length;j++)
        for(int k=-5;k<5;k++)
            m.Panel(Nose(j,k),Nose(j+1,k),Nose(j+1,k+1),Nose(j,k+1),bands[j],0);
        m.Box(0,2.76f,-4.66f,2.04f,.34f,.052f,0x353e98);
        Label(new Vector3(0,2.81f,-4.7f),"TIWI   -   CUBAO",1.73f,0,Color.white);
        Label(new Vector3(0,2.665f,-4.7f),"AIRCON",.46f,0,Color.white);
        Label(new Vector3(.44f,1.068f,-4.76f),"2828",.45f,0,ink);
        Label(new Vector3(0,.72f,-4.74f),"H I G E R",.67f,0,Color.black);
        m.Box(0,.462f,-4.692f,.42f,.16f,.034f,0xb49b70);
        m.Box(0,1.21f,-4.74f,1.33f,.04f,.02f,silver);
        int wheelIndex=0;
        foreach(int side in new[]{-1,1})
        {
            float x=side*1.17f;
            Vector3 Side(float z,float y,float layer=1.25f) => new Vector3(side*layer,y,z);
            void Stripe(float start,float end,float y,float rise,float height,int color,float layer)
            {
                m.Panel(Side(start,y,layer),Side(end,y+rise,layer),
                    Side(end,y+rise+height,layer),Side(start,y+height,layer),color,0);
            }
            for(int j=0;j<bands.Length;j++)
                m.Panel(Nose(j,side*5),Nose(j+1,side*5),Side(-4.12f,levels[j+1],1.22f),
                    Side(-4.12f,levels[j],1.22f),bands[j],0);
            for(int i=0;i<9;i++)
            {
                if(side<0 && i==1) continue;
                float z=i-4;
                m.Box(x,1.78f,z,.1f,2.88f,1,white);
                m.Box(x,.557f,z,.12f,.43f,.997f,silver);
                m.Box(x,2.718f,z,.13f,1.06f,1,black);
                m.Box(x,2.725f,z,.14f,.976f,.974f,blue);
                m.Box(x,2.58f,z,.145f,.38f,.97f,0x4c7299);
                m.Box(x,2.41f,z,.15f,.057f,.97f,0x8cacc2);
                if(i<2) m.Box(x,1.65f,z,.134f,1.17f,1,black);
                if(i>=2) m.Box(x,.76f,z,.143f,.035f,.94f,0x80868a);
            }
            Stripe(-2.5f,2.08f,1.08f,0,.42f,yellow,1.251f);
            int n=0;
            foreach(int color in new[]{dark,red,green})
            {
                float stripeHeight=1.03f+n*.127f;
                Stripe(-2.5f,-.47f,stripeHeight,.04f,.13f,color,1.255f);
                Stripe(-.47f,2.05f,.77f+n*.1f,.04f,.105f,color,1.255f);
                Stripe(2.05f,3.12f,.81f+n*.1f,.59f,.105f,color,1.255f);
                Stripe(3.12f,4.49f,1.4f+n*.1f,0,.105f,color,1.255f);
                float z=-1.42f+n*.085f;
                Stripe(z,z+.5f,1.08f,.92f,.19f,color,1.26f+n*.002f);
                Stripe(z+.5f,z+1.15f,2,-1.43f,.19f,color,1.26f+n*.002f);
                if(side<0)
                {
                    float stripeY=.846f+n*.039f;
                    Vector3 Front(float u,float h) => new Vector3(u,h,-4.749f-n*.003f);
                    void Tape(float u,float v,float a,float b) =>
                        m.Panel(Front(u,a),Front(v,b),Front(v,b+.038f),Front(u,a+.038f),color,0);
                    Tape(-1.12f,-.63f,stripeY,stripeY);
                    Tape(-.63f,-.42f,stripeY,stripeY+.192f);
                    Tape(-.42f,-.14f,stripeY+.192f,stripeY);
                    Tape(-.14f,.83f,stripeY,stripeY);
                }
                n++;
            }
            Label(Side(1.08f,1.868f,1.28f),"ANTONINA LINE",2.68f,side,ink);
            Label(Side(2.94f,1.94f,1.28f),"2828",.49f,side,ink);
            m.Box(side*1.34f,2.41f,-4.37f,.4f,.063f,.066f,black);
            m.Box(side*1.51f,2.19f,-4.37f,.19f,.48f,.15f,black);
            m.Box(side*1.51f,2.02f,-4.38f,.2f,.14f,.16f,white);
            m.Beam(new Vector3(side*.08f,1.46f,-4.76f),new Vector3(side*.97f,1.65f,-4.65f),.034f,black);
            m.Box(side*1.06f,.97f,4.53f,.17f,.34f,.08f,0xba2819,0,120);
            for(int j=0;j<3;j++)
                m.Round(side*(.69f+j*.16f),.72f+j*.035f,-4.66f+j*.03f,.065f,.065f,.058f,0xffedb7,-1,8,148);
            foreach (float z in new[]{-1.92f,3.01f})
            {
                var tire=TulayCoachwork.Wheel(.48f,.15f,side,true);
                var wheel=tire.Build(root,"Bus wheel",Vector3.zero,wardrobe.Paint);
                wheels[wheelIndex++]=wheel;
                wheel.localRotation=Quaternion.Euler(0,0,90);
                wheel.localPosition=new Vector3(x,.48f,z);
            }
        }
        m.Box(-1.36f,.4f,-3,.38f,.12f,.98f,0x555047);
        m.Box(-1.55f,.46f,-3,.045f,.025f,.97f,0xefaf39);
        m.Box(-1.16f,1.58f,-3.46f,.05f,1.74f,.05f,silver);
        var slider=new TulayDetailMesh();
        slider.Box(0,1.94f,0,.052f,2.55f,.99f,black);
        slider.Box(0,2.72f,0,.064f,.971f,.95f,blue);
        slider.Box(0,1.74f,0,.064f,.82f,.86f,0x293c50);
        slider.Box(0,.916f,0,.065f,.51f,.99f,white);
        slider.Box(0,1.03f,0,.07f,.09f,.99f,red);
        slider.Box(-.045f,1.54f,-.37f,.04f,.32f,.04f,silver);
        door=slider.Build(root,"Sliding door",new Vector3(-1.29f,0,-4),wardrobe.Paint);
        m.Build(root,"Bus • Tiwi",Vector3.zero,wardrobe.Paint);
        return root;
    }

    IEnumerator Arrival()
    {
        arriving=cinematic=true;
        var wheels=new Transform[4];
        var bus=ProvincialBus(wheels,out var door);
        var mark=markActor.transform;
        var start=bus.position+new Vector3(-.93f,.71f,-3);
        var curb=bus.position+new Vector3(-2.34f,0,-3);
        var end=arrivalPoint-Vector3.up*.06f;
        mark.SetPositionAndRotation(start,Quaternion.Euler(0,-90,0));
        markActor.SetActive(true);
        var walkPose=mark.GetComponent<TulayRelaxedPose>();
        if(walkPose) walkPose.PrepareWalk();
        var previous=start;
        float oldFog=RenderSettings.fogDensity;
        for (float t=0;t<13;t+=Time.deltaTime)
        {
            if (t>.4f && Input.GetKeyDown(KeyCode.Escape)) break;
            if (t<5)
            {
                float step=Mathf.Clamp01((t-.45f)/1.25f);
                float walk=Mathf.SmoothStep(0,1,(t-1.7f)/3.2f);
                var feet=Vector3.Lerp(start,curb,step);
                feet.y=start.y-.25f*Mathf.SmoothStep(0,1,step*2)-.46f*Mathf.SmoothStep(0,1,step*2-1);
                mark.position=Vector3.Lerp(feet,end,walk);
                mark.rotation=Quaternion.Slerp(Quaternion.Euler(0,-90,0),Quaternion.LookRotation(end-curb),
                    Mathf.SmoothStep(0,1,(t-1.55f)/.6f));
                float distance=Vector3.Distance(previous,mark.position);
                if(walkPose) walkPose.Step(distance,distance/Mathf.Max(Time.deltaTime,.001f));
                previous=mark.position;
                float close=Mathf.SmoothStep(0,1,t/2.75f);
                Frame(curb+Vector3.Lerp(new Vector3(-6,2.2f,-6.6f),new Vector3(-5,1.7f,-3+t*.54f),close),
                    Vector3.Lerp(bus.position+Vector3.up*1.6f,mark.position+Vector3.up,close),48-7*close);
            }
            else
            {
                // Cross the river toward the store, then descend toward the court.
                // A shallow arc keeps both the road and the skyline in motion.
                float u=(t-5)/8;
                float arc=4*u*(1-u);
                RenderSettings.fogDensity=.0058f;
                locationOpacity=Mathf.Clamp01(Mathf.Min((t-5.7f)*1.4f,12.4f-t));
                var eye=Vector3.Lerp(new Vector3(112,41,96),new Vector3(13,25,22),u)
                    +new Vector3(-5,6,7)*arc;
                var focus=Vector3.Lerp(new Vector3(66,0,53),new Vector3(-31,0,9),u)
                    +Vector3.forward*(8*arc);
                // Tilt up after the bridge to frame the western summit above the homes.
                focus.y=eye.y*Mathf.SmoothStep(.07f,.81f,Mathf.InverseLerp(.09f,.79f,u));
                Frame(eye,focus,56);
                flying=true;
                performance.SetFlyover(true);
            }
            door.localPosition=new Vector3(-1.29f,0,Mathf.SmoothStep(-4,-3,(t-1.8f)/.65f));
            if (t>2.5f)
            {
                float travel=Mathf.Min(12,(t-2.5f)*2)*Time.deltaTime;
                bus.position+=Vector3.back*travel;
                foreach (var wheel in wheels) wheel.Rotate(Vector3.left,travel/.48f*Mathf.Rad2Deg,Space.World);
            }
            fade=Mathf.Clamp01(Mathf.Max(1-t*2,1-Mathf.Abs(t-5)*3,(t-12.45f)*2));
            yield return null;
        }
        if(walkPose) walkPose.Step(0,0);
        Destroy(bus.gameObject);
        markActor.SetActive(false);
        locationOpacity=0;
        RenderSettings.fogDensity=oldFog;
        cam.fieldOfView=68;
        Place(arrivalPoint,-90);
        flying=false;
        performance.SetFlyover(false);
        yield return Fade(0,.4f);
        arriving=cinematic=false;
    }

    void PrepareWelcome()
    {
        foreach (var person in conversations.Values)
        {
            if (person.Id!="Lolo_Santor" && person.Id!="Lola_Puring") continue;
            bool waiting=stage==Stage.Visit;
            person.Actor.gameObject.SetActive(!waiting);
            person.Target.enabled=!waiting;
        }
        if (stage!=Stage.Visit) return;
        var center=Grandparents+new Vector3(1.4f,.16f,.65f);
        hosts[0]=TulayCharacters.Spawn("Lolo_Santor",center-Vector3.right*.62f,Quaternion.Euler(0,160,0),wardrobe);
        hosts[1]=TulayCharacters.Spawn("Lola_Puring",center+Vector3.right*.62f,Quaternion.Euler(0,200,0),wardrobe);
        welcomeTarget=InteractionTarget("Lolo at Lola",center+Vector3.up, new Vector3(2.1f,2,.75f));
    }

    IEnumerator Invitation()
    {
        cinematic=true;
        prompt="";
        yield return Fade(1,.25f);
        var center=welcomeTarget.transform.position;
        Frame(center+new Vector3(-.35f,.55f,-2.52f),center+Vector3.up*.35f,48);
        yield return Fade(0,.3f);
        yield return SpokenLine("Mark","Mano po, Lolo. Mano po, Lola. Ang tagal ko ring hindi nakauwi.");
        yield return SpokenLine("Lola Puring","Mark! Halika nga rito, apo. Kumusta ang biyahe mo?");
        yield return SpokenLine("Mark","Mahaba po. Naamoy ko pa lang ang dagat, alam ko nang malapit na ako.");
        yield return SpokenLine("Lolo Santor","Sakto ang dating mo. Sa bahay ng Tita Bebe mo tayo maghahapunan. Kumpleto ang pamilya ngayong gabi.");
        yield return SpokenLine("Lola Puring","Mauna ka na roon, apo. Susunod kami ng Lolo mo. Sabihin mo kay Bebe, dala ko na ang kakanin.");
        yield return SpokenLine("Lolo Santor","Gamitin mo na ang bisikleta ko, apo. Ingat sa daan.");
        yield return SpokenLine("Mark","Salamat po, Lo. Kita-kita po tayo roon.");
        yield return Fade(1,.32f);
        CloseChapterInterior();
        foreach (var host in hosts) Destroy(host);
        Destroy(welcomeTarget.gameObject);
        stage=Stage.Meal;
        PrepareWelcome();
        SaveCheckpoint(InvitationSave);
        cam.fieldOfView=68;
        Place(Grandparents+new Vector3(0,.2f,-4),180);
        yield return Fade(0,.4f);
        cinematic=false;
    }
}
