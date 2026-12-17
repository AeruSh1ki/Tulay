using System.Collections.Generic;
using UnityEngine;

public partial class TulayGame
{
    const float HighwayY = TulayWorld.HighwayHeight;
    const float BridgeRise = 2f;
    const float DeckY = HighwayY + BridgeRise;
    const float DeckHalfLength = 12.5f * TulayWorld.MapSpread;
    const float RampRun = 2.8f * TulayWorld.MapSpread;
    readonly List<Light> streetLights = new();
    readonly Dictionary<Collider, SwingDoor> doors = new();

    sealed class SwingDoor
    {
        public Transform hinge;
        public bool open;
        public float angle;
    }

    void FitDoors()
    {
        foreach (var panel in world.GetComponentsInChildren<BoxCollider>())
        {
            if (panel.name != "Wooden door") continue;
            var leaf = panel.transform;
            var house = leaf.parent;
            float direction = leaf.localPosition.x > 0 ? -1 : 1;
            var pivot = new GameObject("Door hinge").transform;
            pivot.SetParent(house, false);
            pivot.localRotation = leaf.localRotation;
            pivot.position = leaf.position - leaf.right * (.55f * direction);
            var door = new SwingDoor {
                hinge = pivot, angle = Mathf.DeltaAngle(0, pivot.localEulerAngles.y)
            };
            door.open = door.angle < -40;
            bool separateRoom=house.name=="Grandparents house" || house.name=="Bebe house";
            if(!separateRoom) doors.Add(panel, door);
            // The baked handle and plank seams are siblings of the solid panel.
            for (int i = house.childCount - 1; i >= 0; i--)
            {
                var part = house.GetChild(i);
                if (part == pivot) continue;
                var local = pivot.InverseTransformPoint(part.position);
                if (local.x * direction < 0 || local.x * direction > 1.1f) continue;
                bool seam = Mathf.Abs(local.z + .058f) < .005f && Mathf.Abs(local.y) < .01f;
                if (part == leaf || seam || (part.name == "Door handle" && Mathf.Abs(local.z) < .15f))
                    part.SetParent(pivot, true);
            }
            if(separateRoom)
            {
                pivot.localRotation=Quaternion.identity;
                bool single=house.name=="Bebe house";
                pivot.localPosition=new Vector3(single?-3.28f:-direction*1.13f,
                    pivot.localPosition.y,-2.8f);
                pivot.localScale=new Vector3((single?1.36f:1.13f)/1.1f,1,1);
            }
        }
        // Keep jumps through the open window frames from bypassing the load.
        foreach(string name in new[]{"Grandparents house","Bebe house"})
        {
            var home=world.transform.Find("Purok homes/"+name);
            if(!home) continue;
            Solid(home,new Vector3(0,1.7f,-2.8f),new Vector3(9.8f,3.2f,.12f));
            foreach(int side in new[]{-1,1})
                Solid(home,new Vector3(side*4.9f,1.8f,1),new Vector3(.12f,1.7f,7.6f));
        }
    }

    void SwingDoors()
    {
        foreach (var door in doors.Values)
        {
            float target = door.open ? -85 : 0;
            if (Mathf.Approximately(door.angle, target)) continue;
            float next = Mathf.MoveTowards(door.angle, target, 160 * Time.deltaTime);
            var relative = Quaternion.Inverse(door.hinge.parent.rotation * Quaternion.Euler(0, next, 0))
                * (player.transform.position - door.hinge.position);
            float sign = door.hinge.localPosition.x > 0 ? -1 : 1;
            float dx = relative.x - sign * Mathf.Clamp(relative.x * sign, 0, 1.1f);
            if (dx * dx + relative.z * relative.z < .35f * .35f) continue;
            door.angle = next;
            door.hinge.localRotation = Quaternion.Euler(0, next, 0);
        }
    }

    readonly struct DoorQuery
    {
        public readonly SwingDoor Door;
        public readonly string Prompt;
        public bool Available => Door != null;
        public DoorQuery(SwingDoor door, string prompt) { Door=door; Prompt=prompt; }
    }

