using UnityEngine;

public partial class TulayGame
{
    Material canopy, treeBark, highlands;

    void DressSpillway()
    {
        var supper = Bebe+new Vector3(0,2.39f,1);
        var reading = Grandparents+new Vector3(-.34f,1.45f,2);
        var yard = Johann+new Vector3(1,2.48f,-.85f);
        Shader.SetGlobalFloat("_TulayNight",0);
        Shader.SetGlobalFloat("_TulayDusk",0);
        Shader.SetGlobalVector("_DinnerLight",supper);
        Shader.SetGlobalVector("_BedroomLight",reading);
        Shader.SetGlobalVector("_YardLight",yard);
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight=new Color(.59f,.53f,.47f);
        fill.transform.position=supper;
        fill.range=6; fill.intensity=2;
        void Lamp(string label,Vector3 p,float range,float strength)
        {
            var light=new GameObject(label).AddComponent<Light>();
            light.transform.SetParent(transform,false);
            light.transform.position=p;
            light.type=LightType.Point;
            light.color=new Color(1,.64f,.33f);
            light.range=range; light.intensity=strength;
            light.renderMode=LightRenderMode.ForceVertex;
        }
        Lamp("Bedside light",reading,5.5f,2.6f);
        Lamp("Yard light",yard,6.8f,1.75f);
        Lamp("Santor porch",Grandparents+new Vector3(.8f,2.4f,-3.5f),7,1.9f);
        canopy=new Material(wardrobe.Paint);
        canopy.EnableKeyword("CANOPY");
        foliageGrain=FoliageGrain();
        canopy.mainTexture=foliageGrain;
        var ridge=world.transform.Find("Distant mountains/Mountain ridge");
        if(ridge)
        {
            highlands=new Material(Resources.Load<Shader>("TulayHighlands")) {mainTexture=foliageGrain};
            ridge.GetComponent<Renderer>().sharedMaterial=highlands;
        }
        treeBark=new Material(wardrobe.Paint);
        treeBark.EnableKeyword("BARK");
        TulayTrees.Plant(world.transform.Find("Coconut trees"),treeBark,canopy);
        foreach (var path in new[]{"Coconut trees/Coconut fronds","Rice fields/Rice plants"})
        {
            var plant=world.transform.Find(path);
            if (plant!=null) plant.GetComponent<Renderer>().sharedMaterial=canopy;
        }

        // Remove the old placeholder portions from the baked version of the table.
        var house=world.transform.Find("Purok homes/Bebe house");
        if (house!=null)
            foreach (Transform prop in house)
            {
                var local=prop.position-Bebe;
                if (prop.name=="Sphere" && Mathf.Abs(local.y-.98f)<.01f &&
                    Mathf.Abs(local.x)<1.8f && local.z>.3f && local.z<1.7f) prop.gameObject.SetActive(false);
            }
        DressRoom(Bebe,true);
        DressRoom(Grandparents,false);
        AddBedroomProps(Grandparents);
        AddSpillwayVegetation();
        LaySupper();
        DressVillage();
        FitDoors();
        OpenNeighborhood();
        RaiseBridge();
        DressRiprap();
        DressStreet();
        PlantSpillway();
    }

    static void Solid(Transform root,Vector3 center,Vector3 size)
    {
        var box=root.gameObject.AddComponent<BoxCollider>();
        box.center=center; box.size=size;
    }

