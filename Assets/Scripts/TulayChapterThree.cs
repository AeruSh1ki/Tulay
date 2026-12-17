using System.Collections;
using UnityEngine;

public partial class TulayGame
{
    int thirdStep, knocks;
    float listeningTime;
    float quietSeconds;
    bool thirdEnded, askedLolo, rodeHome, silent=true;
    GameObject thirdMarker;
    Vector3 Yard => GrandparentsPorch+Vector3.back*2;
    Vector3 UnderBridge => TulayWorld.MapPosition(new Vector3(56,0,40));
    Vector3 BikeStart => new Vector3(BankLanding.x,0,BankFront-StairRun-2);

    IEnumerator StartThird()
    {
        stage=Stage.Third;
        cinematic=true;
        Lock(true);
        var replay=savedState.RestartThird();
        thirdCheckpoint=replay.ThirdCheckpoint;
        photoMask=replay.PhotoMask;
        LoadInventory(true);
        PersistState();
        cam.fieldOfView=68;
        SetNight();
        OpenChapterInterior(Interior.Bebe);
        ChapterTwoObjective(DoorInside,"Lumabas ng bahay");
        yield return Fade(0,.35f);
        cinematic=false;
    }

    GameObject ThirdProp(string label,Vector3 at,Vector3 size)
    {
        var prop=GameObject.CreatePrimitive(PrimitiveType.Cube);
        prop.name=label;
        prop.transform.position=at;
        prop.transform.localScale=size;
        prop.GetComponent<BoxCollider>().isTrigger=true;
        return prop;
    }

    void ThirdGoal(Vector3 at,string goal)
    {
        ChapterTwoObjective(at,goal);
        prompt="";
    }

    void AdvanceThird(int objective)
    {
        if(!ChapterThree.CanAdvance(thirdStep,objective,knocks,itemMask,photoMask,rodeHome,flashlightOn,silent)) return;
        thirdStep++;
        if(ChapterThree.Valid(thirdStep))
        {
            thirdCheckpoint=thirdStep;
            if(thirdStep==7) chapterThreeCompleted=true;
            PersistState();
        }
        // TODO final dialogue, scares and audio. Visual counters stand in for knocks.
        switch(thirdStep)
        {
            case 1:
                ThirdGoal(Yard,"Tanungin si Lolo sa pangalan");
                break;
            case 2:
                var cover=ThirdProp("Taguan",BankLanding+new Vector3(-1,.75f,0),new Vector3(.8f,1.5f,.8f));
                RegisterHideSpot(cover.AddComponent<TulayHideSpot>());
                activeHideSpot.System.ListeningStarted+=BeginListening;
                ThirdGoal(cover.transform.position,"Magtago sa biladan");
                break;
            case 3:
                thirdMarker=ThirdProp("Marka",BankLanding+new Vector3(1,1,0),Vector3.one*.45f);
                thirdMarker.AddComponent<TulayPhotoMark>().id=0;
                ThirdGoal(thirdMarker.transform.position,"Kunan ng larawan ang marka");
                break;
            case 4:
                bicycle.SetPositionAndRotation(BikeStart,Quaternion.Euler(0,270,0));
                FitBicycle(BikeStart,Vector3.left,true);
                ThirdGoal(bicycle.position,"Sumakay sa bisikleta");
                break;
            case 5:
                var floor=ThirdProp("Chapter III gravel footing",new Vector3(37*BankScale,-.26f,40*BankScale),new Vector3(44*BankScale,.2f,4*BankScale));
                floor.GetComponent<BoxCollider>().isTrigger=false;
                ThirdGoal(BankLanding,"Dalhin ang ilaw sa biladan");
                break;
            case 6:
                ThirdProp("Dulo",UnderBridge+Vector3.right*3+Vector3.up*.25f,Vector3.one*.5f);
                ThirdGoal(UnderBridge+Vector3.right*3,"Manahimik sa hangganan");
                break;
            case 7:
                thirdEnded=true;
                ResetHideSystem();
                Lock(false);
                break;
        }
    }

    void BeginListening()
    {
        knocks=0;
        listeningTime=0;
        silent=true;
    }

    void ThirdHide()
    {
        activeHideSpot.Tick(Time.deltaTime);
        UpdateHidePresentation();
        if(activeHideSpot.System.State!=HideState.HiddenListening) return;
        listeningTime+=Time.deltaTime;
        knocks=Mathf.Min(3,Mathf.FloorToInt(listeningTime));
        prompt="Lumabas sa pinagtataguan";
        chapterTwoGoal="Makinig: "+knocks+" / 3";
        if(!HousePressed()) return;
        silent=knocks==3;
        activeHideSpot.ExecuteHide(HideContext(true));
        UpdateHidePresentation();
        if(silent) AdvanceThird(2);
        else chapterTwoGoal="Magtago sa biladan";
    }

