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
        var mesh = TulayCoachwork.Car(pickup,paint,AxleOffset);
        var car = new Vehicle {
            body = mesh.Build(transform,pickup ? "Pickup" : "Sedan",Vector3.zero,wardrobe.Paint),
            direction = direction, cruise = pickup ? 8 : 9.5f
        };
        Solid(car.body,new Vector3(0,.77f,0),new Vector3(1.83f,1.33f,4.35f));
        for (int i=0;i<4;i++)
        {
            var wheel = TulayCoachwork.Wheel(.33f,.12f,i%2==0 ? -1 : 1,pickup);
            car.wheels[i] = wheel.Build(car.body,"Gulong",
                new Vector3(i%2==0 ? -.87f : .87f,.33f,i<2 ? AxleOffset : -AxleOffset),wardrobe.Paint);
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