    void DressRoom(Vector3 origin,bool dining)
    {
        var m=new TulayDetailMesh();
        int timber=dining ? 0x634536 : 0x51372a;
        int trim=dining ? 0xc69761 : 0x93613c;
        int fabric=dining ? 0x42706b : 0xb4744e;
        // Ceiling slats, joists and panelling below the sill.
        m.Box(0,3.22f,.98f,9.68f,.12f,7.65f,dining?0xbfaa8a:0x826042);
        for(int i=-3;i<=3;i++) m.Box(i*1.5f,3.1f,1,.14f,.16f,7.68f,timber);
        for(int i=0;i<5;i++)
        {
            float y=.255f+i*.182f;
            int tone=i%2==0 ? timber : timber+0x100b07;
            m.Box(0,y,4.67f,9.6f,.176f,.07f,tone);
            foreach(int sign in new[]{-1,1}) m.Box(sign*4.76f,y,1,.07f,.176f,7.38f,tone);
        }
        m.Box(0,1.105f,4.625f,9.65f,.07f,.12f,trim);
        m.Box(0,3.015f,4.61f,9.65f,.16f,.18f,timber);
        foreach(int s in new[]{-1,1})
        {
            m.Box(4.71f*s,1.105f,1,.13f,.07f,7.46f,trim);
            m.Box(4.71f*s,3,1,.18f,.2f,7.5f,timber);
            m.Box(4.77f*s,2.485f,1,.08f,.228f,7.59f,timber);
            foreach(float z in dining?new[]{-.9f,1.9f}:new[]{-2.3f,2.3f})
            {
                m.Box(4.75f*s,2.5f,z,.13f,.2f,1.75f,timber);
                m.Box(4.71f*s,1.18f,z,.25f,.075f,1.87f,trim);
                m.Box(4.77f*s,1.85f,z,.06f,1.4f,.055f,timber);
                m.Box(4.77f*s,1.85f,z,.06f,.045f,1.64f,timber);
                m.Box(4.54f*s,2.66f,z,.052f,.055f,2.2f,trim);
                for(int i=-1;i<=1;i+=2)
                    for(int k=0;k<5;k++)
                    {
                        float x=s*(4.54f+.044f*(k%2)),dz=z+i*(.91f-k*.093f);
                        m.Box(x,1.89f,dz,.073f,1.53f,.105f,k%2==0?fabric:fabric-0x17221c);
                        m.Box(x-s*.041f,1.24f,dz,.015f,.048f,.106f,0xe6bd86);
                        m.Box(x-s*.041f,1.71f,dz,.015f,.058f,.106f,trim);
                    }
            }
        }
        // Hand-painted mountain landscape and a simple wood clock.
        float cx=dining?0:-2;
        m.Box(cx,2.06f,4.59f,2.15f,1.22f,.095f,timber);
        m.Box(cx,2.06f,4.53f,2.06f,1.12f,.045f,0xefcd8c);
        m.Box(cx,2.06f,4.49f,1.95f,1.02f,.04f,0xb27950);
        m.Round(cx+.57f,2.27f,4.46f,.15f,.15f,.015f,0xffdc8c);
        for(int j=0;j<3;j++)
        {
            float z=4.43f-j*.018f;
            m.Triangle(new Vector3(cx-.97f,1.58f,z),new Vector3(cx-.25f+j*.43f,2.41f-j*.18f,z),
                new Vector3(cx+.97f,1.58f,z),j==0?0x596665:j==1?0x415253:0x303d3a);
        }
        m.Box(cx,1.61f,4.39f,1.94f,.12f,.04f,0x435751);
        float clock=dining ? -3.12f : 1.62f;
        m.Round(clock,2.3f,4.57f,.36f,.36f,.115f,timber,-1,20);
        m.Round(clock,2.3f,4.49f,.309f,.31f,.07f,0xedd7ae,-1,20);
        for(int k=0;k<12;k++)
        {
            float a=k*Mathf.PI/6;
            m.Box(clock+.243f*Mathf.Cos(a),2.3f+.243f*Mathf.Sin(a),4.425f,.022f,.028f,.03f,timber);
        }
        m.Beam(new Vector3(clock,2.3f,4.4f),new Vector3(clock-.165f,2.17f,4.4f),.022f,timber);
        m.Beam(new Vector3(clock,2.3f,4.4f),new Vector3(clock+.06f,2.18f,4.4f),.034f,timber);

        // A hutch full of tin plates, enamel mugs and family keepsakes.
        float cupboard=dining ? 2.6f : 3.3f;
        m.Box(cupboard,.62f,4.18f,2,.91f,.74f,timber);
        for(int i=-1;i<=1;i++)
        {
            float x=cupboard+i*.64f;
            m.Box(x,.64f,3.79f,.6f,.79f,.066f,trim);
            m.Box(x,.64f,3.75f,.52f,.68f,.052f,timber);
            m.Round(x+.19f,.71f,3.7f,.034f,.034f,.036f,0xdfb265);
        }
        for(int j=0;j<3;j++) m.Box(cupboard,1.09f+j*.45f,4.18f,2.14f,.062f,.84f,trim);
        for(int s=-1;s<=1;s+=2) m.Box(cupboard+s*.97f,1.56f,4.19f,.084f,.9f,.72f,timber);
        for(int i=0;i<5;i++)
        {
            m.Round(cupboard-.45f,1.15f+i*.052f,4.1f,.185f,.033f,.185f,0xe4daca,1.25f);
            m.Round(cupboard+(i-2)*.35f,1.7f,4.08f,.089f,.13f,.089f,i%2==0?0x77908b:0xdbb07b,1.18f);
        }
        m.Round(cupboard+.41f,1.24f,4.15f,.23f,.16f,.23f,0x435050);
        m.Round(cupboard+.41f,1.37f,4.15f,.24f,.04f,.24f,0x858578);
        m.Round(cupboard+.41f,1.42f,4.15f,.057f,.036f,.057f,0x302620);
        if(dining)
        {
            m.Box(0,2.92f,1,.023f,.56f,.023f,0x332c20);
            m.Round(0,2.58f,1,.383f,.14f,.383f,0xbd7737,.46f,16,50);
            for(int i=0;i<5;i++) m.Round(0,2.44f+i*.057f,1,.39f-i*.041f,.011f,.39f-i*.041f,0x714328,1,16);
            m.Round(0,2.388f,1,.115f,.12f,.115f,0xffeaac,-1,12,255);
            // Capiz frame at the front window. Keep the doorway clear.
            for(int j=-4;j<=4;j++) m.Box(2.52f+j*.391f,1.88f,-2.665f,.046f,1.55f,.05f,timber);
            foreach(float y in new[]{1.15f,1.9f,2.61f}) m.Box(2.52f,y,-2.66f,3.31f,.06f,.07f,timber);
            m.Box(-.52f,1.87f,-2.65f,1.33f,1.13f,.05f,timber);
            m.Box(-.52f,1.87f,-2.61f,1.23f,1.03f,.05f,0xaa8056);
            for(int i=0;i<5;i++)
            {
                var q=Quaternion.Euler(0,0,8*Mathf.Sin(i*3.7f));
                var point=new Vector3(-.88f+i%3*.36f,2.09f-i/3*.42f,-2.56f);
                m.Box(point,new Vector3(.294f,.35f,.014f),q,0xf6dcac);
                m.Box(point+Vector3.forward*.012f,new Vector3(.24f,.23f,.015f),q,i%2==0?0x526364:0x796442);
                m.Round(point.x,point.y+.14f,-2.53f,.024f,.024f,.017f,0x81352a);
            }
        }
        else Bedroom(m);
        var root=m.Build(transform,dining?"Bebe • silid-kainan":"Santor • silid-tulugan",origin,wardrobe.Paint);
        Solid(root,new Vector3(cupboard,1.03f,4.16f),new Vector3(2,1.78f,.8f));
        if (!dining) Solid(root,new Vector3(-.34f,.59f,2),new Vector3(.75f,.84f,.77f));
    }

