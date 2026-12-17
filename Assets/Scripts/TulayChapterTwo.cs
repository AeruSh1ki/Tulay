using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public partial class TulayGame
{
    const string ChapterTwoUnlocked="Tulay.Chapter2.Unlocked";
    bool chapterTwoUnlocked;
    bool chapterTwo, chapterTwoEnded;
    readonly List<GameObject> chapterTwoActors=new();
    int chapterTwoStep;
    Vector3 chapterTwoTarget;
    string chapterTwoGoal;
    enum Interior { Outside, Grandparents, Cabin, Bebe }
    Interior room;
    Scene interiorScene;
    GameObject interiorRoot;
    Transform youngerMark;
    readonly List<GameObject> suspendedExterior=new();
    float exteriorFarClip;
    static readonly Vector3 RoomOrigin=new Vector3(0,0,-950);

    Vector3 BankLanding => new Vector3(18*BankScale,BankY,BankFront+1.1f);
    Vector3 BobysWindow => TulayWorld.MapPosition(new Vector3(5,0,22))+new Vector3(-3.2f,0,-2.6f);
    Vector3 GrandparentsPorch => Grandparents+new Vector3(0,.22f,-3.9f);
    Vector3 BebePorch => Bebe+new Vector3(-2.6f,.22f,-3.9f);

    void OpenChapterInterior(Interior destination)
    {
        room=destination;
        bool cabin=room==Interior.Cabin;
        bool bebe=room!=Interior.Grandparents;
        string name=cabin ? "Silid ng gintong bangka" :
            bebe ? "Bahay ni Tita Bebe" : "Bahay nina Lolo at Lola";
        interiorScene=SceneManager.CreateScene(name);
        interiorRoot=new GameObject(name);
        SceneManager.MoveGameObjectToScene(interiorRoot,interiorScene);
        interiorRoot.transform.position=RoomOrigin;
        foreach(Transform child in transform)
        {
            if(!chapterTwo && (child==screen || child==bedsideLamp.transform)) continue;
            if(!child.gameObject.activeSelf || child==player.transform ||
                player.transform.IsChildOf(child)) continue;
            suspendedExterior.Add(child.gameObject);
            child.gameObject.SetActive(false);
        }
        if(world.gameObject!=gameObject && world.gameObject.activeSelf)
        {
            suspendedExterior.Add(world.gameObject);
            world.gameObject.SetActive(false);
        }
        exteriorFarClip=cam.farClipPlane;
        cam.farClipPlane=45;
        var mesh=new TulayDetailMesh();
        float width=bebe?9:6, depth=bebe?9:6;
        const int wall=0x8c7153, wood=0x674a34;
        void Block(float x,float y,float z,float w,float h,float d,int color)
        {
            mesh.Box(x,y,z,w,h,d,color);
            Solid(interiorRoot.transform,new Vector3(x,y,z),new Vector3(w,h,d));
        }
        Block(0,-.12f,0,width,.24f,depth,wood);
        Block(0,2.9f,0,width,.2f,depth,wood);
        for(int side=-1;side<=1;side+=2)
            Block(side*width/2,1.4f,0,.16f,2.8f,depth,wall);
        Block(0,1.4f,-depth/2,width,2.8f,.15f,wall);
        Block(0,1.4f,depth/2,width,2.8f,.15f,wall);
        mesh.Box(0,1.05f,-depth/2+.09f,1.1f,2.1f,.1f,wood);
        mesh.Round(.38f,1.02f,-depth/2+.2f,.07f,.07f,.075f,0xd9a457);
        mesh.Box(0,2.68f,0,.64f,.09f,.26f,0xffdf9d,0,215);
        Shader.SetGlobalVector("_DinnerLight",RoomOrigin+new Vector3(0,2.24f,.15f));
        // Timber floor, skirting and curtained side windows.
        for(int i=1;i<width*4;i++)
            mesh.Box(i*.25f-width/2,.002f,0,.008f,.004f,depth,0x402c22);
        foreach(int s in new[]{-1,1})
        {
            float x=s*(width/2-.11f);
            mesh.Box(x,.103f,0,.075f,.2f,depth,wood);
            mesh.Box(0,.103f,s*(depth/2-.11f),width,.2f,.075f,wood);
            mesh.Box(x,1.75f,0,.06f,1.28f,1.9f,0x283c46);
            for(int k=-2;k<=2;k++)
                mesh.Box(x-s*.042f,1.75f,k*.47f,.055f,1.3f,.045f,wood);
            for(int k=-1;k<=1;k++)
                mesh.Box(x-s*.06f,1.75f+k*.63f,0,.09f,.055f,2.1f,wood);
            for(int k=0;k<8;k++)
                mesh.Box(x-s*(.11f+k%2*.05f),1.76f,(k<4?-1:1)*(.73f+k%4*.092f),
                    .064f,1.57f,.105f,k%2==0?0x50736b:0x354e49);
            mesh.Box(0,2.74f,s*1.65f,width,.12f,.15f,wood);
        }
        void Bedding(float x,float top,float z,float w,float d)
        {
            mesh.Box(x,top+.035f,z,w,.07f,d,0xd9bf91);
            mesh.Round(x,top+.145f,z+d*.33f,w*.41f,.106f,d*.14f,0xf5dfb4);
            mesh.Box(x,top+.09f,z-d*.2f,w+.02f,.04f,d*.6f,0x913f33);
            for(int k=-3;k<=3;k++)
                mesh.Box(x+w*k*.133f,top+.114f,z-d*.2f,.023f,.009f,d*.6f,0xd39d58);
        }
        if(bebe)
        {
            Bedding(3.74f,.58f,3.5f,1.05f,1.37f);
            Bedding(3.74f,.58f,1.43f,1.05f,1.45f);
            Block(0,.76f,.15f,2.7f,.12f,1.25f,wood);
            foreach(int x in new[]{-1,1})
            foreach(int z in new[]{-1,1})
                mesh.Box(x*1.18f,.35f,.15f+z*.48f,.11f,.7f,.11f,wood);
            for(int side=-1;side<=1;side+=2)
                {
                    Block(0,.414f,side*.97f+.15f,2.75f,.072f,.36f,wood);
                    foreach(int end in new[]{-1,1})
                        mesh.Box(end*1.22f,.19f,side*.97f+.15f,.11f,.38f,.28f,wood);
                    mesh.Round(side*1.69f,.414f,.15f,.26f,.036f,.26f,wood,1);
                    mesh.Box(side*1.69f,.19f,.15f,.16f,.38f,.16f,wood);
                }
            Block(-2.8f,.49f,3.8f,2.5f,.98f,.75f,wood);
            // Full-height doorway openings to both sleeping areas.
            Block(2.3f,1.4f,2.06f,.14f,2.8f,1.36f,wall);
            Block(2.3f,1.4f,4.14f,.14f,2.8f,.72f,wall);
            Block(3.38f,1.4f,2.7f,2.15f,2.8f,.13f,wall);
            Block(3.74f,.29f,3.5f,1.05f,.58f,1.37f,0x78816b);
            Block(3.74f,.29f,1.43f,1.05f,.58f,1.45f,0x81745e);
            Block(-3.47f,.44f,-2.1f,1.25f,.88f,.68f,0x526057);
            if(!chapterTwo)
            {
                var spread=new TulayDetailMesh();
                AddMealFood(spread);
                spread.Build(interiorRoot.transform,"Handaan",new Vector3(0,-.063f,-.61f),wardrobe.Paint)
                    .localScale=new Vector3(.68f,1,.76f);
            }
            else for(int i=-2;i<=2;i++)
                mesh.Round(i*.5f,.84f,.04f,.16f,.025f,.16f,0xc0b9a0,1,10);
            for(int i=0;i<6;i++)
                mesh.Round(-3.36f,1.01f+i*.045f,3.76f,.23f,.029f,.23f,0xf0deb4,1.18f);
            mesh.Round(-2.44f,1.14f,3.76f,.24f,.16f,.24f,0x385354);
            mesh.Round(-2.44f,1.31f,3.76f,.26f,.04f,.26f,0xb5aa90);
            if(cabin)
                mesh.Box(-1.8f,1.44f,depth/2-.085f,2.1f,1.04f,.04f,0x253f4b);
        }
        else
        {
            Bedding(-2.04f,.6f,.86f,1.48f,2.45f);
            Bedding(-2.03f,.54f,-1.83f,1.22f,1.75f);
            Block(-2.04f,.3f,.86f,1.48f,.6f,2.45f,0x717450);
            Block(-2.03f,.27f,-1.83f,1.22f,.54f,1.75f,0x8b7463);
            Block(1.86f,.7f,1.06f,1.42f,.12f,1.1f,wood);
            foreach(int x in new[]{-1,1})
            foreach(int z in new[]{-1,1})
                mesh.Box(1.86f+x*.59f,.32f,1.06f+z*.42f,.08f,.64f,.08f,wood);
            Block(2.05f,.43f,-1.38f,.65f,.48f,.51f,wood);
            Block(1.96f,.48f,2.47f,1.56f,.96f,.63f,wood);
            mesh.Round(2,.81f,1,.092f,.085f,.092f,0xafa28d,1,9);
            mesh.Box(1.63f,.771f,.83f,.23f,.019f,.28f,0xcaba91);
        }
        if(!chapterTwo) FurnishFamilyRoom(bebe,mesh);
        mesh.Build(interiorRoot.transform,"House interior",Vector3.zero,wardrobe.Paint);
        if(!chapterTwo)
        {
            Place(RoomOrigin+new Vector3(0,.04f,-depth/2+1.25f),0);
            Physics.SyncTransforms();
            return;
        }
        if(!bebe)
        {
            if(chapterTwoStep<9)
                ChapterTwoActor("Lola_Puring",RoomOrigin+new Vector3(-.81f,0,.44f),155,interiorRoot.transform);
        }
        else if(cabin)
        {
            ChapterTwoActor("Lolo_Santor",RoomOrigin+new Vector3(-.7f,0,1.14f),180,interiorRoot.transform,true);
            ChapterTwoActor("Atan",RoomOrigin+new Vector3(.7f,0,1.14f),180,interiorRoot.transform,true);
        }
        else
        {
            ChapterTwoActor("Lola_Puring",RoomOrigin+new Vector3(-1.45f,0,-2),150,interiorRoot.transform);
            ChapterTwoActor("Lolo_Santor",RoomOrigin+new Vector3(-2.65f,0,3.06f),0,interiorRoot.transform);
            ChapterTwoActor("Atan",RoomOrigin+new Vector3(-.7f,0,1.14f),180,interiorRoot.transform,true);
            ChapterTwoActor("Nine",RoomOrigin+new Vector3(.7f,0,1.14f),180,interiorRoot.transform,true);
            youngerMark=ChapterTwoActor("Mark",RoomOrigin+new Vector3(.62f,0,-3.48f),0,interiorRoot.transform);
            youngerMark.localScale*=.72f;
            youngerMark.gameObject.SetActive(chapterTwoStep>=10);
        }
        Place(RoomOrigin+new Vector3(0,.04f,-depth/2+1.25f),0);
        Physics.SyncTransforms();
    }

    Transform ChapterTwoActor(string model,Vector3 point,float angle,Transform parent,bool seated=false)
    {
        var actor=TulayCharacters.Spawn(model,point,Quaternion.Euler(0,angle,0),wardrobe,seated);
        actor.transform.SetParent(parent,true);
        if(parent==transform) chapterTwoActors.Add(actor);
        return actor.transform;
    }

    void ClearChapterTwoActors()
    {
        foreach(var actor in chapterTwoActors) Destroy(actor);
        chapterTwoActors.Clear();
    }

    void CloseChapterInterior()
    {
        if(!interiorScene.IsValid()) return;
        if(!chapterTwo) RestoreFamilyRoom();
        Shader.SetGlobalVector("_DinnerLight",Bebe+new Vector3(0,2.39f,1));
        room=Interior.Outside;
        interiorRoot.SetActive(false);
        SceneManager.UnloadSceneAsync(interiorScene);
        interiorScene=default;
        interiorRoot=null;
        foreach(var item in suspendedExterior)
            if(item) item.SetActive(true);
        suspendedExterior.Clear();
        cam.farClipPlane=exteriorFarClip;
    }

    void ChapterTwoObjective(Vector3 point,string text)
    {
        chapterTwoTarget=point;
        chapterTwoGoal=text;
    }

    IEnumerator StartChapterTwo()
    {
        chapterTwo=true;
        chapterTwoEnded=savedState.ChapterTwoEnded;
        chapterTwoStep=Mathf.Clamp(savedState.ChapterTwoStep,0,10);
        chapterTwoUnlocked=true;
        PersistState();
        cinematic=true;
        Lock(true);
        yield return Fade(1,.45f);
        cam.fieldOfView=68;
        SetNight();
        OpenChapterInterior(Interior.Grandparents);
        Place(RoomOrigin+new Vector3(-.62f,.04f,-1.56f),-5);
        yield return Fade(0,.65f);
        yield return SpokenLine("Boses sa pintuan","Mark, dalhin mo ’yung tsinelas mo. Nasa baba si Lolo.");
        yield return SpokenLine("Lola Puring","Huwag kang sasagot. Dito lang ako sa tabi mo.");
        ChapterTwoObjective(RoomOrigin+new Vector3(1.86f,0,.35f),"Suriin ang sulat sa mesa");
        cinematic=false;
    }

    void UpdateChapterTwo()
    {
        if(cinematic || talking || chapterTwoEnded) return;
        if(Input.GetKeyDown(KeyCode.Escape)) SetPaused(!paused);
        if(paused) return;
        if(Input.GetKeyDown(KeyCode.F))
        {
            flashlightOn=!flashlightOn;
            ApplyLightingProfile();
        }
        yaw+=Input.GetAxis("Mouse X")*2.1f*sensitivity;
        pitch=Mathf.Clamp(pitch-Input.GetAxis("Mouse Y")*2.1f*sensitivity,-80,80);
        player.transform.rotation=Quaternion.Euler(0,yaw,0);
        view.localRotation=Quaternion.Euler(pitch,0,0);
        var movement=player.transform.right*Input.GetAxisRaw("Horizontal")
            +player.transform.forward*Input.GetAxisRaw("Vertical");
        MoveMark(Vector3.ClampMagnitude(movement,1)*(Input.GetKey(KeyCode.LeftShift)?5:3)*Time.deltaTime,
            Input.GetKeyDown(KeyCode.Space));
        if(HandleHouseReturn()) return;
        // Never advance an outdoor objective from a side visit, or vice versa.
        if((room==Interior.Grandparents && chapterTwoStep>=2) ||
            (room==Interior.Outside && chapterTwoStep>=9))
        {
            prompt="";
            return;
        }
        var delta=chapterTwoTarget-player.transform.position;
        bool doorway=chapterTwoStep==1 || chapterTwoStep==8;
        float range=doorway ? 1.15f : 1.55f;
        if(doorway && (chapterTwoStep==1 ? player.transform.forward.z>-.25f : player.transform.forward.z<.25f))
        {
            prompt="";
            return;
        }
        prompt=delta.sqrMagnitude<range*range ? chapterTwoGoal : "";
        if(prompt!="" && HousePressed()) StartCoroutine(AdvanceChapterTwo());
    }

    static bool HousePressed() => Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0);

    Vector3 DoorInside => RoomOrigin+Vector3.back*(room==Interior.Bebe ? 4.15f : 2.65f);

    // Keep the story destination while the player steps out or revisits Lola.
    Vector3 TravelTarget
    {
        get
        {
            if(room==Interior.Grandparents && chapterTwoStep>=2) return DoorInside;
            if(room==Interior.Outside && chapterTwoStep>=9) return BebePorch;
            return chapterTwoTarget;
        }
    }

    bool HandleHouseReturn()
    {
        bool inside=room==Interior.Grandparents || room==Interior.Bebe;
        if(room==Interior.Cabin || (chapterTwo && chapterTwoStep<2)) return false;
        bool bebe=inside ? room==Interior.Bebe :
            (!chapterTwo || chapterTwoStep>=9) && (player.transform.position-BebePorch).sqrMagnitude<5f;
        var door=inside ? DoorInside : bebe ? BebePorch : GrandparentsPorch;
        var offset=player.transform.position-door;
        if(Mathf.Abs(offset.x)>1.05f || Mathf.Abs(offset.y)>.8f || Mathf.Abs(offset.z)>1.25f)
            return false;
        if(inside && player.transform.forward.z>-.25f) return false;
        if(!inside && player.transform.forward.z<.25f) return false;
        prompt=inside ? "Lumabas" : bebe ? "Pumasok kina Tita Bebe" : "Pumasok kina Lola";
        offerMeal=false;
        if(HousePressed()) StartCoroutine(ChangeHouse(inside,bebe));
        return true;
    }

    IEnumerator ChangeHouse(bool leaving,bool bebe)
    {
        cinematic=true;
        prompt="";
        yield return Fade(1,.24f);
        if(leaving)
        {
            CloseChapterInterior();
            Place(bebe ? BebePorch : GrandparentsPorch,180);
        }
        else OpenChapterInterior(bebe ? Interior.Bebe : Interior.Grandparents);
        yield return Fade(0,.28f);
        cinematic=false;
    }

    IEnumerator AdvanceChapterTwo()
    {
        cinematic=true;
        prompt="";
        int beat=chapterTwoStep++;
        if(chapterTwoStep>10) chapterTwoStep=10;
        PersistState();
        switch(beat)
        {
            case 0:
                yield return SpokenLine("Sulat ni Lolo","2:17 — Sunduin si Atan.");
                yield return SpokenLine("Lola Puring","Dalhin mo ’yung susi. Kapag narinig mo ako sa labas, tanungin mo kung nasaan ’yan.");
                ChapterTwoObjective(RoomOrigin+new Vector3(0,0,-2.64f),"Lumabas ng bahay");
                break;
            case 1:
                yield return Fade(1,.4f);
                CloseChapterInterior();
                Place(GrandparentsPorch,180);
                ChapterTwoObjective(BobysWindow,"Tingnan ang paskil sa tindahan");
                yield return Fade(0,.6f);
                break;
            case 2:
                yield return SpokenLine("Mark","Atan. Lumang paskil ’to. Binura nila ang pangalan sa ilalim ng ‘Huling kasama.’");
                yield return SpokenLine("Johann","Kuya, narinig ko si Lolo sa biladan. Sumagot ako, pero bigla siyang tumahimik.");
                ChapterTwoActor("Nine",BankLanding+Vector3.right*.9f,225,transform);
                ChapterTwoActor("Johann",BankLanding+Vector3.right*2,225,transform);
                ChapterTwoObjective(BankLanding,"Umakyat sa biladan ng palay");
                break;
            case 3:
                yield return SpokenLine("Nine","Kuya Mark? Galit pa ba si Nanay tungkol sa sapatos ko?");
                for(int i=0;i<3;i++)
                {
                    if(knockClip) effects.PlayOneShot(knockClip,.75f);
                    yield return new WaitForSeconds(.68f);
                }
                yield return SpokenLine("Boses sa hagdan","Nasa akin ang susi.");
                yield return SpokenLine("Johann","Kuya, tingnan mo ’yung ilog. Nandiyan si Lolo.");
                shipSurface=new Material(Resources.Load<Shader>("TulayVessel"));
                shipFabric=new Material(shipSurface);
                shipFabric.EnableKeyword("CANVAS");
                lampHaze=new Material(Resources.Load<Shader>("TulayLantern"));
                boat=new TulayGoldenShip().Build(transform,
                    new Vector3(BankLanding.x+2.7f,.28f,49*BankScale),shipSurface,shipFabric,lampHaze).gameObject;
                ChapterTwoObjective(new Vector3(BankLanding.x+2.7f,BankY,BankBack-.65f),"Sumakay sa gintong bangka");
                break;
            case 4:
                yield return Fade(1,.4f);
                ClearChapterTwoActors();
                DisposeShip();
                OpenChapterInterior(Interior.Cabin);
                ChapterTwoObjective(RoomOrigin+new Vector3(-1.65f,0,.18f),"Basahin ang talaan ng mga pasahero");
                yield return Fade(0,.6f);
                yield return SpokenLine("Atan","Naayos mo ba ’yung kadena ng bisikleta natin?");
                break;
            case 5:
                yield return SpokenLine("Talaan","Nine — Nakauwi. Atan — Naiwan. Mark — Nakauwi.");
                yield return SpokenLine("Lolo Santor","Ikaw ’yung unang nakuha sa tubig. Si Atan ang naiwan sa upuan mo.");
                yield return SpokenLine("Atan","Kapag sumagot ka sa tumatawag, puwede ka nang ilista. Basahin mo ’yung bagong pangalan.");
                ChapterTwoObjective(RoomOrigin+new Vector3(1.64f,0,.13f),"Tingnan ang huling pangalan");
                break;
            case 6:
                yield return SpokenLine("Talaan","Johann — Naiwan.");
                yield return SpokenLine("Nine","Iabot mo sa akin ang libro. Susunduin ko silang dalawa.");
                ChapterTwoObjective(RoomOrigin+new Vector3(0,0,-3.9f),"Iabot kay Nine ang talaan");
                break;
            case 7:
                yield return SpokenLine("Lolo Santor","Pag-uwi mo, pakisabi kay Puring na hindi ko nakalimutan ’yung kape niya.");
                yield return Fade(1,.5f);
                CloseChapterInterior();
                Place(BankLanding,180);
                villageHour=6;
                SetDark(false);
                sun.intensity=.9f;
                Shader.SetGlobalFloat("_TulayNight",.12f);
                ChapterTwoObjective(BebePorch,"Pumunta sa bahay ni Tita Bebe");
                yield return Fade(0,.85f);
                break;
            case 8:
                yield return Fade(1,.5f);
                OpenChapterInterior(Interior.Bebe);
                ChapterTwoObjective(RoomOrigin+new Vector3(-1.6f,0,-.3f),"Lumapit sa hapag");
                yield return Fade(0,.65f);
                break;
            case 9:
                yield return SpokenLine("Nine","Nakatulog na si Atan. Kanina pa siya nakaupo riyan.");
                youngerMark.gameObject.SetActive(true);
                yield return SpokenLine("Batang Mark","Lola! Sabi ko kay Atan sandali lang. Nakauwi na ba siya?");
                yield return SpokenLine("Lola Puring","Kaninang umaga lang kita sinundo, Mark.");
                yield return SpokenLine("Mark","’Yung singsing sa kamay niya. Galing sa bangka.");
                yield return SpokenLine("Lolo Santor","Buong pangalan mo muna. Para alam ko kung kanino ’tong plato.");
                ChapterTwoObjective(RoomOrigin+new Vector3(-2.45f,0,2.38f),"Pigilan siyang sumagot");
                break;
            case 10:
                if(knockClip) effects.PlayOneShot(knockClip,1);
                yield return Fade(1,.45f);
                chapterTwoEnded=true;
                PersistState();
                yield return SpokenLine("Mark","Hindi pa tapos ang tulay.");
                Lock(false);
                fade=0;
                break;
        }
        cinematic=false;
    }
}