    DoorQuery QueryDoors()
    {
        if (!Physics.Raycast(view.position, view.forward, out var hit, InteractionValues.DoorRange,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
            || !doors.TryGetValue(hit.collider, out var selected)) return default;
        return new DoorQuery(selected, selected.open ? InteractionValues.DoorClosePrompt : InteractionValues.DoorOpenPrompt);
    }

    void ExecuteDoor(DoorQuery query)
    {
        query.Door.open = !query.Door.open;
        Cue();
        prompt = "";
    }

    bool HandleDoors()
    {
        var query=QueryDoors();
        if (!query.Available) return false;
        offerMeal = false;
        prompt = query.Prompt;
        if (Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0))
            ExecuteDoor(query);
        return true;
    }

    void RaiseBridge()
    {
        var bridge = world.transform.Find("Nagas Bridge and river");
        if (!bridge) return;
        foreach (Transform part in bridge)
        {
            var p = part.localPosition;
            if (Mathf.Abs(p.x - 58) > 5 || p.z < 36.5f || p.z > 61.5f || p.y < HighwayY-.12f) continue;
            part.localPosition += Vector3.up * BridgeRise;
        }
        float spread = TulayWorld.MapSpread;
        var center = TulayWorld.MapPosition(new Vector3(58, 0, 49));
        var m = new TulayDetailMesh();
        float edge = DeckHalfLength;
        float run = RampRun;
        float length = Mathf.Sqrt(run * run + BridgeRise * BridgeRise);
        foreach (int side in new[] { -1, 1 })
        {
            var rotation = Quaternion.Euler(side * Mathf.Atan2(BridgeRise, run) * Mathf.Rad2Deg, 0, 0);
            var middle = new Vector3(0, HighwayY + BridgeRise / 2, side * (edge + run / 2));
            var slab = middle - rotation * Vector3.up * .1f;
            var size = new Vector3(10 * spread, .2f, length);
            m.Box(slab, size, rotation, 0x77766d);
            var ramp = new GameObject("Bridge approach").transform;
            ramp.SetParent(transform, false);
            ramp.position = center + slab;
            ramp.rotation = rotation;
            Solid(ramp, Vector3.zero, size);
            foreach (int bank in new[] { -1, 1 })
            {
                float x = bank * 4.8f * spread;
                m.Box(middle + new Vector3(x, .93f, 0), new Vector3(.24f,.19f,length), rotation, 0x87867b);
                Solid(ramp,new Vector3(x,.83f,0),new Vector3(.24f,.56f,length));
                // Close the triangular gap below each sloping span.
                var foot=new Vector3(bank*5*spread,HighwayY-.18f,side*edge);
                m.Triangle(foot,foot+Vector3.up*BridgeRise,foot+Vector3.forward*(side*run),0x686b61);
                m.Box(x, HighwayY+.44f, side * (edge + run), .29f, 1.05f, .29f, 0x76766c);
                m.Box(x, DeckY*.5f-.1f, side * edge, .7f, DeckY+.2f, .82f, 0x67675f);
                m.Box(x, DeckY*.5f-.1f, side * 7, .77f, DeckY+.2f, .88f, 0x64645d);
                if(side>0) m.Box(x, DeckY-.3f, 0, .55f, .48f, 2 * edge, 0x595b53);
            }
        }
        m.Build(transform, "Nagas • concrete piers and ramps", center, wardrobe.Paint);
    }