    void UpdateThird()
    {
        if(thirdEnded || cinematic || talking) return;
        bool esc=Input.GetKeyDown(KeyCode.Escape);
        bool bag=Input.GetKeyDown(KeyCode.Tab)||Input.GetKeyDown(KeyCode.I);
        bool map=Input.GetKeyDown(KeyCode.M);
        if(mapOpen) { if(esc||map) SetMapOpen(false); return; }
        if(inventoryOpen) { if(esc||bag) SetInventoryOpen(false); return; }
        if(esc) { SetPaused(!paused); return; }
        if(paused) return;
        prompt="";
        float turn=Input.GetAxis("Mouse X")*2.1f*sensitivity;
        pitch=Mathf.Clamp(pitch-Input.GetAxis("Mouse Y")*2.1f*sensitivity,-80,80);
        if(riding)
        {
            if(!ridingMotorcycle && Vector3.Distance(player.transform.position,Yard)<10) rodeHome=true;
            prompt="Bumaba";
            RideBicycle(turn);
            if(!riding && !rodeHome) ThirdGoal(bicycle.position,"Sumakay sa bisikleta");
            return;
        }
        yaw+=turn;
        player.transform.rotation=Quaternion.Euler(0,yaw,0);
        view.localRotation=Quaternion.Euler(pitch,0,0);
        if(HidingActive) { ThirdHide(); return; }
        if(bag) { SetInventoryOpen(true); return; }
        if(map && room==Interior.Outside)
        {
            if(thirdStep==1 && askedLolo) { AdvanceThird(1); }
            SetMapOpen(true);
            return;
        }
        if(Input.GetKeyDown(KeyCode.F)) { flashlightOn=!flashlightOn; ApplyLightingProfile(); }
        var move=player.transform.right*Input.GetAxisRaw("Horizontal")+player.transform.forward*Input.GetAxisRaw("Vertical");
        MoveMark(Vector3.ClampMagnitude(move,1)*(Input.GetKey(KeyCode.LeftShift)?5:3)*Time.deltaTime,Input.GetKeyDown(KeyCode.Space));
        bool near=Vector3.Distance(player.transform.position,chapterTwoTarget)<2.6f;
        bool use=HousePressed();
        if(room==Interior.Bebe)
        {
            if(near) prompt="Lumabas";
            if(!near || !use) return;
            CloseChapterInterior();
            Place(BebePorch,180);
            ChapterTwoActor("Lolo_Santor",Yard+Vector3.right,180,transform);
            foreach(var site in new[]{BebePorch+Vector3.back*2,Yard})
                for(int i=0;i<5;i++)
                    ThirdProp("Basang bakas",site+new Vector3(-.38f*i,.05f,.16f*(i%2)),new Vector3(.25f,.02f,.12f));
            ThirdGoal(Yard,"Sundan ang basang bakas");
            return;
        }
        switch(thirdStep)
        {
            case 0:
                if(near) AdvanceThird(0);
                break;
            case 1:
                if(near && !askedLolo)
                {
                    prompt=chapterTwoGoal;
                    if(use)
                    {
                        askedLolo=true;
                        CollectItem(3);
                        CollectItem(4);
                        ThirdGoal(BankLanding,"M   Hanapin ang biladan");
                    }
                }
                break;
            case 2:
                if(HandleHideSpot()) UpdateHidePresentation();
                break;
            case 3:
                if((photoMask&1)==0)
                {
                    HandlePhotograph();
                    if((photoMask&1)!=0) chapterTwoGoal="Ihambing ang sulat at talaan";
                }
                else if(near)
                {
                    prompt=chapterTwoGoal;
                    if(use) { GrantWetLedgerFragment(); AdvanceThird(3); }
                }
                break;
            case 4:
                if(!rodeHome && QueryBicycle().Available && !QueryBicycle().Motor && OfferBicycle())
                {
                    if(riding) ThirdGoal(Yard,"Bumalik kay Lolo");
                    return;
                }
                if(rodeHome && near) { prompt="Iulat kay Lolo"; if(use) AdvanceThird(4); }
                break;
            case 5:
                if(!near) return;
                if(!flashlightOn) { prompt="F   Buksan ang ilaw"; return; }
                if(chapterTwoTarget==BankLanding)
                {
                    ThirdProp("Hangganan",UnderBridge+Vector3.up,Vector3.one*.5f);
                    ThirdGoal(UnderBridge,"Siyasatin sa ilalim ng tulay");
                }
                else { prompt=chapterTwoGoal; if(use) AdvanceThird(5); }
                break;
            case 6:
                if(!near || use) quietSeconds=0;
                else quietSeconds+=Time.deltaTime;
                if(quietSeconds>=2) AdvanceThird(6);
                break;
        }
    }
}
