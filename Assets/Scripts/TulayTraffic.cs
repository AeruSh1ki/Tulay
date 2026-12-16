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
        public float direction, speed, cruise, axle=AxleOffset, radius=.33f;
    }

    Vehicle[] traffic;

    void SetupTraffic()
    {
        traffic = new[] { MakeCar(false,1,26,0x9f4032), MakeCar(true,-1,96,0x9cabaf),
            Motorcycle(1,54,0x214f94,0xd7ae45), Motorcycle(-1,67,0xa93021,0x356857) };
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
        return FinishVehicle(car,start,new Vector3(0,.73f,2.22f));
    }

    Vehicle Motorcycle(int direction,float start,int paint,int shirt)
    {
        const int steel=0x9b9b96, rubber=0x232328, denim=0x30415a, skin=0xa9704b;
        var m=new TulayDetailMesh();
        m.Round(0,.46f,0,.16f,.19f,.22f,0x565550,1,10);
        m.Round(0,.73f,.19f,.19f,.14f,.26f,paint);
        m.Round(0,.759f,-.27f,.168f,.07f,.43f,rubber);
        m.Beam(new Vector3(0,.56f,0),new Vector3(0,.75f,-.76f),.145f,paint);
        m.Box(0,.74f,-.75f,.21f,.09f,.046f,0xd8271b,0,175);
        m.Box(0,.61f,-.76f,.19f,.12f,.024f,0xd6d3ba);
        m.Beam(new Vector3(.17f,.32f,.12f),new Vector3(.17f,.41f,-.77f),.078f,steel);
        m.Box(0,.943f,.44f,.25f,.19f,.16f,paint);
        m.Box(0,.95f,.536f,.185f,.12f,.032f,0xffedb5,0,222);
        m.Box(0,1.04f,.39f,.72f,.042f,.05f,steel);
        foreach(int s in new[]{-1,1})
        {
            Vector3 At(float x,float y,float z) => new Vector3(s*x,y,z);
            m.Beam(At(.085f,.292f,.65f),At(.085f,1.04f,.39f),.041f,steel);
            m.Beam(At(.085f,.292f,-.65f),At(.085f,.46f,0),.055f,rubber);
            m.Beam(At(.085f,.292f,-.65f),At(.085f,.69f,-.44f),.044f,steel);
            m.Beam(At(.243f,1.04f,.39f),At(.353f,1.21f,.43f),.016f,steel);
            m.Box(s*.353f,1.21f,.43f,.115f,.072f,.038f,rubber);
            m.Beam(At(.105f,.89f,-.23f),At(.213f,.67f,.12f),.147f,denim);
            m.Beam(At(.213f,.67f,.12f),At(.215f,.36f,-.045f),.118f,denim);
            m.Box(s*.215f,.327f,.018f,.125f,.09f,.236f,rubber);
            m.Beam(At(.18f,1.333f,-.06f),At(.27f,1.09f,.07f),.117f,shirt);
            m.Beam(At(.27f,1.09f,.07f),At(.31f,1.04f,.39f),.085f,skin);
            m.Round(s*.31f,1.04f,.39f,.053f,.056f,.069f,rubber);
        }
        m.Round(0,.888f,-.23f,.19f,.11f,.165f,denim);
        m.Box(new Vector3(0,1.132f,-.137f),new Vector3(.358f,.516f,.264f),Quaternion.Euler(18,0,0),shirt);
        m.Round(0,1.43f,-.028f,.087f,.115f,.087f,skin);
        m.Round(0,1.602f,.01f,.163f,.189f,.18f,paint);
        m.Round(0,1.625f,.095f,.16f,.102f,.139f,0x192637);
        var bike=new Vehicle { direction=direction, cruise=10.6f, axle=.65f, radius=.292f,
            body=m.Build(transform,"Motorsiklo",Vector3.zero,wardrobe.Paint), wheels=new Transform[2] };
        Solid(bike.body,new Vector3(0,.78f,0),new Vector3(.59f,1.43f,1.84f));
        for(int i=0;i<2;i++)
        {
            var wheel=new TulayDetailMesh();
            wheel.Round(0,0,0,.292f,.064f,.292f,rubber,1,20);
            wheel.Round(0,0,0,.212f,.067f,.212f,steel,1,16);
            wheel.Round(0,0,0,.186f,.07f,.186f,0x31333b,1,16);
            for(int j=0;j<5;j++) wheel.Box(0,0,0,.375f,.147f,.014f,steel,j*36);
            bike.wheels[i]=wheel.Build(bike.body,"Gulong",new Vector3(0,bike.radius,i==0?bike.axle:-bike.axle),wardrobe.Paint);
            bike.wheels[i].localRotation=Quaternion.Euler(0,0,90);
        }
        return FinishVehicle(bike,start,new Vector3(0,.95f,.59f));
    }

    Vehicle FinishVehicle(Vehicle car,float start,Vector3 lamp)
    {
        car.headlights = new GameObject("Low beams").AddComponent<Light>();
        car.headlights.transform.SetParent(car.body,false);
        car.headlights.transform.localPosition = lamp;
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
        return HighwayY + BridgeRise * Mathf.Clamp01(1-runoff/RampRun);
    }

    static void PositionCar(Vehicle car, float z)
    {
        // Sample both axles so the car tips gradually at the ends of the ramps.
        float front = RoadHeight(z+car.axle);
        float back = RoadHeight(z-car.axle);
        car.body.position = new Vector3(Crossing.x+car.direction*2.65f,(front+back)/2,z);
        car.body.rotation = Quaternion.LookRotation(new Vector3(0,front-back,2*car.axle)*car.direction);
    }

    void UpdateTraffic()
    {
        if ((arriving && !flying) || traffic == null || stage == Stage.Title || stage == Stage.End || stage == Stage.Dream ||
            paused || inventoryOpen || mapOpen) return;
        foreach (var car in traffic)
        {
            var p = car.body.position;
            var offset = player.transform.position-p;
            float ahead = offset.z*car.direction;
            float speed = car.cruise * (1-.22f*rainAmount);
            if (Mathf.Abs(p.z-Crossing.z)<DeckHalfLength+RampRun+8) speed *= .72f;
            bool giveWay = Mathf.Abs(offset.x)<1.8f && ahead > -2.6f;
            float gap = Mathf.Max(0,ahead-(riding?4.6f:3.6f));
            foreach(var other in traffic)
            {
                if(other==car || other.direction!=car.direction) continue;
                float distance=(other.body.position.z-p.z)*car.direction;
                if(distance<0) distance+=RoadEnd-RoadStart;
                float clearance=Mathf.Max(0,distance-car.axle-other.axle-3);
                gap=giveWay?Mathf.Min(gap,clearance):clearance;
                giveWay=true;
            }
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
                wheel.Rotate(car.body.right,travel/car.radius*Mathf.Rad2Deg,Space.World);
            car.headlights.enabled = night || rainAmount>.5f;
        }
    }
}
