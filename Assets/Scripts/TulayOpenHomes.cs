using UnityEngine;
using System.Collections.Generic;

public partial class TulayWorld
{
    internal void TrimBakedVillage()
    {
        var yards = transform.Find("Household details");
        if (!yards || !yards.Find("Yard " + (NeighborhoodCount + 3))) return;
        foreach (Transform yard in yards)
            if (yard.name.StartsWith("Yard ") && int.TryParse(yard.name.Substring(5), out int index)
                && index >= NeighborhoodCount + 3) yard.gameObject.SetActive(false);
        var lanes = transform.Find("Land/Foot lanes");
        if (lanes) VillageLanes(lanes.GetComponent<MeshFilter>());
    }

    // Keep the editor preview intact. Runtime shells share one doorless mesh per material and style.
    internal void OpenShell(Transform house, int type)
    {
        var parts = HouseType(type, true);
        string prefix = "House type " + type + " ";
        foreach (var filter in house.GetComponentsInChildren<MeshFilter>())
        {
            string label = filter.sharedMesh.name;
            if (!label.StartsWith(prefix)) continue;
            if (parts.TryGetValue(label.Substring(prefix.Length), out var mesh)) filter.sharedMesh = mesh;
            else filter.gameObject.SetActive(false);
        }
        foreach (var box in house.GetComponents<BoxCollider>())
            if (Mathf.Abs(box.center.z + 2.35f) < .01f && Mathf.Abs(box.size.x - 1.14f) < .01f)
                box.enabled = false;
    }

    void OnDestroy()
    {
        if (channelCurrent) Destroy(channelCurrent);
        foreach (var style in houseTypes)
            if (style.Key >= 6)
                foreach (var mesh in style.Value.Values) Destroy(mesh);
    }
}

public partial class TulayGame
{
    sealed class Drawer
    {
        public Transform front;
        public bool open;
        public string contents;
    }
    readonly Dictionary<Collider, Drawer> drawers = new();

    BoxCollider television;
    Transform screen;
    Light bedsideLamp;
    BoxCollider lampSwitch;

    void OpenNeighborhood()
    {
        var homes = world.transform.Find("Purok homes");
        if (!homes) return;
        var tv = new TulayDetailMesh();
        for (int i=0;i<16;i++)
            tv.Box(0,(i-7.5f)*.019f,0,.52f,.019f,.01f,i%2==0?0x749590:0xacc5b9,0,215);
        Vector3 display = Grandparents + new Vector3(1.365f,.99f,3.9f);
        screen = tv.Build(transform,"Telebisyon",display,wardrobe.Paint);
        screen.gameObject.SetActive(false);
        television = InteractionTarget("TV",display,new Vector3(.8f,.5f,.1f));
        var lampPosition = Grandparents + new Vector3(-.34f,1.44f,2);
        lampSwitch = InteractionTarget("Lampara",lampPosition,new Vector3(.49f,.55f,.49f));
        bedsideLamp = transform.Find("Bedside light").GetComponent<Light>();
        world.TrimBakedVillage();
        foreach (Transform home in homes)
        {
            if (!home.name.Contains(" house ") ||
                !int.TryParse(home.name.Substring(home.name.LastIndexOf(' ') + 1), out int number)) continue;
            if (number > TulayWorld.NeighborhoodCount)
            {
                home.gameObject.SetActive(false);
                continue;
            }
            int type = (number - 1) % 6;
            world.OpenShell(home, type);
            bool raised = type >= 2 && type <= 4;
            float floor = raised ? .78f : .16f;
            if (raised)
            {
                // Provide a continuous walk surface over the three visible treads.
                var slope = new GameObject("Entry ramp").transform;
                slope.SetParent(home, false);
                slope.localPosition = new Vector3(0,.26f,-4.52f);
                slope.localRotation = Quaternion.Euler(-32,0,0);
                Solid(slope,Vector3.zero,new Vector3(1.3f,.1f,1.85f));
            }
            else Solid(home,new Vector3(0,-.06f,-3.92f),new Vector3(1.5f,.12f,.44f));
            var panel = new TulayDetailMesh();
            panel.Box(.57f,0,0,1.14f,2.13f,.11f,0x71492e);
            for (int i=0; i<5; i++)
                panel.Box(.12f+i*.225f,0,0,.206f,2.03f,.133f,0x92603c);
            panel.Round(.975f,0,0,.067f,.067f,.145f,0xd2a459);
            var hinge = panel.Build(home,"Pinto",new Vector3(-.57f,floor+1.07f,-2.35f),wardrobe.Paint);
            Solid(hinge,new Vector3(.57f,0,0),new Vector3(1.14f,2.13f,.13f));
            doors.Add(hinge.GetComponent<BoxCollider>(),new SwingDoor { hinge=hinge });
            FurnishHome(home, floor, number);
            FinishHouse(home,type,floor,number);
        }
        var netnet = homes.Find("Netnet house");
        if (netnet) FurnishHome(netnet,.16f,32);
        AddDrawer(homes.Find("Bebe house"),new Vector3(-3.92f,.16f,4.15f),1);
        AddDrawer(homes.Find("Grandparents house"),new Vector3(3.95f,.16f,-.2f),2);
    }

