using UnityEngine;

public partial class TulayGame
{
    const float BikeRadius=.337f, BikeAxle=.545f;
    Transform bicycle, frontFork, frontWheel, rearWheel, crank, kickstand;
    BoxCollider bicycleTarget;
    Transform motorcycle;
    BoxCollider motorcycleTarget;
    bool ridingMotorcycle;
    bool riding;
    float bicycleSpeed, steering, bikeGrade;
    readonly Collider[] bikeSpace=new Collider[12];

    void ParkAtGrandparents()
    {
        // The front steps, gate and invitation checkpoint all use the centre path.
        Physics.SyncTransforms();
        var site=Grandparents+new Vector3(2.4f,0,-7.2f);
        if(BikeGround(site,out float y)) site.y=y;
        bicycle=new GameObject("Bisikleta nina Lolo at Lola").transform;
        bicycle.SetParent(transform,false);
        bicycle.SetPositionAndRotation(site,Quaternion.Euler(0,196,0));
        BuildBicycle();
        bicycleTarget=bicycle.gameObject.AddComponent<BoxCollider>();
        bicycleTarget.center=new Vector3(0,.59f,0);
        bicycleTarget.size=new Vector3(.72f,1.18f,1.8f);
        bicycleTarget.isTrigger=true;
        FitBicycle(site,bicycle.forward,true);
        var parking=TulayWorld.MapPosition(TulayWorld.NetnetHome)+new Vector3(2.6f,0,-6.8f);
        if(BikeGround(parking,out float ground)) parking.y=ground;
        motorcycle=Instantiate(bicycle,parking,Quaternion.Euler(0,18,0),transform);
        motorcycle.name="Motorsiklo ni Mark";
        motorcycleTarget=motorcycle.GetComponent<BoxCollider>();
        motorcycleTarget.center=new Vector3(0,.62f,0);
        motorcycleTarget.size=new Vector3(.9f,1.25f,1.85f);
        motorcycleTarget.isTrigger=true;
        AddMotorcycleBody(motorcycle);
    }