    static void Bedroom(TulayDetailMesh m)
    {
        const int wood=0x75442c, cream=0xe9cd93;
        for(int i=-6;i<=6;i++) m.Box(-2+i*.17f,1.18f,2.57f,.143f,.74f,.13f,wood);
        m.Box(-2,1.54f,2.57f,2.36f,.095f,.16f,0xb27445);
        for(int s=-1;s<=1;s+=2)
        {
            m.Box(-2+s*1.13f,.89f,2.57f,.135f,1.5f,.16f,wood);
            m.Round(-2+s*1.13f,1.66f,2.57f,.109f,.12f,.109f,0xad7345);
            m.Round(-2+s*.42f,1.038f,2.115f,.514f,.155f,.35f,cream,-1,10,0,s*6);
            m.Box(-2+s*1.105f,.722f,.29f,.045f,.465f,1.63f,0x963e33);
        }
        // A woven blanket below the note on the mattress, and a banig at the foot.
        m.Box(-2,.95f,.305f,2.24f,.052f,1.66f,0x973e31);
        m.Box(-2,.72f,-.525f,2.24f,.493f,.04f,0x93392e);
        m.Box(-2,.171f,-1.376f,3.48f,.017f,1.27f,0xb2864e);
        for(int k=-8;k<=8;k++)
        {
            int color=k%3==0?cream:0xc26a39;
            float x=-2+k*.122f;
            m.Box(x,.979f,.305f,k%3==0?.041f:.013f,.008f,1.66f,color);
            m.Box(x,.719f,-.55f,.027f,.47f,.009f,color);
            m.Box(-2+k*.2f,.183f,-1.375f,.13f,.008f,1.26f,k%2==0?0x936635:0xcd9f5b);
        }
        for(int i=0;i<2;i++)
        {
            m.Box(-2,.988f,.881f+i*.124f,2.25f,.016f,.034f,cream);
            m.Box(-2,.19f,-1.84f+i*.94f,3.48f,.01f,.078f,0x74342b);
        }
        m.Box(-.34f,.577f,2,.75f,.83f,.76f,wood);
        m.Box(-.34f,1,2,.85f,.062f,.85f,0xb2784e);
        for(int i=0;i<3;i++)
        {
            m.Box(-.34f,.34f+i*.237f,1.6f,.65f,.209f,.055f,0x99643f);
            m.Round(-.34f,.34f+i*.237f,1.55f,.039f,.034f,.041f,0xd4a65a);
        }
        m.Round(-.34f,1.093f,2,.139f,.064f,.139f,0x63442c);
        m.Round(-.34f,1.229f,2,.034f,.133f,.034f,0xb89148,1);
        m.Round(-.34f,1.44f,2,.24f,.17f,.24f,0xffbd63,.62f,12,0);
        m.Round(-.34f,1.28f,2,.245f,.019f,.245f,0xffe9aa,1,12,0);
    }
}
