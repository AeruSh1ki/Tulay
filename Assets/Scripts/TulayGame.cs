using UnityEngine;
using System.Collections;

public partial class TulayGame : MonoBehaviour
{
    enum Stage { Title, Visit, Meal, Johann, Bridge, Home, Dream, End, Third }
    Stage stage;
    TulayWorld world;
    TulayWardrobe wardrobe;
    GameObject player, dreamMan, boat, dreamHand, markActor, johannActor;
    Transform strangerHead;
    Material strangerSkin;
    BoxCollider mealTarget, johannTarget, bedTarget;
    Texture2D titleArt;
    Camera cam;
    CharacterController controller;
    Transform view;
    float yaw, pitch, fade;
    float sensitivity=1f, volume=.65f, nextStep;
    AudioClip stepClip, cueClip;
    AudioSource effects;
    bool showSettings;
    string speaker="", dialogue="", prompt="";
    bool talking, cinematic, paused;
    bool offerMeal;
    TulayHideSpot activeHideSpot;
    bool hideFlashlightBefore;
    HideState lastHideState=HideState.NotHiding;
    bool HidingActive => HideGuards.IsHiding(activeHideSpot==null?(HideState?)null:activeHideSpot.System.State);
    float verticalSpeed;
    Light sun, fill;
    Material runtimeSky;
    bool night;
    readonly RaycastHit[] interactionHits=new RaycastHit[48];
    TulayPerformance performance;
    TulayVillageLife villageLife;
    AudioSource ambience;
    Vector3 Bebe => TulayWorld.MapPosition(TulayWorld.BebeHome);
    Vector3 Grandparents => TulayWorld.MapPosition(TulayWorld.GrandparentsHome);
    Vector3 Johann => Bebe+new Vector3(7.8f,0,-5.5f);
    readonly string[] mealNames={"Lola Puring","Lolo Santor","Auntie Bebe","Mark"};
    readonly string[] mealLines={
        "Kain na, Mark. Ang tagal mong hindi nakauwi rito.",
        "Mabuti at nakadalaw ka. Kumusta ang buhay sa Maynila?",
        "Kumpleto rin tayo sa wakas. Kuha ka pa ng ulam.",
        "Ang sarap nito. Na-miss ko 'to."
    };
    readonly string[] talkNames={"Johann","Mark","Johann","Mark"};
    readonly string[] talkLines={
        "Kuya Mark, may narinig ka na ba tungkol kina Atan at Nine?",
        "Bakit? Mga kalaro ko 'yon dati. Kumusta na sila?",
        "May kumakalat na tsismis dito. May mga kabataang nawawala raw sa purok. Kasama raw sila.",
        "Ha? Kailan pa?"
    };
    void Start()
    {
        var environment=Resources.Load<GameObject>("SpillwayEnvironment");
        if(environment!=null)
            world=Instantiate(environment).GetComponent<TulayWorld>();
        else
        {
            world=gameObject.AddComponent<TulayWorld>();
            world.Build();
        }
        world.StartRiverCurrent();
        RenderSettings.fog=true; RenderSettings.fogMode=FogMode.ExponentialSquared;
        runtimeSky=new Material(Resources.Load<Shader>("TulaySky"));
        RenderSettings.skybox=runtimeSky;
        RenderSettings.fogDensity=.0052f; RenderSettings.fogColor=new Color(.63f,.72f,.76f);
        var lightObj=new GameObject("Sun"); sun=lightObj.AddComponent<Light>();
        sun.type=LightType.Directional; sun.intensity=1.15f; sun.color=new Color(1f,.77f,.53f);
        lightObj.transform.rotation=Quaternion.Euler(24,-35,0);
        sun.shadows=LightShadows.Soft;
        fill=new GameObject("Porch light").AddComponent<Light>(); fill.type=LightType.Point;
        fill.transform.position=Bebe+Vector3.up*2.6f;fill.range=10;fill.intensity=1.2f;
        fill.color=new Color(1,.72f,.4f);
        player=new GameObject("Mark"); controller=player.AddComponent<CharacterController>();
        controller.height=1.75f;controller.radius=.28f;controller.center=new Vector3(0,.875f,0);
        var cameraObj=new GameObject("First person camera");cameraObj.transform.SetParent(player.transform);
        cameraObj.transform.localPosition=new Vector3(0,1.62f,0);
        cam=cameraObj.AddComponent<Camera>(); cam.fieldOfView=68;cam.nearClipPlane=.06f;
        cam.gameObject.tag="MainCamera"; cameraObj.AddComponent<AudioListener>(); view=cameraObj.transform;
        performance=gameObject.AddComponent<TulayPerformance>();
        performance.Initialize(world.gameObject, view);
        ApplyLightingProfile();
        wardrobe=new TulayWardrobe();
        DressSpillway();
        BuildNightTrail();
        LoadOptions();
        ConfigureGrade();
        InitializeSaves();
        markActor=TulayCharacters.Spawn("Mark",Vector3.zero,Quaternion.identity,wardrobe);
        markActor.name="Mark character rig";
        TulayBackpack.Attach(markActor.transform);
        markActor.SetActive(false);
        Place(Bebe+new Vector3(-2.6f,.2f,-7.4f),0);
        BuildFamilyMeal();
        johannActor=TulayCharacters.Spawn("Johann",Johann,Quaternion.Euler(0,180,0),wardrobe);
        mealTarget=InteractionTarget("Meal",Bebe+new Vector3(0,.85f,1),new Vector3(4,.35f,1.6f));
        johannTarget=InteractionTarget("Johann",Johann+Vector3.up*.9f,new Vector3(.8f,1.8f,.8f));
        RegisterConversation("Johann",johannActor,johannTarget);
        SpawnNeighbors();
        SpawnResidents();
        villageLife=gameObject.AddComponent<TulayVillageLife>();
        villageLife.Initialize();
        bedTarget=InteractionTarget("Bed",Grandparents+new Vector3(-2,.92f,1),new Vector3(2.2f,.4f,3));
        BuildLanterns();
        SetupAudio(); titleArt=Resources.Load<Texture2D>("Title");
        SetupAtmosphere();
        SetupTraffic();
        ParkAtGrandparents();
        SetupScore();
        SetupItems();
        stage=Stage.Title; Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
        ResetHideSystem();
    }
    public void RegisterHideSpot(TulayHideSpot spot) { activeHideSpot=spot; lastHideState=spot==null?HideState.NotHiding:spot.System.State; }
    void ResetHideSystem() { if(HidingActive || lastHideState!=HideState.NotHiding) { flashlightOn=hideFlashlightBefore; ApplyLightingProfile(); } if(activeHideSpot!=null) activeHideSpot.Reset(); lastHideState=HideState.NotHiding; }
    InteractionContext HideContext(bool interact=false) => new(cinematic,paused,talking,riding,inventoryOpen,mapOpen,stage==Stage.Title,stage==Stage.End,night,chapterTwo,chapterTwoUnlocked,interact);
    void UpdateHidePresentation()
    {
        if(activeHideSpot==null) return;
        var state=activeHideSpot.System.State;
        if(state==HideState.Entering && lastHideState==HideState.NotHiding) { hideFlashlightBefore=flashlightOn; flashlightOn=false; ApplyLightingProfile(); StartCoroutine(HideFadeIn()); }
        if(state==HideState.Exiting && lastHideState==HideState.HiddenListening) StartCoroutine(HideFadeOut());
        if(state==HideState.HiddenListening) { flashlightOn=false; ApplyLightingProfile(); }
        if(state==HideState.NotHiding && lastHideState==HideState.Exiting) { flashlightOn=hideFlashlightBefore; ApplyLightingProfile(); StartCoroutine(Fade(0,.2f)); }
        lastHideState=state;
    }
    IEnumerator HideFadeIn() { yield return Fade(1,.2f); yield return Fade(0,.2f); }
    IEnumerator HideFadeOut() { yield return Fade(1,.2f); }
    bool HandleHideSpot()
    {
        if(activeHideSpot==null || activeHideSpot.GetComponent<Collider>()==null) return false;
        var context=HideContext(Input.GetKeyDown(KeyCode.E)||Input.GetMouseButtonDown(0));
        var query=activeHideSpot.QueryHide(context);
        if(!query.Available || !LookingAt(activeHideSpot.GetComponent<Collider>() as BoxCollider,query.Range)) return false;
        prompt=query.Prompt;
        if(context.InteractPressed) activeHideSpot.ExecuteHide(context);
        return true;
    }
    readonly System.Collections.Generic.List<Transform> dinnerGuests=new();
    void BuildFamilyMeal()
    {
        var p=Bebe;
        foreach(float x in new[]{-1.3f,2.1f})
            foreach(float z in new[]{.55f,1.45f})
                world.Box(p+new Vector3(x,.43f,z),new Vector3(.13f,.65f,.13f),"624630");
        foreach(float z in new[]{.02f,1.98f})
            world.Box(p+new Vector3(0,.45f,z),new Vector3(4.4f,.12f,.38f),"73533b",true);
        string[] names={"Lolo_Santor","Lola_Puring","Sho","Netnet","Padang",
                        "Ivan","Cynna","Daniel","David","Danica"};
        for(int i=0;i<names.Length;i++)
        {
            float x,z; float angle;
            if(i<8)
            {
                x=-1.5f+(i%4); z=i<4?.02f:1.98f;
                angle=i<4?0:180;
            }
            else { x=i==8?-2.55f:2.55f;z=1;angle=i==8?90:-90; }
            var actor=TulayCharacters.Spawn(names[i],p+new Vector3(x,.15f,z),Quaternion.Euler(0,angle,0),wardrobe,true);
            dinnerGuests.Add(actor.transform);
            RegisterConversation(names[i],actor);
        }
        var host=TulayCharacters.Spawn("Bebe",p+new Vector3(3.1f,.15f,2.5f),Quaternion.Euler(0,215,0),wardrobe);
        dinnerGuests.Add(host.transform);
        RegisterConversation("Bebe",host);
    }
    BoxCollider InteractionTarget(string label,Vector3 position,Vector3 size)
    {
        var target=new GameObject(label+" interaction");
        target.transform.position=position;
        var collider=target.AddComponent<BoxCollider>();
        collider.isTrigger=true;collider.size=size;
        return collider;
    }
    bool LookingAt(BoxCollider target,float range)
    {
        if(target==null) return false;
        int count=Physics.RaycastNonAlloc(view.position,view.forward,interactionHits,range,
            Physics.DefaultRaycastLayers,QueryTriggerInteraction.Collide);
        // A crowded ray can fill the buffer. Fall back to the complete result.
        RaycastHit[] hits=interactionHits;
        if(count==interactionHits.Length)
        {
            hits=Physics.RaycastAll(view.position,view.forward,range,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Collide);
            count=hits.Length;
        }
        float targetDistance=float.PositiveInfinity,blockDistance=float.PositiveInfinity;
        for(int i=0;i<count;i++)
        {
            var hit=hits[i];
            if(hit.collider==target) targetDistance=Mathf.Min(targetDistance,hit.distance);
            else if(!hit.collider.isTrigger && hit.collider!=controller)
                blockDistance=Mathf.Min(blockDistance,hit.distance);
        }
        return targetDistance<blockDistance;
    }
    void BuildLanterns()
    {
        var glow=world.Mat("porch lantern glass",new Color(.74f,.47f,.19f));
        glow.EnableKeyword("_EMISSION");glow.SetColor("_EmissionColor",new Color(.9f,.48f,.15f));
        foreach(var p in new[]{Bebe+new Vector3(-1.65f,2.55f,-3.05f),
                              Grandparents+new Vector3(1.05f,2.30f,-2.98f)})
        {
            world.Shape(PrimitiveType.Cube,p,new Vector3(.22f,.34f,.16f),glow);
            world.Box(p+Vector3.up*.21f,new Vector3(.29f,.07f,.22f),"493d32");
        }
    }
    void SetNight()
    {
        villageHour = 20;
        SetDark(true);
        Shader.SetGlobalFloat("_TulayNight",1);

        sun.intensity=.24f;sun.color=new Color(.58f,.69f,1f);
        sun.transform.rotation=Quaternion.Euler(48,-45,0);
        RenderSettings.ambientLight=new Color(.16f,.24f,.29f);
        RenderSettings.fogColor=new Color(.13f,.19f,.23f);RenderSettings.fogDensity=.008f;
    }
    void ApplyLightingProfile()
    {
        if (performance == null) return;
        sun.shadows = performance.LowPower ? LightShadows.None : LightShadows.Hard;
        fill.enabled = !performance.LowPower;
        if(flashlight!=null)
        {
            QualitySettings.pixelLightCount=performance.LowPower?(flashlightOn?1:0):2;
            flashlight.shadows=performance.LowPower?LightShadows.None:LightShadows.Hard;
        }
    }
    void TogglePerformance()
    {
        if (performance == null) return;
        performance.Toggle();
        ConfigureGrade();
        ApplyLightingProfile();
    }
    void Place(Vector3 p,float angle)
    {
        verticalSpeed=0;
        controller.enabled=false;player.transform.position=p;controller.enabled=true;
        yaw=angle;pitch=0;player.transform.rotation=Quaternion.Euler(0,yaw,0);
        view.localPosition=new Vector3(0,1.62f,0);
        view.localRotation=Quaternion.identity;
    }
    void SetupAudio()
    {
        int rate=22050, count=rate*4;
        var samples=new float[count]; var random=new System.Random(17);
        float last=0;
        for(int i=0;i<count;i++)
        {
            last=last*.97f+((float)random.NextDouble()*2-1)*.03f;
            float t=(float)i/rate;
            float edge=Mathf.Min(1,Mathf.Min(i,count-i-1)/(rate*.005f));
            samples[i]=(last*.32f+Mathf.Sin(t*Mathf.PI*2*55)*.006f)*edge;
        }
        var clip=AudioClip.Create("Night wind",count,1,rate,false);clip.SetData(samples,0);
        ambience=Channel();ambience.clip=clip;ambience.loop=true;
        ambience.volume=0;ambience.Play();
        effects=Channel();
        stepClip=MakeSound("Footstep",.16f,65f,0.22f,13);
        cueClip=MakeSound("Interaction",.22f,155f,0.08f,37);
        sensitivity=PlayerPrefs.GetFloat("Tulay.Sensitivity",1f);
        volume=Mathf.Clamp01(PlayerPrefs.GetFloat("Tulay.Volume",.65f));
    }
    AudioClip MakeSound(string label,float duration,float frequency,float noiseAmount,int seed)
    {
        const int rate=22050;
        int count=(int)(rate*duration);
        var data=new float[count];var random=new System.Random(seed);float rumble=0;
        for(int i=0;i<count;i++)
        {
            float t=(float)i/rate;
            float envelope=Mathf.Exp(-t*24f)*Mathf.Min(1,Mathf.Min(t,duration-t)*200f);
            rumble=rumble*.83f+((float)random.NextDouble()*2-1)*.17f;
            data[i]=(Mathf.Sin(2*Mathf.PI*frequency*t)*.19f+rumble*noiseAmount)*envelope;
        }
        var clip=AudioClip.Create(label,count,1,rate,false);
        clip.SetData(data,0);return clip;
    }
    void Cue() { if(effects!=null && cueClip!=null) effects.PlayOneShot(cueClip,.5f); }
    void OnApplicationFocus(bool focused)
    {
        if(!focused && stage!=Stage.Title && stage!=Stage.End && !cinematic && !talking && !inventoryOpen && !mapOpen)
        { SetPaused(true); }
    }
    void BuildDream()
    {
        // The false awakening starts in the same room where Mark fell asleep.
        // Only the river uses a separate stage outside the village.
        dreamMan=TulayCharacters.Spawn("Mark",Grandparents+new Vector3(1,.16f,1),Quaternion.Euler(0,180,0));
        var silhouette=world.Mat("dream silhouette",new Color(.012f,.016f,.015f));
        foreach(var renderer in dreamMan.GetComponentsInChildren<Renderer>())
        {
            var slots=renderer.sharedMaterials;
            for(int i=0;i<slots.Length;i++) slots[i]=silhouette;
            renderer.sharedMaterials=slots;
        }
        dreamMan.name="Estranghero";
        strangerSkin=new Material(Resources.Load<Shader>("TulayHaunt"));
        strangerHead=TulayRiverStranger.Build(dreamMan.transform,strangerSkin);
        dreamHand=new GameObject("Dream hand");
        dreamHand.transform.SetParent(view,false);
        dreamHand.transform.localPosition=new Vector3(.21f,-.16f,.55f);
        dreamHand.transform.localRotation=Quaternion.Euler(34,0,21);
        var skin=world.Mat("hand",new Color(.32f,.20f,.13f));
        void HandPart(Vector3 position,Vector3 size,Quaternion rotation)
        {
            var part=world.Shape(PrimitiveType.Sphere,Vector3.zero,Vector3.one,skin);
            part.transform.SetParent(dreamHand.transform,false);
            part.transform.localPosition=position;
            part.transform.localScale=size;part.transform.localRotation=rotation;
        }
        HandPart(Vector3.zero,new Vector3(.11f,.15f,.055f),Quaternion.identity);
        HandPart(new Vector3(.01f,-.211f,0),new Vector3(.096f,.39f,.082f),Quaternion.identity);
        for(int i=0;i<4;i++)
            HandPart(new Vector3(-.039f+i*.026f,.091f-(i==3?.018f:0),0),
                new Vector3(.024f,.095f-(i==3?.02f:0),.027f),Quaternion.identity);
        HandPart(new Vector3(-.066f,.019f,0),new Vector3(.028f,.080f,.03f),Quaternion.Euler(0,0,35));
        // Mark's extra little finger sits beside the right thumb.
        HandPart(new Vector3(-.061f,.069f,0),new Vector3(.017f,.063f,.019f),Quaternion.Euler(0,0,16));
        dreamHand.SetActive(false);
        BuildGoldenBoat();
        TulayRiverStranger.Collar(dreamMan.transform,shipSurface);
    }
    void Lock(bool locked) { Cursor.lockState=locked?CursorLockMode.Locked:CursorLockMode.None;Cursor.visible=!locked; }
    bool NearSupper()
    {
        if(stage!=Stage.Meal || room!=Interior.Bebe) return false;
        var nearest=mealTarget.ClosestPoint(view.position);
        return (nearest-view.position).sqrMagnitude<5 &&
               !Physics.Linecast(view.position,nearest,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
    }
    void MoveMark(Vector3 displacement,bool jump)
    {
        const float gravity=19f, jumpHeight=.92f;
        float dt=Time.deltaTime;
        if(controller.isGrounded && verticalSpeed<=0)
            verticalSpeed=jump ? Mathf.Sqrt(2*gravity*jumpHeight) : (riding ? -5f : -3f);

        float rise=verticalSpeed*dt-.5f*gravity*dt*dt;
        verticalSpeed-=gravity*dt;
        var collisions=controller.Move(displacement+Vector3.up*rise);
        if((collisions & CollisionFlags.Above)!=0 && verticalSpeed>0) verticalSpeed=0;
        if((collisions & CollisionFlags.Below)!=0 && verticalSpeed<0) verticalSpeed=-3f;
    }

    void Update()
    {
        if(optionsOpen)
        {
            if(Input.GetKeyDown(KeyCode.Escape)) optionsOpen=false;
            return;
        }
        if(stage==Stage.Third) { UpdateThird(); return; }
        if(activeHideSpot!=null)
        {
            activeHideSpot.Tick(Time.deltaTime);
            if(cinematic || stage==Stage.Title || stage==Stage.End) ResetHideSystem();
            UpdateHidePresentation();
        }
        if(chapterTwo) { UpdateChapterTwo();return; }
        if(stage==Stage.End && talking && fade<=0 && AdvancePressed())
        {
            talking=false;
            dialogue="";
            Theme(Sound.Tulay,2.6f);
        }
        if(stage==Stage.Title || stage==Stage.End) return;
        if(mapOpen)
        {
            if(Input.GetKeyDown(KeyCode.M) || Input.GetKeyDown(KeyCode.Escape)) SetMapOpen(false);
            return;
        }
        if(HidingActive && paused)
        {
            if(Input.GetKeyDown(KeyCode.Escape) && !cinematic && !talking) SetPaused(false);
            return;
        }
        if(HidingActive) { inventoryOpen=false; mapOpen=false; }
        if(!inventoryOpen && !paused && !cinematic && !talking && HideGuards.AllowsMenus(activeHideSpot==null?(HideState?)null:activeHideSpot.System.State) && Input.GetKeyDown(KeyCode.M))
        {
            SetMapOpen(true);
            return;
        }
        if(inventoryOpen)
        {
            if(Input.GetKeyDown(KeyCode.Tab)||Input.GetKeyDown(KeyCode.I)||Input.GetKeyDown(KeyCode.Escape))
                SetInventoryOpen(false);
            return;
        }
        if(!paused && !cinematic && !talking && !HidingActive &&
            (Input.GetKeyDown(KeyCode.Tab)||Input.GetKeyDown(KeyCode.I)))
        { SetInventoryOpen(true);return; }
        if(Input.GetKeyDown(KeyCode.Escape) && !cinematic && !talking)
        {
            SetPaused(!paused);
        }
        if(paused) return;
        if(cinematic || talking) return;
        UpdateVillageClock();
        MoveNeighbors();
        UpdateAtmosphere();
        SwingDoors();
        float mouseTurn=Input.GetAxis("Mouse X")*2.1f*sensitivity;
        pitch=Mathf.Clamp(pitch-Input.GetAxis("Mouse Y")*2.1f*sensitivity,-80,80);
        if(riding)
        {
            RideBicycle(mouseTurn);
            return;
        }
        yaw+=mouseTurn;
        player.transform.rotation=Quaternion.Euler(0,yaw,0);view.localRotation=Quaternion.Euler(pitch,0,0);
        Vector3 move=activeHideSpot!=null && activeHideSpot.System.State!=HideState.NotHiding ? Vector3.zero : player.transform.right*Input.GetAxisRaw("Horizontal")+player.transform.forward*Input.GetAxisRaw("Vertical");
        float speed=Input.GetKey(KeyCode.LeftShift)?5:3;
        // Reserve Space for supper while the dinner prompt is available.
        bool space=Input.GetKeyDown(KeyCode.Space);
        bool joinMeal=space && stage==Stage.Meal && (LookingAt(mealTarget,3.5f) || NearSupper());
        MoveMark(Vector3.ClampMagnitude(move,1)*speed*Time.deltaTime,!HidingActive && space && !joinMeal);
        if(move.sqrMagnitude>.1f && controller.isGrounded && Time.time>=nextStep)
        {
            effects.PlayOneShot(stepClip,.55f);
            nextStep=Time.time+(speed>3?.33f:.50f);
        }
        prompt="";
        if (HandleHouseReturn() || OfferBicycle() || HandleDoors()) return;
        if (room==Interior.Grandparents && stage==Stage.Visit && LookingAt(welcomeTarget,3.5f))
        {
            prompt="Kausapin sina Lolo at Lola";
            if (Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0))
                StartCoroutine(Invitation());
            return;
        }
        if (HandleNightTrail()) return;
        if (HandleHideSpot()) return;
        if (HandleFurniture()) return;
        var person=FindConversation();
        if (person==null && QueryStoreSign())
        {
            offerMeal = false;
            prompt = night ? "Sarado na ang tindahan" : "Tingnan ang karatula";
            if (Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0))
            {
                ExecuteStoreSign();
            }
            return;
        }
        if(person==null && HandlePhotograph()) return;
        var pickupQuery=person==null?QueryPickup():new PickupQuery(-1);
        int pickup=pickupQuery.Id;
        if(person!=null) prompt="Kausapin si "+person.Display;
        if(pickup>=0) prompt=InteractionValues.PickupPrompt(itemNames[pickup]);
        bool aimingAtMeal=room==Interior.Bebe && stage==Stage.Meal && LookingAt(mealTarget,3.5f);
        if(person==null && pickup<0 && aimingAtMeal) prompt="Makisalo";
        // A seated relative can intercept the ray to the table. Keep both choices available.
        offerMeal=aimingAtMeal || NearSupper();
        if(joinMeal)
        {
            offerMeal=false;
            prompt="";
            Cue();
            StartCoroutine(DinnerScene());
            return;
        }
        if(person==null && pickup<0 && room==Interior.Grandparents && stage==Stage.Home && LookingAt(bedTarget,3.5f)) prompt="Matulog";
        if((Input.GetKeyDown(KeyCode.E)||Input.GetMouseButtonDown(0)) && prompt!="")
        {
            prompt="";
            if(pickup>=0) { ExecutePickup(pickupQuery);return; }
            Cue();
            if(person!=null)
                StartCoroutine(CharacterScene(person));
            else if(stage==Stage.Meal) StartCoroutine(DinnerScene());
            else if(stage==Stage.Home) StartCoroutine(Nightmare());
        }
    }
    IEnumerator Fade(float target,float duration)
    {
        float start=fade,t=0;
        while(t<duration) { t+=Time.deltaTime;fade=Mathf.Lerp(start,target,t/duration);yield return null; }
        fade=target;
    }
    IEnumerator Nightmare()
    {
        stage=Stage.Dream;cinematic=true;Lock(true);
        yield return Fade(1,.25f);
        CloseChapterInterior();
        Place(Grandparents+new Vector3(0,.2f,-1.4f),-45);
        yield return Fade(0,.25f);
        FilmCue(Sound.Himbing,1.2f);
        windTarget=.045f;
        distantAudio.Stop();
        speaker="Mark";
        dialogue=Owns(4) ? "Huwag tatawid... Bukas, itatanong ko kay Lolo kung anong nangyari kina Atan at Nine."
                         : "Bukas, tatanungin ko na lang sila tungkol kina Atan at Nine.";
        yield return Dolly(view.position,Grandparents+new Vector3(-.09f,1.53f,-1.34f),
            Grandparents+new Vector3(-1.76f,1.1f,1.3f),57,3.5f);
        dialogue="";yield return Fade(1,1);
        BuildDream();
        var previousFarPlane=cam.farClipPlane;
        cam.farClipPlane=83;
        ReflectShip();
        controller.enabled=false;
        Frame(Grandparents+new Vector3(.12f,1.26f,-1.65f),Grandparents+new Vector3(-2,1.08f,1),61);
        sun.intensity=.16f;fill.intensity=.35f;
        RenderSettings.fogColor=new Color(.009f,.016f,.021f);
        RenderSettings.fogDensity=.29f;
        strangerSkin.SetFloat("_Awake",.24f);
        yield return Fade(0,1);yield return new WaitForSeconds(.7f);
        Frame(view.position,strangerHead.position,58);
        if(knockClip!=null) effects.PlayOneShot(knockClip,.85f);
        yield return new WaitForSeconds(.3f);
        var waiting=dreamMan.transform.position;
        var reachingArm=TulayCharacters.FindBone(dreamMan.transform,"UpperArm_L");
        var forearm=TulayCharacters.FindBone(dreamMan.transform,"Forearm_L");
        var wrist=TulayCharacters.FindBone(dreamMan.transform,"Hand_L");
        var neck=TulayCharacters.FindBone(dreamMan.transform,"Head");
        var startArm=reachingArm.rotation;
        var reach=Quaternion.FromToRotation(wrist.position-reachingArm.position,
            new Vector3(-.11f,-.1f,-1f))*startArm;
        var upright=neck.rotation;
        var close=view.position+new Vector3(.018f,-1.61f,.494f);
        // The arm leads the lunge. Let the viewer see the face for a beat
        // before Mark raises his hand and the room goes black.
        Accent(Sound.Sugod);
        for(float t=0;t<1.07f;t+=Time.deltaTime)
        {
            float rush=Mathf.Clamp01(t/.54f);
            float stare=Mathf.SmoothStep(0,1,Mathf.Clamp01((t-.54f)/.49f));
            dreamMan.transform.position=Vector3.Lerp(waiting,close,rush*rush)-Vector3.forward*(.032f*stare);
            reachingArm.rotation=Quaternion.Slerp(startArm,reach,rush);
            neck.rotation=Quaternion.AngleAxis(15*rush-19*stare,dreamMan.transform.forward)*upright;
            strangerSkin.SetFloat("_Awake",.24f+.76f*rush*rush);
            strangerSkin.SetFloat("_Gape",stare);
            RenderSettings.fogDensity=.29f+.59f*rush;
            Frame(view.position,strangerHead.TransformPoint(new Vector3(0,0,.09f)),58-10*rush);
            yield return null;
        }
        dreamHand.SetActive(true);
        yield return Fade(1,.1f);
        neck.rotation=Quaternion.AngleAxis(13,dreamMan.transform.right)*upright;
        strangerSkin.SetFloat("_Awake",.58f);
        strangerSkin.SetFloat("_Gape",.2f);
        RenderSettings.fogColor=new Color(.09f,.13f,.15f);
        RenderSettings.fogDensity=.035f;
        runtimeSky.EnableKeyword("RIVER");
        Place(new Vector3(300,0,6),0);
        controller.enabled=false;
        view.localPosition=Vector3.up*1.22f;
        cam.fieldOfView=63;
        dreamMan.transform.position=new Vector3(300,0,7.15f);
        reachingArm.rotation=reach;
        forearm.Rotate(dreamMan.transform.right,-13,Space.World);
        void HoldWrist(float elapsed)
        {
            float reveal=Mathf.SmoothStep(0,1,(elapsed-.45f)/1.65f);
            strangerSkin.SetFloat("_Awake",.25f+.75f*reveal);
            strangerSkin.SetFloat("_Gape",.16f+.6f*reveal);
            cam.fieldOfView=74-14*reveal;
            view.rotation=reduceMotion ? Quaternion.Euler(-10,18*(1-reveal),0) : Quaternion.Euler(-10+Mathf.Sin(elapsed*8)*2,18*(1-reveal),Mathf.Sin(elapsed*6)*2);
            dreamHand.transform.position=wrist.position+new Vector3(.022f,-.076f,-.046f);
            dreamHand.transform.localRotation=Quaternion.Euler(31,0,21+Mathf.Sin(elapsed*11)*5);
        }
        HoldWrist(0);
        Accent(Sound.Hila);
        windTarget=.52f;
        yield return Fade(0,.15f);
        var startPlayer=player.transform.position;
        var startMan=dreamMan.transform.position;
        for(float elapsed=0;elapsed<2.6f;elapsed+=Time.deltaTime)
        {
            float progress=Mathf.SmoothStep(0,1,elapsed/2.6f);
            var travel=Vector3.forward*(progress*9);
            dreamMan.transform.position=startMan+travel;
            player.transform.position=startPlayer+travel;
            HoldWrist(elapsed);
            yield return null;
        }
        yield return Fade(1,.3f);
        Destroy(dreamHand);
        Destroy(dreamMan);
        Destroy(strangerSkin);
        Destroy(landing);
        Frame(ShipStart,ShipFocus,ShipLens);
        FilmCue(Sound.Ginto);
        windTarget=.22f;
        yield return Fade(0,.7f);
        yield return Dolly(ShipStart,ShipEnd,ShipFocus,ShipLens,4.8f);
        yield return new WaitForSeconds(.8f);
        windTarget=0;
        yield return Fade(1,.35f);yield return new WaitForSeconds(.7f);
        runtimeSky.DisableKeyword("RIVER");
        cam.farClipPlane=previousFarPlane;
        DisposeShip();
        Place(Grandparents+new Vector3(.35f,.2f,-.92f),-45);
        Frame(view.position,Grandparents+new Vector3(-1.55f,1.04f,1.25f),68);
        sun.intensity=.24f;fill.intensity=2;
        RenderSettings.fogColor=new Color(.13f,.19f,.23f);RenderSettings.fogDensity=.008f;
        windTarget=.32f;
        Accent(Sound.Gising);
        dialogue="Putangina... anong klaseng panaginip 'yon?";speaker="Mark";
        talking=true;stage=Stage.End;cinematic=false;Lock(false);SaveCheckpoint(CheckpointId.Cleared);
        yield return Fade(0,1);
    }
}