    void HighwayVerge()
    {
        const float scale=TulayWorld.MapSpread;
        var verge=new TulayDetailMesh();
        var metal=new TulayDetailMesh();
        var barriers=new GameObject("Highway shoulders").transform;
        barriers.SetParent(transform,false);

        void Rail(float x,float from,float to)
        {
            float z=(from+to)*.5f;
            float length=to-from;
            metal.Box(x,HighwayY+.71f,z,.082f,.32f,length,0x959fa4);
            for(int i=-1;i<=1;i++)
                metal.Box(x,HighwayY+.71f+i*.13f,z,.129f,.064f,length,0xd0d2cc);
            int count=Mathf.CeilToInt(length/2.9f);
            for(int i=0;i<=count;i++)
            {
                float at=Mathf.Lerp(from,to,i/(float)count);
                metal.Box(x,HighwayY+.39f,at,.14f,.97f,.13f,0x656966);
                metal.Box(x,HighwayY+.87f,at,.15f,.06f,.108f,0xe8ae44,0,70);
            }
            Solid(barriers,new Vector3(x,HighwayY+.426f,z),new Vector3(.15f,.91f,length));
        }

        void Bank(int side,float from,float to)
        {
            float x=Crossing.x+side*5*scale;
            float dz=(to-from)*scale;
            float z=(from+to)*.5f*scale;
            float run=side<0?4.65f:1.75f;
            float drop=HighwayY+.2f;
            var rotation=Quaternion.Euler(0,0,-side*Mathf.Atan2(drop,run)*Mathf.Rad2Deg);
            var center=new Vector3(x+side*run*.5f,HighwayY-.03f-drop*.5f,z);
            var slab=center-rotation*Vector3.up*.09f;
            var size=new Vector3(Mathf.Sqrt(run*run+drop*drop),.18f,dz);
            verge.Box(slab,size,rotation,0x66733e);
            var slope=new GameObject("Grassed bank").transform;
            slope.SetParent(barriers,false);
            slope.SetPositionAndRotation(slab,rotation);
            Solid(slope,Vector3.zero,size);
            // Break up the long embankment with clusters of cogon.
            for(int i=0;i<dz*3;i++)
            {
                float across=Mathf.PerlinNoise(i*.53f,7)-.5f;
                var stem=center+rotation*new Vector3(across*size.x*.94f,0,i/3f-dz*.5f);
                for(int j=-2;j<=2;j++)
                {
                    var tip=stem+new Vector3(side*.17f,.35f+.19f*Mathf.Sin(i+j),j*.12f);
                    verge.Triangle(stem-Vector3.forward*.052f,stem+Vector3.forward*.052f,tip,
                        j%2==0?0x86903f:0x536832);
                }
            }
        }

        Bank(-1,-49.5f,28);
        Bank(1,-49.5f,37.5f);
        Bank(-1,60,130);
        Bank(1,60,130);
        Rail(53.24f*scale,-38*scale,28.65f*scale);
        Rail(62.76f*scale,-38*scale,33.7f*scale);
        foreach(float edge in new[]{53.24f,62.76f})
            Rail(edge*scale,64.3f*scale,107*scale);

        // Index the four vertices per cross-section of VillageRoad, so the
        // concrete and verges stay aligned with the walkable road collider.
        var road=world.transform.Find("Land/Village road to tulay");
        if(road)
        {
            var mesh=road.GetComponent<MeshFilter>().sharedMesh;
            if(mesh.isReadable)
            {
                var v=mesh.vertices;
                Vector3 At(int i) => road.TransformPoint(v[i])+Vector3.up*.016f;
                for(int i=0;i+7<v.Length;i+=4)
                {
                    if(v[i+1].x<35) continue;
                    verge.Panel(At(i),At(i+1),At(i+5),At(i+4),0x75833e,0);
                    verge.Panel(At(i+2),At(i+3),At(i+7),At(i+6),0x768844,0);
                    if(v[i+1].x<41) continue;
                    metal.Panel(At(i+1),At(i+2),At(i+6),At(i+5),0xb8ac95,0);
                    if(i%12==0) metal.Beam(At(i+1),At(i+2),.024f,0x766e62);
                }
            }
        }
        verge.Build(barriers,"Grassy highway verges",Vector3.zero,canopy);
        metal.Build(barriers,"Galvanized rails and concrete turnoff",Vector3.zero,wardrobe.Paint);
    }

    void StreetLamp(Vector3 position)
    {
        var lamp = new GameObject("Ilaw sa daan").AddComponent<Light>();
        lamp.transform.SetParent(transform, false);
        lamp.transform.position = position;
        lamp.type = LightType.Point;
        lamp.renderMode = LightRenderMode.ForceVertex;
        lamp.color = new Color(1, .69f, .38f);
        lamp.range = 10;
        lamp.intensity = 2.6f;
        lamp.enabled = night;
        streetLights.Add(lamp);
    }

