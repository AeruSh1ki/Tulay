using UnityEngine;

public partial class TulayGame
{
    const float AxleOffset = 1.34f;
    const float RoadStart = -47 * TulayWorld.MapSpread;
    const float RoadEnd = 127 * TulayWorld.MapSpread;
    static readonly Vector3 Crossing = TulayWorld.MapPosition(new Vector3(58,0,49));

    sealed class Vehicle
    {
        public Transform body;
        public Transform[] wheels = new Transform[4];
        public Light headlights;
        public float direction, speed, cruise;
    }

    Vehicle[] traffic;

    void SetupTraffic()
    {
        traffic = new[] { MakeCar(false,1,26,0x9f4032), MakeCar(true,-1,96,0x9cabaf) };
    }

    Vehicle MakeCar(bool pickup, int direction, float start, int paint)
    {
        const int glass = 0x25383e, rubber = 0x232325, chrome = 0xb7afa1;
        var mesh = new TulayDetailMesh();
        mesh.Box(0,.57f,0,1.78f,.52f,4.3f,paint);
        mesh.Box(0,.84f,1.47f,1.74f,.09f,1.29f,paint);
        float rear = pickup ? -.54f : -1.22f;
        mesh.Box(0,1.11f,(rear+.67f)/2,1.56f,.56f,.67f-rear,glass);
        mesh.Box(0,1.42f,(rear+.67f)/2,1.65f,.09f,.78f-rear,paint);
        mesh.Box(new Vector3(0,1.11f,.83f),new Vector3(1.55f,.68f,.08f),Quaternion.Euler(-32,0,0),glass);
        if (pickup) mesh.Box(0,.84f,-1.37f,1.49f,.04f,1.37f,rubber);
        else mesh.Box(0,.84f,-1.68f,1.73f,.09f,.9f,paint);
        foreach (int side in new[]{-1,1})
        {
            float x = side*.79f;
            mesh.Box(x,1.12f,rear,.065f,.56f,.11f,paint);
            mesh.Box(x,1.12f,.03f,.065f,.56f,.075f,rubber);
            mesh.Beam(new Vector3(x,.84f,1.02f),new Vector3(x,1.39f,.66f),.067f,paint);
            mesh.Box(side*.91f,.98f,.65f,.24f,.115f,.18f,rubber);
            mesh.Box(side*.9f,.71f,.04f,.032f,.04f,.19f,chrome);
            if (pickup) mesh.Box(side*.824f,.93f,-1.36f,.12f,.24f,1.55f,paint);
            mesh.Box(side*.62f,.69f,2.16f,.39f,.17f,.04f,0xffe8b2,0,228);
            mesh.Box(side*.65f,.67f,-2.16f,.32f,.21f,.04f,0xdf301c,0,165);
            mesh.Box(0,.39f,side*2.15f,1.79f,.13f,.12f,chrome);
            mesh.Box(0,.48f,side*2.22f,.42f,.14f,.02f,0xe3ded0);
        }
        mesh.Box(0,.69f,2.16f,.79f,.2f,.04f,rubber);
        var car = new Vehicle {
            body = mesh.Build(transform,pickup ? "Pickup" : "Sedan",Vector3.zero,wardrobe.Paint),
            direction = direction, cruise = pickup ? 8 : 9.5f
        };
        Solid(car.body,new Vector3(0,.77f,0),new Vector3(1.83f,1.33f,4.35f));
        for (int i=0;i<4;i++)
        {
            var wheel = new TulayDetailMesh();
            wheel.Round(0,0,0,.33f,.12f,.33f,rubber,1,16);
            wheel.Round(0,0,0,.205f,.13f,.205f,chrome,1,12);
            wheel.Box(0,0,0,.32f,.27f,.048f,0x525256);
            car.wheels[i] = wheel.Build(car.body,"Gulong",
                new Vector3(i%2==0 ? -.84f : .84f,.33f,i<2 ? AxleOffset : -AxleOffset),wardrobe.Paint);
            car.wheels[i].localRotation = Quaternion.Euler(0,0,90);
        }
        car.headlights = new GameObject("Low beams").AddComponent<Light>();
        car.headlights.transform.SetParent(car.body,false);
        car.headlights.transform.localPosition = new Vector3(0,.73f,2.22f);
        car.headlights.transform.localRotation = Quaternion.Euler(8,0,0);
        car.headlights.type = LightType.Spot;
        car.headlights.range = 19;
        car.headlights.spotAngle = 54;
        car.headlights.color = new Color(1,.87f,.63f);
        car.headlights.intensity = 3;
        car.headlights.enabled = false;
        PositionCar(car,start*TulayWorld.MapSpread);
        return car;
    }

    static float RoadHeight(float z)
    {
        float runoff = Mathf.Abs(z-Crossing.z)-DeckHalfLength;
        return .66f + BridgeRise * Mathf.Clamp01(1-runoff/RampRun);
    }

    static void PositionCar(Vehicle car, float z)
    {
        // Sample both axles so the car tips gradually at the ends of the ramps.
        float front = RoadHeight(z+AxleOffset);
        float back = RoadHeight(z-AxleOffset);
        car.body.position = new Vector3(Crossing.x+car.direction*2.65f,(front+back)/2,z);
        car.body.rotation = Quaternion.LookRotation(new Vector3(0,front-back,2*AxleOffset)*car.direction);
    }

    void UpdateTraffic()
    {
        if (arriving || traffic == null || stage == Stage.Title || stage == Stage.End || stage == Stage.Dream ||
            paused || inventoryOpen || mapOpen) return;
        foreach (var car in traffic)
        {
            var p = car.body.position;
            var offset = player.transform.position-p;
            float ahead = offset.z*car.direction;
            float speed = car.cruise * (1-.22f*rainAmount);
            if (Mathf.Abs(p.z-Crossing.z)<DeckHalfLength+RampRun+8) speed *= .72f;
            bool giveWay = Mathf.Abs(offset.x)<1.8f && ahead > -2.6f;
            float gap = Mathf.Max(0,ahead-3.6f);
            if (giveWay) speed = Mathf.Min(speed,Mathf.Sqrt(10*gap));
            car.speed = Mathf.MoveTowards(car.speed,speed,Time.deltaTime*(speed<car.speed?6:2.5f));
            float travel = car.speed*Time.deltaTime;
            if (giveWay) travel = Mathf.Min(travel,gap);
            float z = p.z+travel*car.direction;
            if (z>RoadEnd || z<RoadStart)
            {
                float entry = car.direction>0 ? RoadStart : RoadEnd;
                if (Mathf.Abs(player.transform.position.z-entry)<12) continue;
                z = entry;
            }
            PositionCar(car,z);
            foreach (var wheel in car.wheels)
                wheel.Rotate(car.body.right,travel/.33f*Mathf.Rad2Deg,Space.World);
            car.headlights.enabled = night || rainAmount>.5f;
        }
    }
}
