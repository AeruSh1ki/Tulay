using System.Collections;
using UnityEngine;

public partial class TulayGame
{
    const int ArrivalSave = 4, InvitationSave = 5;
    readonly Vector3 arrivalPoint = TulayWorld.MapPosition(new Vector3(52,.72f,32));
    readonly GameObject[] hosts = new GameObject[2];
    BoxCollider welcomeTarget;
    float locationOpacity;
    bool arriving;

    Transform ProvincialBus(Transform[] wheels, out Transform door)
    {
        var m = new TulayDetailMesh();
        var root=new GameObject("Tiwi bus").transform;
        root.SetParent(transform,false);
        root.position=new Vector3(Crossing.x-3.15f,.66f,47.6f);
        const int cream = 0xe3d5af, paint = 0x953b2d, glass = 0x233e43;
        m.Box(0,.53f,0,2.4f,.36f,9,paint);
        m.Box(0,2.96f,0,2.48f,.23f,9,cream);
        m.Box(0,1.49f,4.42f,2.4f,2.41f,.17f,cream);
        m.Box(0,1.14f,-4.42f,2.4f,1.21f,.17f,paint);
        m.Box(0,2.23f,-4.44f,2.28f,1.27f,.15f,glass);
        m.Box(0,2.22f,-4.53f,.055f,1.28f,.04f,cream);
        for (int i=0;i<5;i++) m.Box(0,.85f+i*.09f,-4.52f,1.23f,.05f,.04f,glass);
        const int steel=0xbcb6a6, seal=0x222529;
        m.Box(0,.56f,-4.54f,2.44f,.18f,.17f,steel);
        m.Box(0,2.73f,-4.56f,1.32f,.34f,.06f,seal);
        PaintedSign(root,new Vector3(0,2.73f,-4.602f),"TIWI",.72f);
        m.Box(0,2.18f,4.52f,2.12f,.91f,.05f,glass);
        m.Box(0,.55f,4.54f,2.43f,.16f,.15f,steel);
        m.Box(0,3.11f,.6f,1.93f,.08f,5,seal);
        m.Box(-.39f,3.36f,.6f,.83f,.42f,1.34f,0x6c4935);
        m.Box(.43f,3.31f,.45f,.69f,.32f,1.04f,0x536559);
        int wheelIndex=0;
        foreach (int side in new[]{-1,1})
        {
            float x=side*1.17f;
            m.Box(side*.95f,3.38f,.6f,.05f,.05f,5,steel);
            for(int j=0;j<=4;j++) m.Box(side*.95f,3.25f,-1.9f+j*1.25f,.05f,.29f,.05f,steel);
            m.Box(-.39f,3.36f,.6f+side*.38f,.84f,.44f,.06f,seal);
            m.Box(.43f,3.31f,.45f+side*.31f,.7f,.34f,.06f,seal);
            m.Box(side*1.34f,2.53f,-4.33f,.39f,.05f,.05f,steel);
            m.Box(side*1.51f,2.33f,-4.33f,.18f,.41f,.1f,seal);
            m.Beam(new Vector3(side*.15f,1.77f,-4.56f),new Vector3(side*.94f,1.98f,-4.56f),.035f,seal);
            m.Box(side*1.06f,.97f,4.53f,.17f,.34f,.08f,0xba2819,0,120);
            for (int i=0;i<9;i++)
            {
                if (side<0 && i==1) continue;
                float z=i-4;
                m.Box(x,1.77f,z,.1f,2.2f,1,cream);
                m.Box(x,2.21f,z,.13f,1.06f,.93f,seal);
                m.Box(x,2.21f,z,.14f,.98f,.85f,glass);
                m.Box(x,2.47f,z,.15f,.035f,.91f,steel);
                m.Box(x,.84f,z,.15f,.048f,1,steel);
                m.Box(x,1.13f,z,.14f,.48f,1,paint);
                m.Box(x,1.49f,z,.14f,.08f,1,0xd69a32);
            }
            m.Box(side*.91f,1,-4.54f,.38f,.24f,.06f,0xffedb7,0,144);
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
        m.Box(-1.16f,1.58f,-3.46f,.05f,1.74f,.05f,steel);
        var slider=new TulayDetailMesh();
        slider.Box(0,1.76f,0,.052f,2.18f,.99f,cream);
        slider.Box(0,2.21f,0,.063f,1.06f,.84f,glass);
        slider.Box(0,1.13f,0,.063f,.48f,.99f,paint);
        slider.Box(0,1.49f,0,.063f,.08f,.99f,0xd69a32);
        slider.Box(-.045f,1.54f,-.37f,.04f,.32f,.04f,steel);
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
        var leftLeg=TulayCharacters.FindBone(mark,"Thigh_L");
        var rightLeg=TulayCharacters.FindBone(mark,"Thigh_R");
        var restLeft=leftLeg?leftLeg.localRotation:Quaternion.identity;
        var restRight=rightLeg?rightLeg.localRotation:Quaternion.identity;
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
                float swing=25*Mathf.Sin((t-.45f)*8)*Mathf.Clamp01(step*5)*Mathf.Clamp01((1-walk)*6);
                if (leftLeg) leftLeg.localRotation=restLeft*Quaternion.Euler(swing,0,0);
                if (rightLeg) rightLeg.localRotation=restRight*Quaternion.Euler(-swing,0,0);
                Frame(curb+new Vector3(-5,1.7f,-3+t*.54f),mark.position+Vector3.up,41);
            }
            else
            {
                float u=(t-5)/8;
                RenderSettings.fogDensity=.0028f;
                locationOpacity=Mathf.Clamp01(Mathf.Min((t-5.7f)*1.4f,12.4f-t));
                Frame(Vector3.Lerp(new Vector3(109,64,114),new Vector3(35,101,96),u),
                    Vector3.Lerp(new Vector3(34,0,26),new Vector3(-24,0,0),u),57);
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
        if (leftLeg) leftLeg.localRotation=restLeft;
        if (rightLeg) rightLeg.localRotation=restRight;
        Destroy(bus.gameObject);
        markActor.SetActive(false);
        locationOpacity=0;
        RenderSettings.fogDensity=oldFog;
        cam.fieldOfView=68;
        Place(arrivalPoint,-90);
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
        yield return SpokenLine("Mark","Opo, La. Kita-kita po tayo roon.");
        yield return Fade(1,.32f);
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