    void DressStreet()
    {
        HighwayVerge();
        var m = new TulayDetailMesh();
        Vector3 previous = Vector3.zero;
        var road = new[] { new Vector2(-53, 10), new Vector2(-42, 6.7f), new Vector2(-30, 10.5f),
            new Vector2(-22, 20), new Vector2(-12, 24.3f), new Vector2(0, 21.4f),
            new Vector2(10, 22.6f), new Vector2(21, 31.4f), new Vector2(32, 35), new Vector2(44, 35) };
        Vector3 PoleBase(Vector2 point) => TulayWorld.MapPosition(new Vector3(point.x,
            point.y>=TulayWorld.DryingFront ? BankY : 0, point.y));
        foreach (var point in road)
        {
            var p = PoleBase(point);
            m.Round(p.x, p.y+3.1f, p.z, .16f, 3.6f, .16f, 0x858075, .65f);
            m.Box(p.x, p.y+6.28f, p.z, .14f, .14f, 1.9f, 0x524637);
            m.Beam(p + new Vector3(0,4.6f,0), p + new Vector3(0,5.3f,-1.4f), .08f, 0x696b64);
            m.Box(p.x,p.y+5.3f,p.z-1.54f,.44f,.15f,.73f,0x464543);
            m.Box(p.x,p.y+5.2f,p.z-1.54f,.37f,.08f,.63f,0xffdfaa,0,210);
            StreetLamp(p + new Vector3(0,4.85f,-1.54f));
            for (int wire = -1; wire <= 1; wire++)
            {
                var pin = new Vector3(0,6.53f,wire * .77f);
                m.Round(p.x,p.y+6.43f,p.z+pin.z,.075f,.12f,.075f,0x454947,1);
                if (previous == Vector3.zero) continue;
                var last = previous + pin;
                for (int i = 1; i <= 10; i++)
                {
                    float t = i / 10f;
                    var next = Vector3.Lerp(previous,p,t) + pin - Vector3.up * (3*t*(1-t));
                    m.Beam(last,next,.024f,0x292829);
                    last = next;
                }
            }
            previous = p;
        }
        var poles = m.Build(transform,"Purok • linya ng kuryente",Vector3.zero,wardrobe.Paint);
        foreach (var point in road)
            Solid(poles,PoleBase(point)+Vector3.up*2,new Vector3(.29f,5,.29f));
        BuildStore(TulayWorld.MapPosition(new Vector3(5,0,22)));
    }

    BoxCollider storeCounter;
    bool QueryStoreSign() => storeCounter && LookingAt(storeCounter,3.2f);
    void ExecuteStoreSign() => StartCoroutine(ReadStoreSign());

    System.Collections.IEnumerator ReadStoreSign()
    {
        talking = true;
        prompt = "";
        yield return SpokenLine("Mark", night
            ? "Sarado na. May nakasulat sa ibaba. ‘Huwag tatawid sa tulay pag madilim.’"
            : "May malamig na tubig at load dito. Sa kaliwa ang daan papuntang court, sa kanan ang tulay.");
        talking = false;
    }

    Material shopInk;
    void PaintedSign(Transform root, Vector3 at, string text, float width)
    {
        var sign = new GameObject("Painted sign").AddComponent<TextMesh>();
        sign.transform.SetParent(root,false);
        sign.transform.localPosition = at;
        sign.anchor = TextAnchor.MiddleCenter;
        sign.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var face=sign.GetComponent<Renderer>();
        if(!shopInk) shopInk=new Material(Resources.Load<Shader>("TulayShopInk"));
        shopInk.mainTexture=sign.font.material.mainTexture;
        face.sharedMaterial=shopInk;
        sign.fontSize = 64;
        sign.text = text;
        sign.color = new Color(1,.88f,.59f);
        float measured = sign.GetComponent<Renderer>().bounds.size.x;
        if (measured > 0) sign.transform.localScale = Vector3.one * (width / measured);
    }

