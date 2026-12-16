using UnityEngine;
using System.Collections;

public class TulayGame : MonoBehaviour
{
    enum Stage { Title, Meal, Dialogue, Johann, Bridge, Home, Dream, End }
    Stage stage;
    TulayWorld world;
    GameObject player, dreamMan, boat, dreamHand;
    Texture2D titleArt;
    Camera cam;
    CharacterController controller;
    Transform view;
    float yaw, pitch, fade, beat;
    int line;
    string speaker="", dialogue="", prompt="";
    bool talking, cinematic, paused;
    GUIStyle heading, body, small, center, button;
    Texture2D shade;
    Light sun, fill;
    AudioSource ambience;
    Vector3 Bebe => TulayWorld.BebeHome;
    Vector3 Grandparents => TulayWorld.GrandparentsHome;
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
        RenderSettings.skybox=world.skyMaterial;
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
        Place(Bebe+new Vector3(-2.6f,.2f,-4.3f),0);
        string[] shirts={"806b57","526374","a07455","696550","82594d","65744d","a39170","61717b","765d4e","997557","71605b","5d6c62","846f58"};
        for(int i=0;i<13;i++)
        {
            float x=-1.8f+(i%7)*.6f, z=i<7?2.35f:-.4f;
            var person=world.Person(Bebe+new Vector3(x,.15f,z),shirts[i],true);
            person.name="Family member "+(i+1);
        }
        var johann=world.Person(Johann,"647287"); johann.name="Johann";
        BuildDream(); SetupAudio(); titleArt=Resources.Load<Texture2D>("Title");
        stage=Stage.Title; Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
    }
    void Place(Vector3 p,float angle)
    {
        controller.enabled=false;player.transform.position=p;controller.enabled=true;
        yaw=angle;pitch=0;player.transform.rotation=Quaternion.Euler(0,yaw,0);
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
        dreamMan=world.Person(p+new Vector3(1,0,1),"272d2c");
        dreamHand=world.Shape(PrimitiveType.Capsule,Vector3.zero,new Vector3(.12f,.35f,.12f),
            world.Mat("hand",new Color(.32f,.20f,.13f)));
        dreamHand.transform.SetParent(view,false);
        dreamHand.transform.localPosition=new Vector3(.38f,-.28f,.55f);
        dreamHand.transform.localRotation=Quaternion.Euler(55,0,-35);
        dreamHand.SetActive(false);
        world.Box(new Vector3(300,-.25f,27),new Vector3(65,.3f,42),"344c51");
        world.Box(new Vector3(300,-.06f,10),new Vector3(10,.2f,20),"635c4e");
        boat=new GameObject("Golden boat");
        var hull=world.Shape(PrimitiveType.Sphere,new Vector3(300,.3f,28),new Vector3(4,1.5f,12),world.Mat("gold",new Color(.65f,.38f,.09f)));
        hull.transform.SetParent(boat.transform);
        for(int i=0;i<5;i++)
        {
            var lamp=world.Shape(PrimitiveType.Sphere,new Vector3(298.5f,1.2f,24+i*2),Vector3.one*.35f,world.Mat("gold",new Color(.65f,.38f,.09f)));
            lamp.transform.SetParent(boat.transform);
        }
        var mast=world.Box(new Vector3(300,3,28),new Vector3(.2f,6,.2f),"82602e");mast.transform.SetParent(boat.transform);
        var glow=new GameObject("Boat lantern").AddComponent<Light>();glow.type=LightType.Point;
        glow.transform.position=new Vector3(298,2,26);glow.color=new Color(1,.55f,.15f);glow.range=16;glow.intensity=3;
        glow.transform.SetParent(boat.transform);
    }
    void Lock(bool locked) { Cursor.lockState=locked?CursorLockMode.Locked:CursorLockMode.None;Cursor.visible=!locked; }
    void Update()
    {
        if(stage==Stage.Title || stage==Stage.End) return;
        if(Input.GetKeyDown(KeyCode.Escape) && !cinematic && !talking)
        { paused=!paused; Lock(!paused); }
        if(paused) return;
        if(talking)
        {
            if(Input.GetKeyDown(KeyCode.E)||Input.GetKeyDown(KeyCode.Space)||Input.GetMouseButtonDown(0)) NextLine();
            return;
        }
        if(cinematic) return;
        yaw+=Input.GetAxis("Mouse X")*2.1f; pitch=Mathf.Clamp(pitch-Input.GetAxis("Mouse Y")*2.1f,-80,80);
        player.transform.rotation=Quaternion.Euler(0,yaw,0);view.localRotation=Quaternion.Euler(pitch,0,0);
        Vector3 move=player.transform.right*Input.GetAxisRaw("Horizontal")+player.transform.forward*Input.GetAxisRaw("Vertical");
        float speed=Input.GetKey(KeyCode.LeftShift)?5:3;
        controller.Move((Vector3.ClampMagnitude(move,1)*speed+Vector3.down*3)*Time.deltaTime);
        prompt="";
        if(stage==Stage.Meal && Vector3.Distance(player.transform.position,Bebe+new Vector3(0,0,1))<3.5f) prompt="E  Sit with the family";
        if(stage==Stage.Johann && Vector3.Distance(player.transform.position,Johann)<3.2f) prompt="E  Talk to Johann";
        if(stage==Stage.Home && Vector3.Distance(player.transform.position,Grandparents+new Vector3(-2,0,1))<3.4f) prompt="E  Sleep";
        if(Input.GetKeyDown(KeyCode.E) && prompt!="")
        {
            prompt="";
            if(stage==Stage.Meal) { line=0; talking=true; Lock(false); SetLine(); }
            else if(stage==Stage.Johann) { line=0; talking=true; Lock(false); SetLine(); }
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
        line++;
        if(line<4) { SetLine();return; }
        talking=false;Lock(true);
        if(stage==Stage.Meal) { stage=Stage.Johann;Place(Bebe+new Vector3(4,.2f,-3),55); }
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
        view.rotation=Quaternion.LookRotation(new Vector3(58,1.4f,49)-view.position);
        cam.fieldOfView=48;
        yield return Fade(0,1);
        yield return new WaitForSeconds(3);
        yield return Fade(1,1);
        cam.fieldOfView=68;
        controller.enabled=true; Place(Grandparents+new Vector3(0,.2f,-7),0);
        stage=Stage.Home;cinematic=false;Lock(true);
        yield return Fade(0,1);
    }
    IEnumerator Nightmare()
    {
        stage=Stage.Dream;cinematic=true;Lock(false);
        dialogue="Bukas, tatanungin ko na lang sila tungkol kina Atan at Nine.";speaker="Mark";
        yield return new WaitForSeconds(3);
        dialogue="";yield return Fade(1,1);
        controller.enabled=false;player.transform.position=new Vector3(300,0,-3);
        view.rotation=Quaternion.LookRotation(new Vector3(1,-.1f,3));
        sun.intensity=.24f;fill.intensity=.35f;RenderSettings.fogColor=new Color(.09f,.13f,.15f);
        RenderSettings.fogDensity=.035f;ambience.volume=.65f;
        yield return Fade(0,1);yield return new WaitForSeconds(1.3f);
        view.rotation=Quaternion.LookRotation(dreamMan.transform.position+Vector3.up*1.5f-view.position);
        yield return new WaitForSeconds(1.3f);
        dreamHand.SetActive(true);
        yield return Fade(1,.3f);
        dreamHand.SetActive(false);
        player.transform.position=new Vector3(300,0,17);view.rotation=Quaternion.LookRotation(new Vector3(0,-.02f,1));
        yield return Fade(0,.7f);
        float t=0; Vector3 from=player.transform.position;
        while(t<3.5f) { t+=Time.deltaTime;player.transform.position=Vector3.Lerp(from,new Vector3(300,0,22),t/3.5f);yield return null; }
        yield return Fade(1,.35f);yield return new WaitForSeconds(.7f);
        controller.enabled=true;Place(Grandparents+new Vector3(0,.2f,0),180);
        dialogue="Putangina... anong klaseng panaginip 'yon?";speaker="Mark";
        talking=true;stage=Stage.End;cinematic=false;Lock(false);
        yield return Fade(0,1);
    }
    void OnGUI()
    {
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
        float w=Screen.width,h=Screen.height;
        void Panel(Rect r,Color c) { var old=GUI.color;GUI.color=c;GUI.DrawTexture(r,shade);GUI.color=old; }
        if(stage==Stage.Title)
        {
            if(titleArt!=null) GUI.DrawTexture(new Rect(0,0,w,h),titleArt,ScaleMode.ScaleAndCrop);
            else { Panel(new Rect(0,0,w,h),new Color(.02f,.03f,.04f,.9f)); GUI.Label(new Rect(0,h*.20f,w,80),"T U L A Y",heading); }
            GUI.Label(new Rect(0,h*.64f,w,40),"CHAPTER 1   /   HOMECOMING",center);
            if(GUI.Button(new Rect(w/2-100,h*.71f,200,46),"Start chapter",button))
            { stage=Stage.Meal;Lock(true); }
            GUI.Label(new Rect(0,h*.85f,w,35),"WASD move  |  Mouse look  |  E interact  |  Shift run  |  Esc pause",center);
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
            GUI.Label(new Rect(0,h*.28f,w,65),"CHAPTER 1 COMPLETE",heading);
            if(GUI.Button(new Rect(w/2-90,h*.55f,180,42),"Play again",button)) UnityEngine.SceneManagement.SceneManager.LoadScene("Chapter1");
        }
        else if(paused)
        {
            Panel(new Rect(0,0,w,h),new Color(0,0,0,.75f));
            GUI.Label(new Rect(0,h*.3f,w,65),"Paused",heading);
            if(GUI.Button(new Rect(w/2-90,h*.5f,180,42),"Resume",button)) {paused=false;Lock(true);}
        }
        else if(talking || cinematic && dialogue!="") DrawDialogue(w,h);
        else if(!cinematic)
        {
            string task=stage==Stage.Meal?"Join the family for the boodle fight":stage==Stage.Johann?"Talk to Johann outside":"Go to bed";
            Panel(new Rect(18,18,350,52),new Color(.04f,.06f,.06f,.72f));
            GUI.Label(new Rect(30,26,330,40),task,small);
            GUI.Label(new Rect(w/2-10,h/2-12,20,24),"·",center);
            if(prompt!="") GUI.Label(new Rect(0,h*.56f,w,35),prompt,center);
        }
        if(fade>0) Panel(new Rect(0,0,w,h),new Color(0,0,0,fade));
    }
    void DrawDialogue(float w,float h)
    {
        var old=GUI.color;
        GUI.color=new Color(.025f,.035f,.035f,.91f);
        GUI.DrawTexture(new Rect(w*.12f,h*.72f,w*.76f,h*.23f),shade);GUI.color=old;
        GUI.Label(new Rect(w*.15f,h*.735f,w*.68f,28),speaker.ToUpperInvariant(),small);
        GUI.Label(new Rect(w*.15f,h*.78f,w*.68f,h*.11f),dialogue,body);
        GUI.Label(new Rect(w*.72f,h*.905f,w*.13f,30),"E  Continue",small);
    }
}
