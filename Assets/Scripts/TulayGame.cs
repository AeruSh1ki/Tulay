using UnityEngine;
using System.Collections;

public partial class TulayGame : MonoBehaviour
{
    enum Stage { Title, Meal, Dialogue, Johann, Bridge, Home, Dream, End }
    Stage stage;
    TulayWorld world;
    GameObject player, dreamMan, boat, dreamHand;
    BoxCollider mealTarget, johannTarget, bedTarget;
    Texture2D titleArt;
    Camera cam;
    CharacterController controller;
    Transform view;
    float yaw, pitch, fade, beat;
    float sensitivity=1f, volume=.65f, nextStep;
    AudioClip stepClip, cueClip;
    AudioSource effects;
    bool showSettings;
    int line;
    string speaker="", dialogue="", prompt="";
    bool talking, cinematic, paused;
    GUIStyle heading, body, small, center, button;
    Texture2D shade;
    Light sun, fill, boatGlow;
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
        RenderSettings.fog=true; RenderSettings.fogMode=FogMode.ExponentialSquared;
        if(world.skyMaterial!=null) runtimeSky=new Material(world.skyMaterial);
        RenderSettings.skybox=runtimeSky;
        RenderSettings.fogDensity=.0065f; RenderSettings.fogColor=new Color(.48f,.51f,.49f);
        RenderSettings.ambientLight=new Color(.55f,.56f,.53f);
        var lightObj=new GameObject("Sun"); sun=lightObj.AddComponent<Light>();
        sun.type=LightType.Directional; sun.intensity=1.05f; sun.color=new Color(1f,.84f,.63f);
        lightObj.transform.rotation=Quaternion.Euler(38,-35,0);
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
        // Keep Mark's rig available for cutscenes. Hide it from the first-person camera.
        var markModel=Resources.Load<GameObject>("Characters/Mark");
        if(markModel!=null)
        {
            var mark=Instantiate(markModel,player.transform,false);
            mark.name="Mark character rig";
            TulayBackpack.Attach(mark.transform);
            foreach(var renderer in mark.GetComponentsInChildren<Renderer>(true)) renderer.enabled=false;
        }
        performance=gameObject.AddComponent<TulayPerformance>();
        performance.Initialize(world.gameObject, view);
        ApplyLightingProfile();
        Place(Bebe+new Vector3(-2.6f,.2f,-4.3f),0);
        BuildFamilyMeal();
        TulayCharacters.Spawn("Johann",Johann,Quaternion.Euler(0,180,0));
        mealTarget=InteractionTarget("Meal",Bebe+new Vector3(0,.85f,1),new Vector3(4,.35f,1.6f));
        johannTarget=InteractionTarget("Johann",Johann+Vector3.up*.9f,new Vector3(.8f,1.8f,.8f));
        RegisterConversation("Johann",Johann+Vector3.up*1.45f,johannTarget);
        SpawnNeighbors();
        villageLife=gameObject.AddComponent<TulayVillageLife>();
        villageLife.Initialize();
        bedTarget=InteractionTarget("Bed",Grandparents+new Vector3(-2,.92f,1),new Vector3(2.2f,.4f,3));
        BuildLanterns();
        BuildDream(); SetupAudio(); titleArt=Resources.Load<Texture2D>("Title");
        SetupAtmosphere();
        SetupItems();
        stage=Stage.Title; Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
    }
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
            TulayCharacters.Spawn(names[i],p+new Vector3(x,.15f,z),Quaternion.Euler(0,angle,0),true);
            RegisterConversation(names[i],p+new Vector3(x,1.28f,z));
        }
        TulayCharacters.Spawn("Bebe",p+new Vector3(3.1f,.15f,2.5f),Quaternion.Euler(0,215,0));
        RegisterConversation("Bebe",p+new Vector3(3.1f,1.55f,2.5f));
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
        if(night) return;
        night=true;
        if(villageLife!=null) villageLife.SetNight(true);
        sun.intensity=.24f;sun.color=new Color(.58f,.69f,1f);
        sun.transform.rotation=Quaternion.Euler(48,-45,0);
        RenderSettings.ambientLight=new Color(.19f,.23f,.30f);
        RenderSettings.fogColor=new Color(.16f,.20f,.26f);RenderSettings.fogDensity=.009f;
        if(runtimeSky!=null)
        {
            if(runtimeSky.HasProperty("_Exposure")) runtimeSky.SetFloat("_Exposure",.22f);
            if(runtimeSky.HasProperty("_SkyTint")) runtimeSky.SetColor("_SkyTint",new Color(.22f,.27f,.39f));
        }
    }
    void ApplyLightingProfile()
    {
        if (performance == null) return;
        sun.shadows = performance.LowPower ? LightShadows.None : LightShadows.Hard;
        fill.enabled = !performance.LowPower;
        if (boatGlow != null) boatGlow.enabled = !performance.LowPower;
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
        ApplyLightingProfile();
    }
    void Place(Vector3 p,float angle)
    {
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
            samples[i]=last*.32f+Mathf.Sin(t*Mathf.PI*2*55)*.006f;
        }
        var clip=AudioClip.Create("Night wind",count,1,rate,false);clip.SetData(samples,0);
        ambience=gameObject.AddComponent<AudioSource>();ambience.clip=clip;ambience.loop=true;
        ambience.volume=.32f;ambience.Play();
        effects=gameObject.AddComponent<AudioSource>();
        effects.playOnAwake=false;
        stepClip=MakeSound("Footstep",.16f,65f,0.22f,13);
        cueClip=MakeSound("Interaction",.22f,155f,0.08f,37);
        sensitivity=PlayerPrefs.GetFloat("Tulay.Sensitivity",1f);
        volume=PlayerPrefs.GetFloat("Tulay.Volume",.65f);
        AudioListener.volume=volume;
    }
    AudioClip MakeSound(string label,float duration,float frequency,float noiseAmount,int seed)
    {
        const int rate=22050;
        int count=(int)(rate*duration);
        var data=new float[count];var random=new System.Random(seed);float rumble=0;
        for(int i=0;i<count;i++)
        {
            float t=(float)i/rate;
            float envelope=Mathf.Exp(-t*24f)*Mathf.Min(1,t*240f);
            rumble=rumble*.83f+((float)random.NextDouble()*2-1)*.17f;
            data[i]=(Mathf.Sin(2*Mathf.PI*frequency*t)*.19f+rumble*noiseAmount)*envelope;
        }
        var clip=AudioClip.Create(label,count,1,rate,false);
        clip.SetData(data,0);return clip;
    }
    void Cue() { if(effects!=null && cueClip!=null) effects.PlayOneShot(cueClip,.5f); }
    void OnApplicationFocus(bool focused)
    {
        if(!focused && stage!=Stage.Title && stage!=Stage.End && !cinematic && !talking && !inventoryOpen)
        { SetPaused(true); }
    }
    void BuildDream()
    {
        // Separate dream stage, hidden far beyond the playable neighborhood.
        var p=new Vector3(300,0,0);
        world.Box(p+new Vector3(0,-.1f,0),new Vector3(9,.2f,10),"504538",true);
        world.Box(p+new Vector3(-4,1.7f,0),new Vector3(.2f,3.4f,10),"51463c");
        world.Box(p+new Vector3(4,1.7f,0),new Vector3(.2f,3.4f,10),"51463c");
        world.Box(p+new Vector3(0,1.7f,4.8f),new Vector3(8,3.4f,.2f),"51463c");
        world.Box(p+new Vector3(-2,.5f,0),new Vector3(2.1f,1,3.2f),"746c5b");
        dreamMan=TulayCharacters.Spawn("Mark",p+new Vector3(1,0,1),Quaternion.Euler(0,180,0));
        var silhouette=world.Mat("dream silhouette",new Color(.012f,.016f,.015f));
        foreach(var renderer in dreamMan.GetComponentsInChildren<Renderer>())
        {
            var slots=renderer.sharedMaterials;
            for(int i=0;i<slots.Length;i++) slots[i]=silhouette;
            renderer.sharedMaterials=slots;
        }
        dreamHand=new GameObject("Dream hand");
        dreamHand.transform.SetParent(view,false);
        dreamHand.transform.localPosition=new Vector3(.38f,-.28f,.55f);
        dreamHand.transform.localRotation=Quaternion.Euler(55,0,-35);
        var skin=world.Mat("hand",new Color(.32f,.20f,.13f));
        void HandPart(Vector3 position,Vector3 size,Quaternion rotation)
        {
            var part=world.Shape(PrimitiveType.Sphere,Vector3.zero,Vector3.one,skin);
            part.transform.SetParent(dreamHand.transform,false);
            part.transform.localPosition=position;
            part.transform.localScale=size;part.transform.localRotation=rotation;
        }
        HandPart(Vector3.zero,new Vector3(.11f,.15f,.055f),Quaternion.identity);
        for(int i=0;i<4;i++)
            HandPart(new Vector3(-.039f+i*.026f,.091f-(i==3?.018f:0),0),
                new Vector3(.024f,.095f-(i==3?.02f:0),.027f),Quaternion.identity);
        HandPart(new Vector3(-.066f,.019f,0),new Vector3(.028f,.080f,.03f),Quaternion.Euler(0,0,35));
        dreamHand.SetActive(false);
        world.Box(new Vector3(300,-.25f,27),new Vector3(65,.3f,42),"344c51");
        world.Box(new Vector3(300,-.06f,10),new Vector3(10,.2f,20),"635c4e");
        BuildGoldenBoat();
    }
    void Lock(bool locked) { Cursor.lockState=locked?CursorLockMode.Locked:CursorLockMode.None;Cursor.visible=!locked; }
    void Update()
    {
        if(stage==Stage.Title || stage==Stage.End) return;
        if(inventoryOpen)
        {
            if(Input.GetKeyDown(KeyCode.Tab)||Input.GetKeyDown(KeyCode.I)||Input.GetKeyDown(KeyCode.Escape))
                SetInventoryOpen(false);
            return;
        }
        if(!paused && !cinematic && !talking &&
            (Input.GetKeyDown(KeyCode.Tab)||Input.GetKeyDown(KeyCode.I)))
        { SetInventoryOpen(true);return; }
        if(Input.GetKeyDown(KeyCode.Escape) && !cinematic && !talking)
        {
            SetPaused(!paused);
        }
        if(paused) return;
        if(talking)
        {
            if(Input.GetKeyDown(KeyCode.E)||Input.GetKeyDown(KeyCode.Space)||Input.GetMouseButtonDown(0)) NextLine();
            return;
        }
        if(cinematic) return;
        UpdateAtmosphere();
        yaw+=Input.GetAxis("Mouse X")*2.1f*sensitivity;
        pitch=Mathf.Clamp(pitch-Input.GetAxis("Mouse Y")*2.1f*sensitivity,-80,80);
        player.transform.rotation=Quaternion.Euler(0,yaw,0);view.localRotation=Quaternion.Euler(pitch,0,0);
        Vector3 move=player.transform.right*Input.GetAxisRaw("Horizontal")+player.transform.forward*Input.GetAxisRaw("Vertical");
        float speed=Input.GetKey(KeyCode.LeftShift)?5:3;
        controller.Move((Vector3.ClampMagnitude(move,1)*speed+Vector3.down*3)*Time.deltaTime);
        if(move.sqrMagnitude>.1f && controller.isGrounded && Time.time>=nextStep)
        {
            effects.PlayOneShot(stepClip,.55f);
            nextStep=Time.time+(speed>3?.33f:.50f);
        }
        prompt="";
        var person=FindConversation();
        int pickup=person==null?FindItem():-1;
        if(person!=null) prompt="E / Click  Kausapin si "+person.Display;
        if(pickup>=0) prompt="E / Click  Pulutin: "+itemNames[pickup];
        if(person==null && pickup<0 && stage==Stage.Meal && LookingAt(mealTarget,3.5f)) prompt="E / Click  Makisalo";
        if(person==null && pickup<0 && stage==Stage.Home && LookingAt(bedTarget,3.5f)) prompt="E / Click  Matulog";
        if((Input.GetKeyDown(KeyCode.E)||Input.GetMouseButtonDown(0)) && prompt!="")
        {
            Cue();
            prompt="";
            if(pickup>=0) CollectItem(pickup);
            else if(person!=null)
                StartCoroutine(CharacterScene(person));
            else if(stage==Stage.Meal) StartCoroutine(DinnerScene());
            else if(stage==Stage.Home) StartCoroutine(Nightmare());
        }
    }
    void SetLine()
    {
        speaker=stage==Stage.Meal?mealNames[line]:talkNames[line];
        dialogue=stage==Stage.Meal?mealLines[line]:talkLines[line];
    }
    void NextLine()
    {
        Cue();
        line++;
        if(line<4) { SetLine();return; }
        talking=false;Lock(true);
        if(stage==Stage.Meal) { stage=Stage.Johann;SetNight();Place(Bebe+new Vector3(4,.2f,-3),55);SaveCheckpoint(2);RefreshItems(); }
        else if(stage==Stage.Johann) StartCoroutine(BridgeShot());
    }
    IEnumerator Fade(float target,float duration)
    {
        float start=fade,t=0;
        while(t<duration) { t+=Time.deltaTime;fade=Mathf.Lerp(start,target,t/duration);yield return null; }
        fade=target;
    }
    IEnumerator BridgeShot()
    {
        stage=Stage.Bridge;cinematic=true;Lock(false);
        yield return Fade(1,.5f);
        controller.enabled=false;player.transform.position=Johann;
        Vector3 bridge=TulayWorld.MapPosition(new Vector3(58,1.4f,49));
        view.rotation=Quaternion.LookRotation(bridge-view.position);
        cam.fieldOfView=58;
        yield return Fade(0,1);
        for(float t=0;t<3.5f;t+=Time.deltaTime)
        {
            cam.fieldOfView=Mathf.Lerp(58,43,Mathf.SmoothStep(0,1,t/3.5f));
            yield return null;
        }
        yield return Fade(1,.8f);
        cam.fieldOfView=68;
        controller.enabled=true; Place(Grandparents+new Vector3(0,.2f,-7),0);
        stage=Stage.Home;SaveCheckpoint(3);RefreshItems();
        yield return Fade(0,1);
        cinematic=false;Lock(true);
    }
    IEnumerator Nightmare()
    {
        stage=Stage.Dream;cinematic=true;Lock(false);
        dialogue="Bukas, tatanungin ko na lang sila tungkol kina Atan at Nine.";speaker="Mark";
        yield return new WaitForSeconds(3);
        dialogue="";yield return Fade(1,1);
        controller.enabled=false;player.transform.position=new Vector3(300,0,-3);
        view.rotation=Quaternion.LookRotation(new Vector3(1,-.1f,3));
        sun.intensity=.16f;fill.intensity=.35f;RenderSettings.fogColor=new Color(.09f,.13f,.15f);
        RenderSettings.fogDensity=.035f;ambience.volume=.65f;
        yield return Fade(0,1);yield return new WaitForSeconds(.7f);
        view.rotation=Quaternion.LookRotation(dreamMan.transform.position+Vector3.up*1.5f-view.position);
        if(knockClip!=null) effects.PlayOneShot(knockClip,.85f);
        yield return new WaitForSeconds(.3f);
        var startPlayer=player.transform.position;
        var startMan=dreamMan.transform.position;
        for(float elapsed=0;elapsed<2.6f;elapsed+=Time.deltaTime)
        {
            float progress=Mathf.SmoothStep(0,1,elapsed/2.6f);
            dreamMan.transform.position=Vector3.Lerp(startMan,new Vector3(300,0,10),progress);
            player.transform.position=Vector3.Lerp(startPlayer,new Vector3(300,0,5),progress);
            view.rotation=Quaternion.LookRotation(dreamMan.transform.position+Vector3.up*1.5f-view.position);
            if(progress>.72f) dreamHand.SetActive(true);
            yield return null;
        }
        yield return Fade(1,.3f);
        dreamHand.SetActive(false);
        player.transform.position=new Vector3(300,0,17);view.rotation=Quaternion.LookRotation(new Vector3(0,-.02f,1));
        yield return Fade(0,.7f);
        yield return Dolly(view.position,view.position+new Vector3(0,-.08f,3.5f),
            new Vector3(300,1.2f,28),58,3.5f);
        yield return new WaitForSeconds(.8f);
        yield return Fade(1,.35f);yield return new WaitForSeconds(.7f);
        controller.enabled=true;Place(Grandparents+new Vector3(0,.2f,0),180);
        cam.fieldOfView=68;
        sun.intensity=.24f;fill.intensity=1.2f;
        RenderSettings.fogColor=new Color(.16f,.20f,.26f);RenderSettings.fogDensity=.009f;
        ambience.volume=.32f;
        dialogue="Putangina... anong klaseng panaginip 'yon?";speaker="Mark";
        talking=true;stage=Stage.End;cinematic=false;Lock(false);SaveCheckpoint(0);
        yield return Fade(0,1);
    }
    void OnGUI()
    {
        var oldMatrix=GUI.matrix;
        GUI.matrix=Matrix4x4.Scale(new Vector3(Screen.width/1280f,Screen.height/720f,1));
        if(shade==null) { shade=new Texture2D(1,1);shade.SetPixel(0,0,Color.white);shade.Apply(); }
        if(heading==null)
        {
            heading=new GUIStyle(GUI.skin.label){fontSize=54,alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold};
            heading.normal.textColor=new Color(.83f,.78f,.64f);
            body=new GUIStyle(GUI.skin.label){fontSize=22,wordWrap=true};body.normal.textColor=Color.white;
            small=new GUIStyle(body){fontSize=15};small.normal.textColor=new Color(.83f,.8f,.71f);
            center=new GUIStyle(body){alignment=TextAnchor.MiddleCenter};
            button=new GUIStyle(GUI.skin.button){fontSize=20};
        }
        float w=1280,h=720;
        void Panel(Rect r,Color c) { var old=GUI.color;GUI.color=c;GUI.DrawTexture(r,shade);GUI.color=old; }
        if(stage==Stage.Title)
        {
            if(titleArt!=null) GUI.DrawTexture(new Rect(0,0,w,h),titleArt,ScaleMode.ScaleAndCrop);
            else { Panel(new Rect(0,0,w,h),new Color(.02f,.03f,.04f,.9f)); GUI.Label(new Rect(0,h*.20f,w,80),"T U L A Y",heading); }
            GUI.Label(new Rect(0,h*.58f,w,40),"KABANATA 1   /   PAG-UWI",center);
            if(confirmNew)
            {
                GUI.Label(new Rect(0,h*.64f,w,30),"Palitan ang naka-save na checkpoint?",center);
                if(GUI.Button(new Rect(w/2-155,h*.71f,145,42),"Oo, simulan",button)) BeginChapter(false);
                if(GUI.Button(new Rect(w/2+10,h*.71f,145,42),"Bumalik",button)) confirmNew=false;
            }
            else if(Checkpoint>0)
            {
                if(GUI.Button(new Rect(w/2-110,h*.65f,220,42),"Ituloy ang laro",button)) BeginChapter(true);
                if(GUI.Button(new Rect(w/2-110,h*.72f,220,38),"Bagong laro",button)) confirmNew=true;
            }
            else if(GUI.Button(new Rect(w/2-100,h*.71f,200,46),"Simulan",button)) BeginChapter(false);
            if(GUI.Button(new Rect(w/2-120,h*.80f,240,36),performance.LowPower?"Grapika: Mababà":"Grapika: Balanse",button)) TogglePerformance();
            GUI.Label(new Rect(0,h*.89f,w,35),"WASD lakad  |  Mouse tingin  |  E gamit  |  Tab bag  |  F ilaw  |  Esc pahinga",center);
        }
        else if(stage==Stage.End && talking)
        {
            if(Input.GetKeyDown(KeyCode.E)||Input.GetKeyDown(KeyCode.Space)||Input.GetMouseButtonDown(0))
            { talking=false;Lock(false); }
            DrawDialogue(w,h);
        }
        else if(stage==Stage.End)
        {
            Panel(new Rect(0,0,w,h),new Color(.02f,.03f,.04f,.92f));
            GUI.Label(new Rect(0,h*.28f,w,65),"TAPOS ANG KABANATA 1",heading);
            if(GUI.Button(new Rect(w/2-90,h*.55f,180,42),"Ulitin",button)) UnityEngine.SceneManagement.SceneManager.LoadScene("Chapter1");
        }
        else if(inventoryOpen) DrawInventory(w,h);
        else if(paused)
        {
            Panel(new Rect(0,0,w,h),new Color(0,0,0,.75f));
            GUI.Label(new Rect(0,h*.20f,w,65),"PAHINGA",heading);
            if(GUI.Button(new Rect(w/2-110,h*.37f,220,42),"Ituloy",button)) SetPaused(false);
            if(GUI.Button(new Rect(w/2-120,h*.45f,240,38),performance.LowPower?"Grapika: Mababà":"Grapika: Balanse",button)) TogglePerformance();
            if(GUI.Button(new Rect(w/2-120,h*.53f,240,38),showSettings?"Isara ang settings":"Settings",button))
            {
                showSettings=!showSettings;
                if(!showSettings) PlayerPrefs.Save();
            }
            if(GUI.Button(new Rect(w/2-120,h*.59f,240,38),"Pumunta sa pamagat",button))
            {
                SetPaused(false);Lock(false);
                PlayerPrefs.Save();
                UnityEngine.SceneManagement.SceneManager.LoadScene("Chapter1");
            }
            if(showSettings)
            {
                GUI.Label(new Rect(w/2-160,h*.67f,320,25),"Mouse sensitivity",center);
                sensitivity=GUI.HorizontalSlider(new Rect(w/2-140,h*.72f,280,20),sensitivity,.3f,2f);
                GUI.Label(new Rect(w/2-160,h*.76f,320,25),"Lakas ng tunog",center);
                volume=GUI.HorizontalSlider(new Rect(w/2-140,h*.81f,280,20),volume,0,1);
                AudioListener.volume=volume;
                PlayerPrefs.SetFloat("Tulay.Sensitivity",sensitivity);
                PlayerPrefs.SetFloat("Tulay.Volume",volume);
            }
        }
        else if(talking || cinematic && dialogue!="") DrawDialogue(w,h);
        else if(!cinematic)
        {
            string task=stage==Stage.Meal?"Makisalo sa boodle fight":stage==Stage.Johann?"Kausapin si Johann sa labas":"Pumunta sa kama";
            Panel(new Rect(18,18,350,52),new Color(.04f,.06f,.06f,.72f));
            GUI.Label(new Rect(30,22,330,25),task,small);
            Vector3 goal=stage==Stage.Meal?mealTarget.transform.position:
                         stage==Stage.Johann?johannTarget.transform.position:bedTarget.transform.position;
            Vector3 delta=goal-player.transform.position;delta.y=0;
            float angle=Vector3.SignedAngle(player.transform.forward,delta,Vector3.up);
            string direction=Mathf.Abs(angle)<35?"Harap":Mathf.Abs(angle)>145?"Likod":angle>0?"Kanan":"Kaliwa";
            GUI.Label(new Rect(30,44,330,23),direction+"  /  "+Mathf.CeilToInt(delta.magnitude)+" m",small);
            DrawDirection(angle);
            if(night) GUI.Label(new Rect(22,665,360,28),flashlightOn?"F  Patayin ang ilaw":"F  Buksan ang ilaw",small);
            GUI.Label(new Rect(570,665,200,28),"Tab  Bag",center);
            if(Time.unscaledTime<itemNoticeUntil)
                GUI.Label(new Rect(20,80,400,28),itemNotice,small);
            if(Time.unscaledTime<checkpointNoticeUntil)
                GUI.Label(new Rect(950,665,300,28),"Na-save ang checkpoint",small);
            GUI.Label(new Rect(w/2-10,h/2-12,20,24),"·",center);
            if(prompt!="") GUI.Label(new Rect(0,h*.56f,w,35),prompt,center);
        }
        if(fade>0) Panel(new Rect(0,0,w,h),new Color(0,0,0,fade));
        GUI.matrix=oldMatrix;
    }
    void DrawDialogue(float w,float h)
    {
        var old=GUI.color;
        GUI.color=new Color(.025f,.035f,.035f,.91f);
        GUI.DrawTexture(new Rect(w*.12f,h*.72f,w*.76f,h*.23f),shade);GUI.color=old;
        GUI.Label(new Rect(w*.15f,h*.735f,w*.68f,28),speaker.ToUpperInvariant(),small);
        GUI.Label(new Rect(w*.15f,h*.78f,w*.68f,h*.11f),dialogue,body);
        GUI.Label(new Rect(w*.72f,h*.905f,w*.18f,30),"E  Magpatuloy",small);
    }
}