    void BuildStore(Vector3 site)
    {
        var m = new TulayDetailMesh();
        const int teal = 0x42766a, wood = 0x725039, cream = 0xf0d293;
        // Road-facing shop with a shaded waiting bench and a walkable apron.
        m.Box(0,-.12f,-1.7f,5.6f,.34f,7.4f,0x92785d);
        for (int i = 0; i < 6; i++)
            m.Box(-1.15f + .46f*i,.059f,-4.02f,.43f,.015f,2.7f,0xb39976);
        // Bottles in a returnable drinks crate beside the service window.
        m.Box(1.75f,.22f,-1.8f,.64f,.34f,.44f,0xa83827);
        for (int i = 0; i < 6; i++)
        {
            float x = 1.54f + i%3*.2f, z = -1.9f + i/3*.2f;
            m.Round(x,.45f,z,.068f,.075f,.068f,0x315343,.45f);
            m.Round(x,.55f,z,.029f,.045f,.029f,0x355944,1);
        }
        m.Box(0,1.64f,1.25f,4.5f,3.2f,.14f,teal);
        foreach (int s in new[]{-1,1})
        {
            m.Box(2.2f*s,1.64f,0,.12f,3.2f,2.6f,teal);
            m.Box(2.15f*s,1.52f,-2.47f,.12f,3.1f,.12f,wood);
            m.Box(1.86f*s,1.52f,-1.24f,.7f,3,.12f,teal);
        }
        m.Box(0,.56f,-1.24f,4.4f,1.04f,.15f,teal);
        m.Box(0,1.1f,-1.32f,3.35f,.11f,.67f,wood);
        m.Box(0,2.72f,-1.26f,4.4f,.47f,.14f,wood);
        for (int i=-12;i<=12;i++)
            m.Box(new Vector3(i*.202f,3.18f,-.61f),new Vector3(.21f,.067f,4.35f),
                Quaternion.Euler(-7,0,0),i%2==0 ? 0x914839 : 0xa95840);
        int[] packets = {0xbe4231,0xe6ad35,0x457d91,0x7e9846,0xd88140};
        for (int row=0;row<4;row++)
        {
            float y=.88f+row*.39f;
            m.Box(0,y,.54f,4,.06f,.54f,wood);
            for (int i=0;i<20;i++)
            {
                float x=-1.8f+i*.19f;
                m.Round(x,y+.16f,.45f,.073f,.125f,.073f,packets[(i/3+row)%5],1,8);
                m.Round(x,y+.16f,.45f,.075f,.038f,.075f,cream,1,8);
            }
        }
        for (int i=-8;i<=8;i++)
        {
            m.Box(i*.177f,2.13f,-1.27f,.017f,.79f,.017f,0x433d34);
            if (Mathf.Abs(i)<4) continue;
            for (int k=0;k<4;k++)
            {
                float y=2.41f-k*.19f;
                m.Box(i*.177f,y,-1.36f,.153f,.179f,.039f,packets[(i+10)%5]);
                m.Box(i*.177f,y,-1.384f,.102f,.042f,.012f,cream);
            }
        }
        m.Box(0,1.74f,-1.27f,3,.03f,.035f,wood);
        m.Box(0,2.68f,-2.59f,4.4f,.55f,.105f,0x84362d);
        m.Box(0,2.37f,-2.59f,4.4f,.06f,.11f,cream);
        m.Box(-1.39f,.51f,-3.12f,1.73f,.1f,.43f,wood);
        foreach (float x in new[]{-2.08f,-.7f})
            m.Box(x,.28f,-3.12f,.12f,.46f,.38f,wood);
        var root=m.Build(transform,"Tindahan ni Boby",site,wardrobe.Paint);
        Solid(root,new Vector3(0,-.12f,-1.7f),new Vector3(5.6f,.34f,7.4f));
        Solid(root,new Vector3(0,1.55f,0),new Vector3(4.5f,3,2.6f));
        Solid(root,new Vector3(1.75f,.32f,-1.8f),new Vector3(.64f,.54f,.44f));
        Solid(root,new Vector3(-1.39f,.3f,-3.12f),new Vector3(1.73f,.5f,.43f));
        foreach (int side in new[]{-1,1})
            Solid(root,new Vector3(2.15f*side,1.52f,-2.47f),new Vector3(.12f,3.1f,.12f));
        var signFrame=new TulayDetailMesh();
        signFrame.Box(-2.08f,2.68f,-2.67f,.09f,.62f,.08f,0x4a2d22);
        signFrame.Box(2.08f,2.68f,-2.67f,.09f,.62f,.08f,0x4a2d22);
        signFrame.Box(0,2.98f,-2.67f,4.25f,.09f,.08f,0x4a2d22);
        signFrame.Box(0,2.38f,-2.67f,4.25f,.09f,.08f,0x4a2d22);
        signFrame.Build(root,"Boby sign frame",Vector3.zero,wardrobe.Paint);
        PaintedSign(root,new Vector3(0,2.68f,-2.66f),"BOBY'S  SARI-SARI  STORE",4.05f);
        PaintedSign(root,new Vector3(0,.65f,-1.33f),"LOAD  •  TUBIG  •  YELO",2.45f);
        PaintedSign(root,new Vector3(0,.34f,-1.33f),"<  COURT        TULAY  >",2.2f);
        StreetLamp(site+new Vector3(0,2.28f,-1.97f));
        storeCounter=InteractionTarget("Tindahan",site+new Vector3(0,1.36f,-1.55f),new Vector3(3,.85f,.25f));
    }
}