    void FurnishHome(Transform home, float floor, int number)
    {
        int side = number % 2 == 0 ? 1 : -1;
        int cloth = number % 3 == 0 ? 0x46736d : number % 3 == 1 ? 0xa45a42 : 0xb29457;
        var room = new TulayDetailMesh();
        room.Box(0,.014f,.15f,1.52f,.022f,2.36f,cloth);
        for (int i=-5;i<=5;i++)
            room.Box(0,.028f,i*.19f,1.5f,.008f,.022f,0xe4c58a);
        float bed = side*1.93f;
        room.Box(bed,.21f,1.55f,1.2f,.42f,2.3f,0x573927);
        room.Box(bed,.49f,1.55f,1.18f,.14f,2.26f,0xdac599);
        room.Box(bed,.57f,1.08f,1.2f,.045f,1.35f,cloth);
        room.Round(bed,.62f,2.28f,.43f,.1f,.26f,0xeee1bd);
        float table = -side*1.84f;
        room.Box(table,.75f,-.4f,1.26f,.095f,.86f,0x966437);
        foreach (int x in new[]{-1,1})
            foreach (int z in new[]{-1,1})
                room.Box(table+x*.51f,.36f,-.4f+z*.33f,.09f,.72f,.09f,0x664029);
        room.Round(table,.85f,-.4f,.22f,.055f,.22f,0xe1ccab,1.3f);
        room.Round(table+.35f,.91f,-.4f,.081f,.115f,.081f,cloth,1);
        room.Round(0,2.18f,.5f,.14f,.1f,.14f,0xffd296,.6f,10,212);
        var root = room.Build(home,"Silid",Vector3.up*floor,wardrobe.Paint);
        Solid(root,new Vector3(bed,.28f,1.55f),new Vector3(1.2f,.56f,2.3f));
        Solid(root,new Vector3(table,.4f,-.4f),new Vector3(1.26f,.8f,.86f));
        AddDrawer(home,new Vector3(-side*1.8f,floor,2.58f),number);
        AddInteriorDetails(home,floor,number,side,cloth);
    }

    void AddInteriorDetails(Transform home,float floor,int number,int side,int cloth)
    {
        var detail=new TulayDetailMesh();
        int wood=number%2==0?0x6f4930:0x845438;
        int trim=number%3==0?0xc18b55:0x9b6842;
        // A small capiz-style window, curtains and crossbars make the room read as a house.
        float wx=side*2.25f;
        detail.Box(wx,floor+1.68f,1.05f,.08f,1.08f,1.25f,wood);
        detail.Box(wx-side*.04f,floor+1.68f,1.05f,.045f,.91f,1.08f,0x5a7065);
        foreach(float z in new[]{.57f,1.05f,1.53f}) detail.Box(wx-side*.065f,floor+1.68f,z,.055f,.88f,.035f,trim);
        foreach(float y in new[]{floor+1.24f,floor+2.12f}) detail.Box(wx-side*.065f,y,1.05f,.055f,.045f,1.2f,trim);
        detail.Box(wx-side*.1f,floor+1.7f,.38f,.08f,1.22f,.12f,cloth);
        detail.Box(wx-side*.1f,floor+1.7f,1.72f,.08f,1.22f,.12f,cloth);

        // Wall shelf with enamel cups, a rice tin and a folded banig.
        float shelf=-side*1.62f;
        detail.Box(shelf,floor+1.72f,3.55f,1.35f,.08f,.38f,wood);
        detail.Box(shelf,floor+1.98f,3.55f,1.28f,.07f,.3f,wood);
        for(int i=-1;i<=1;i++)
        {
            detail.Round(shelf+i*.35f,floor+1.86f,3.4f,.095f,.14f,.095f,
                i==0?0xd6cbb0:0x71908a,1.15f,10);
            detail.Round(shelf+i*.35f,floor+2.08f,3.49f,.12f,.16f,.12f,
                i==0?0x9c7045:0xb9a064,1.15f,10);
        }

        // Low cooking corner and water jar. These are simple shared meshes for low-end devices.
        float cx=side*1.42f;
        detail.Box(cx,floor+.48f,3.35f,1.05f,.78f,.72f,wood);
        detail.Box(cx,floor+.9f,3.35f,1.14f,.08f,.8f,trim);
        detail.Round(cx,floor+1.01f,3.35f,.28f,.04f,.28f,0x303034,1,12);
        detail.Round(cx+.33f,floor+1.09f,3.35f,.07f,.1f,.07f,0xe1bc70,1,10);
        detail.Round(cx-side*.82f,floor+.54f,3.35f,.3f,.53f,.3f,0xb8a17e,1,12);
        detail.Round(cx-side*.82f,floor+1.08f,3.35f,.33f,.06f,.33f,0xd5c298,1,12);

        // Woven wall ornament and a hanging bulb add silhouette and warm detail.
        float art=-side*2.2f;
        detail.Box(art,floor+2.32f,.52f,.72f,.78f,.035f,0x9b6b43);
        for(int i=-3;i<=3;i++) detail.Box(art+i*.09f,floor+2.32f,.49f,.025f,.66f,.045f,i%2==0?0xc89b5c:0x6f5436);
        detail.Box(art,floor+2.72f,.48f,.68f,.025f,.05f,0x5d422c);
        detail.Beam(new Vector3(0,floor+2.95f,.15f),new Vector3(0,floor+2.35f,.15f),.018f,wood);
        detail.Round(0,floor+2.27f,.15f,.12f,.12f,.12f,0xffc878,.65f,10,212);
        detail.Round(0,floor+2.18f,.15f,.16f,.035f,.16f,0xffe2a0,1,10);
        detail.Build(home,"Mga detalye sa loob",Vector3.zero,wardrobe.Paint);
    }