    bool BikeGround(Vector3 point,out float height)
    {
        height=float.NegativeInfinity;
        int count=Physics.RaycastNonAlloc(point+Vector3.up*.65f,Vector3.down,interactionHits,
            1.45f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
        for(int i=0;i<count;i++)
        {
            var hit=interactionHits[i];
            if(hit.collider==controller || hit.normal.y<.7f) continue;
            height=Mathf.Max(height,hit.point.y);
        }
        return height>float.NegativeInfinity;
    }

    bool BikeSpaceClear(Vector3 foot)
    {
        int count=Physics.OverlapCapsuleNonAlloc(foot+Vector3.up*.37f,foot+Vector3.up*1.47f,
            .28f,bikeSpace,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
        if(count==bikeSpace.Length) return false;
        for(int i=0;i<count;i++) if(bikeSpace[i]!=controller) return false;
        return true;
    }

    void FitBicycle(Vector3 foot,Vector3 forward,bool immediate=false)
    {
        float slope=0;
        if(BikeGround(foot+forward*BikeAxle,out float front) &&
           BikeGround(foot-forward*BikeAxle,out float rear))
        {
            slope=Mathf.Clamp(Mathf.Atan2(front-rear,2*BikeAxle)*Mathf.Rad2Deg,-28,28);
            foot.y=Mathf.Clamp((front+rear)*.5f,foot.y-.14f,foot.y+.14f);
        }
        bikeGrade=immediate?slope:Mathf.MoveTowards(bikeGrade,slope,115*Time.deltaTime);
        bicycle.SetPositionAndRotation(foot,Quaternion.LookRotation(forward)*
            Quaternion.Euler(-bikeGrade,0,-steering*bicycleSpeed*.52f));
    }

    void BikeNotice(string text)
    {
        itemNotice=text;
        itemNoticeUntil=Time.unscaledTime+2;
    }

    readonly struct BicycleQuery { public readonly bool Available, Motor; public BicycleQuery(bool available,bool motor){Available=available;Motor=motor;} }
    BicycleQuery QueryBicycle()
    {
        bool nearBike=(bicycleTarget.transform.position-player.transform.position).sqrMagnitude<=16 && LookingAt(bicycleTarget,2.85f);
        bool nearMotor=motorcycle && (motorcycle.position-player.transform.position).sqrMagnitude<=16 && LookingAt(motorcycleTarget,2.85f);
        if(!nearBike && !nearMotor) return default;
        return new BicycleQuery(true,nearMotor);
    }
    void ExecuteBicycle(BicycleQuery query)
    {
        bool nearMotor=query.Motor;
        var target=nearMotor?motorcycleTarget:bicycleTarget;
        var foot=target.transform.position;
        if(!controller.isGrounded || !BikeGround(foot,out float height) ||
            !BikeSpaceClear(new Vector3(foot.x,height,foot.z)))
        {
            BikeNotice("Walang puwang para sumakay.");
            return;
        }
        foot.y=height+.035f;
        ridingMotorcycle=nearMotor;
        bicycle=target.transform;
        frontFork=bicycle.Find("Manibela"); frontWheel=bicycle.Find("Manibela/Gulong"); rearWheel=bicycle.Find("Gulong"); crank=bicycle.Find("Pedal"); kickstand=bicycle.Find("Tukod");
        Place(foot,bicycle.eulerAngles.y); riding=true; target.enabled=false;
        if(kickstand) kickstand.gameObject.SetActive(false);
        bicycleSpeed=steering=0; pitch=8; view.localPosition=new Vector3(0,ridingMotorcycle?1.65f:1.57f,.015f); view.localRotation=Quaternion.Euler(pitch,0,0); prompt=""; Cue();
    }
    bool OfferBicycle()
    {
        var query=QueryBicycle();
        if(!query.Available) return false;
        offerMeal=false;
        prompt=query.Motor?"Sumakay sa motorsiklo":"Sumakay sa bisikleta";
        if(!Input.GetKeyDown(KeyCode.E) && !Input.GetMouseButtonDown(0)) return true;
        ExecuteBicycle(query);
        return true;
    }

    void StepOffBicycle()
    {
        bicycleSpeed=0;
        var origin=player.transform.position;
        if(!controller.isGrounded)
        {
            BikeNotice("Hintaying lumapat ang mga gulong.");
            return;
        }
        for(int side=-1;side<=1;side+=2)
        {
            var foot=origin+player.transform.right*(.9f*side);
            if(!BikeGround(foot,out float ground) || Mathf.Abs(origin.y-ground)>.38f) continue;
            foot.y=ground+.035f;
            if(!BikeSpaceClear(foot) || Physics.Linecast(origin+Vector3.up*.72f,foot+Vector3.up*.72f,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)) continue;
            riding=false;
            steering=0;
            frontFork.localRotation=Quaternion.identity;
            FitBicycle(origin,player.transform.forward,true);
            if(kickstand) kickstand.gameObject.SetActive(true);
            bicycle.GetComponent<BoxCollider>().enabled=true;
            bicycle=bicycleTarget.transform;
            ridingMotorcycle=false;
            Place(foot,yaw);
            Cue();
            return;
        }
        BikeNotice("Lumipat sa mas maluwag na lugar.");
    }

    void RideBicycle(float mouseTurn)
    {
        if(Input.GetKeyDown(KeyCode.E))
        {
            StepOffBicycle();
            return;
        }
        pitch=Mathf.Clamp(pitch,-55,42);
        float dt=Time.deltaTime;
        bool brake=Input.GetKey(KeyCode.Space) || Input.GetAxisRaw("Vertical")<0;
        bool pedal=!brake && Input.GetAxisRaw("Vertical")>0;
        float limit=ridingMotorcycle?(Input.GetKey(KeyCode.LeftShift)?15.5f:12.5f):
            (Input.GetKey(KeyCode.LeftShift)?9.5f:7.4f);
        float change=brake?-13:(pedal?(ridingMotorcycle?6f:3.65f):-1.28f)-6*Mathf.Sin(bikeGrade*Mathf.Deg2Rad);
        bicycleSpeed=Mathf.Clamp(bicycleSpeed+change*dt,0,ridingMotorcycle?15.5f:10f);
        if(pedal && bicycleSpeed>limit) bicycleSpeed=Mathf.MoveTowards(bicycleSpeed,limit,5*dt);

        float turn=Input.GetAxisRaw("Horizontal")*Mathf.Lerp(115,58,bicycleSpeed/10)*dt+mouseTurn;
        yaw+=turn;
        steering=Mathf.MoveTowards(steering,Mathf.Clamp(turn/Mathf.Max(.01f,dt*80),-1,1),dt*6);
        player.transform.rotation=Quaternion.Euler(0,yaw,0);
        var forward=player.transform.forward;
        var before=player.transform.position;
        // The front tyre reaches obstacles before Mark's controller capsule.
        float advance=bicycleSpeed*dt;
        int count=Physics.SphereCastNonAlloc(before+Vector3.up*.76f,.19f,forward,interactionHits,
            advance+.68f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
        for(int i=0;i<count;i++)
        {
            var obstruction=interactionHits[i];
            if(obstruction.collider==controller) continue;
            advance=Mathf.Min(advance,Mathf.Max(0,obstruction.distance-.68f));
            bicycleSpeed=0;
        }
        MoveMark(forward*advance,false);
        var now=player.transform.position;
        float rolled=Mathf.Max(0,Vector3.Dot(now-before,forward));
        if(rolled<advance*.45f) bicycleSpeed=0;
        FitBicycle(now,forward);
        frontFork.localRotation=Quaternion.Euler(0,steering*19,0);
        float degrees=rolled/BikeRadius*Mathf.Rad2Deg;
        frontWheel.Rotate(Vector3.right,degrees,Space.Self);
        rearWheel.Rotate(Vector3.right,degrees,Space.Self);
        if(pedal && !ridingMotorcycle) crank.Rotate(Vector3.right,degrees*.43f,Space.Self);
        view.localRotation=Quaternion.Euler(pitch-bikeGrade*.55f,0,-steering*bicycleSpeed*.25f);
    }

    void AddMotorcycleBody(Transform root)
    {
        var mesh=new TulayDetailMesh();
        mesh.Box(0,.72f,.05f,.72f,.42f,1.18f,0x7b3029);
        mesh.Box(0,1.02f,-.38f,.54f,.16f,.72f,0x27292b);
        mesh.Box(0,1.05f,.43f,.18f,.44f,.18f,0xe0b34d);
        mesh.Box(0,1.36f,.48f,.42f,.06f,.08f,0x252628);
        mesh.Round(0,.96f,.62f,.16f,.09f,.16f,0xffe3a0,1,10,145);
        mesh.Build(root,"Motorsiklo body kit",Vector3.zero,wardrobe.Paint);
    }
}
