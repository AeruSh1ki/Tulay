using System.Collections.Generic;
using UnityEngine;

public partial class TulayGame
{
    const float BridgeRise = 2f;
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
            doors.Add(panel, door);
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
        }
    }

    bool HandleDoors()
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
        if (!Physics.Raycast(view.position, view.forward, out var hit, 2.5f,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
            || !doors.TryGetValue(hit.collider, out var selected)) return false;
        offerMeal = false;
        prompt = selected.open ? "Isara ang pinto" : "Buksan ang pinto";
        if (Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0))
        {
            selected.open = !selected.open;
            Cue();
            prompt = "";
        }
        return true;
    }

    void RaiseBridge()
    {
        var bridge = world.transform.Find("Nagas Bridge and river");
        if (!bridge) return;
        foreach (Transform part in bridge)
        {
            var p = part.localPosition;
            if (Mathf.Abs(p.x - 58) > 5 || p.z < 36.5f || p.z > 61.5f || p.y < .55f) continue;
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
            var middle = new Vector3(0, .66f + BridgeRise / 2, side * (edge + run / 2));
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
                m.Box(x, 1.1f, side * (edge + run), .29f, 1.05f, .29f, 0x76766c);
                m.Box(x, 1.24f, side * edge, .7f, 2.65f, .82f, 0x67675f);
                m.Box(x, 1.2f, side * 7, .77f, 2.65f, .88f, 0x64645d);
                m.Box(x, 2.36f, 0, .55f, .48f, 2 * edge, 0x595b53);
            }
        }
        m.Build(transform, "Nagas • concrete piers and ramps", center, wardrobe.Paint);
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
        var m = new TulayDetailMesh();
        Vector3 previous = Vector3.zero;
        var road = new[] { new Vector2(-53, 10), new Vector2(-42, 6.7f), new Vector2(-30, 10.5f),
            new Vector2(-22, 20), new Vector2(-12, 24.3f), new Vector2(0, 21.4f),
            new Vector2(10, 22.6f), new Vector2(21, 31.4f), new Vector2(32, 35), new Vector2(44, 35.3f) };
        foreach (var point in road)
        {
            var p = TulayWorld.MapPosition(new Vector3(point.x, 0, point.y));
            m.Round(p.x, 3.1f, p.z, .16f, 3.6f, .16f, 0x858075, .65f);
            m.Box(p.x, 6.28f, p.z, .14f, .14f, 1.9f, 0x524637);
            m.Beam(p + new Vector3(0,4.6f,0), p + new Vector3(0,5.3f,-1.4f), .08f, 0x696b64);
            m.Box(p.x,5.3f,p.z-1.54f,.44f,.15f,.73f,0x464543);
            m.Box(p.x,5.2f,p.z-1.54f,.37f,.08f,.63f,0xffdfaa,0,210);
            StreetLamp(p + new Vector3(0,4.85f,-1.54f));
            for (int wire = -1; wire <= 1; wire++)
            {
                var pin = new Vector3(0,6.53f,wire * .77f);
                m.Round(p.x,6.43f,p.z+pin.z,.075f,.12f,.075f,0x454947,1);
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
            Solid(poles,TulayWorld.MapPosition(new Vector3(point.x,2,point.y)),new Vector3(.29f,5,.29f));
        BuildStore(TulayWorld.MapPosition(new Vector3(5,0,22)));
    }

    BoxCollider storeCounter;

    System.Collections.IEnumerator ReadStoreSign()
    {
        talking = true;
        prompt = "";
        yield return SpokenLine("Mark", night
            ? "Sarado na. May nakasulat sa ibaba. ‘Huwag tatawid sa tulay pag madilim.’"
            : "May malamig na tubig at load dito. Sa kaliwa ang daan papuntang court, sa kanan ang tulay.");
        talking = false;
    }

    static void PaintedSign(Transform root, Vector3 at, string text, float width)
    {
        var sign = new GameObject("Painted sign").AddComponent<TextMesh>();
        sign.transform.SetParent(root,false);
        sign.transform.localPosition = at;
        sign.anchor = TextAnchor.MiddleCenter;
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
        var root=m.Build(transform,"Tindahan ni Nena",site,wardrobe.Paint);
        Solid(root,new Vector3(0,-.12f,-1.7f),new Vector3(5.6f,.34f,7.4f));
        Solid(root,new Vector3(0,1.55f,0),new Vector3(4.5f,3,2.6f));
        Solid(root,new Vector3(1.75f,.32f,-1.8f),new Vector3(.64f,.54f,.44f));
        Solid(root,new Vector3(-1.39f,.3f,-3.12f),new Vector3(1.73f,.5f,.43f));
        foreach (int side in new[]{-1,1})
            Solid(root,new Vector3(2.15f*side,1.52f,-2.47f),new Vector3(.12f,3.1f,.12f));
        PaintedSign(root,new Vector3(0,2.68f,-2.66f),"NENA'S  SARI-SARI  STORE",4.05f);
        PaintedSign(root,new Vector3(0,.65f,-1.33f),"LOAD  •  TUBIG  •  YELO",2.45f);
        PaintedSign(root,new Vector3(0,.34f,-1.33f),"<  COURT        TULAY  >",2.2f);
        StreetLamp(site+new Vector3(0,2.28f,-1.97f));
        storeCounter=InteractionTarget("Tindahan",site+new Vector3(0,1.36f,-1.55f),new Vector3(3,.85f,.25f));
    }
}