    void AddDrawer(Transform home, Vector3 position, int number)
    {
        if (!home) return;
        var cabinet = new TulayDetailMesh();
        cabinet.Box(0,.3f,0,1,.6f,.62f,0x65432c);
        cabinet.Box(0,.9f,0,1.07f,.075f,.69f,0x997049);
        foreach (int side in new[]{-1,1})
            cabinet.Box(side*.47f,.73f,0,.06f,.26f,.62f,0x774f35);
        var root = cabinet.Build(home,"Aparador",position,wardrobe.Paint);
        Solid(root,new Vector3(0,.46f,.01f),new Vector3(1,.92f,.62f));
        var tray = new TulayDetailMesh();
        tray.Box(0,.738f,-.352f,.91f,.24f,.076f,0xac7947);
        tray.Round(0,.73f,-.422f,.05f,.04f,.043f,0xeac384);
        tray.Box(0,.63f,-.07f,.85f,.035f,.52f,0x573725);
        tray.Box(.05f,.66f,-.16f,.27f,.015f,.18f,0xe8d9ad,number*17);
        var front = tray.Build(root,"Kahon",Vector3.zero,wardrobe.Paint);
        Solid(front,new Vector3(0,.73f,-.39f),new Vector3(.9f,.25f,.12f));
        string[] notes = { "Listahan ng utang sa tindahan.", "Lumang larawan ng tulay.",
            "May dalawang pangalan dito. Atan at Nine.", "Resibo ng bayad sa kuryente." };
        drawers.Add(front.GetComponent<BoxCollider>(), new Drawer {front=front,contents=notes[number%4]});
    }

    enum FurnitureTarget { None, Tv, Lamp, Drawer }
    readonly struct FurnitureQuery
    {
        public readonly FurnitureTarget Target; public readonly Drawer Drawer; public readonly bool On; public readonly string Prompt;
        public bool Available => Target!=FurnitureTarget.None;
        public FurnitureQuery(FurnitureTarget target,Drawer drawer,bool on,string prompt){Target=target;Drawer=drawer;On=on;Prompt=prompt;}
    }
    void AnimateDrawers()
    {
        foreach (var drawer in drawers.Values)
        {
            Vector3 target = drawer.open ? Vector3.back*.36f : Vector3.zero;
            if (drawer.front.localPosition == target) continue;
            drawer.front.localPosition = Vector3.MoveTowards(drawer.front.localPosition,target,Time.deltaTime);
        }
    }
    FurnitureQuery QueryFurniture()
    {
        bool tv = LookingAt(television,2.5f);
        if (tv || LookingAt(lampSwitch,2.5f))
        {
            bool on = tv ? screen.gameObject.activeSelf : bedsideLamp.enabled;
            return new FurnitureQuery(tv?FurnitureTarget.Tv:FurnitureTarget.Lamp,null,on,(on ? "Patayin ang " : "Buksan ang ") + (tv ? "TV" : "lampara"));
        }
        if (!Physics.Raycast(view.position,view.forward,out var hit,2.35f,Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore) || !drawers.TryGetValue(hit.collider,out var selected)) return default;
        return new FurnitureQuery(FurnitureTarget.Drawer,selected,selected.open,selected.open ? "Isara ang kahon" : "Buksan ang kahon");
    }
    void ExecuteFurniture(FurnitureQuery query)
    {
        if(query.Target==FurnitureTarget.Tv){Cue();screen.gameObject.SetActive(!query.On);return;}
        if(query.Target==FurnitureTarget.Lamp){Cue();bedsideLamp.enabled=!query.On;Shader.SetGlobalVector("_BedroomLight",query.On?Vector3.down*1000:bedsideLamp.transform.position);return;}
        query.Drawer.open=!query.Drawer.open; Cue();
        if(query.Drawer.open){itemNotice=query.Drawer.contents;itemNoticeUntil=Time.unscaledTime+4;}
    }
    bool HandleFurniture()
    {
        AnimateDrawers();
        var query=QueryFurniture();
        if(!query.Available) return false;
        offerMeal = false;
        prompt = query.Prompt;
        if (Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0))
            ExecuteFurniture(query);
        return true;
    }
}
