using UnityEngine;

public partial class TulayGame
{
    static readonly Vector3 ShipAnchor=new(300,0,47);
    static readonly Vector3 ShipFocus=ShipAnchor+new Vector3(-1.97f,7.11f,0);
    static readonly Vector3 ShipStart=ShipAnchor+new Vector3(-4.52f,1.72f,-30.1f);
    static readonly Vector3 ShipEnd=ShipAnchor+new Vector3(.38f,1.27f,-27.83f);
    // Preserve the full width of the ship on narrower displays.
    float ShipLens => 2*Mathf.Rad2Deg*Mathf.Atan(Mathf.Tan(42.7f*Mathf.Deg2Rad*.5f)*
        Mathf.Max(1,(16f/9f)/cam.aspect));
    Material shipSurface,shipFabric,lampHaze,river;
    RenderTexture reflection;
    GameObject water,landing;

    void BuildGoldenBoat()
    {
        shipSurface=new Material(Resources.Load<Shader>("TulayVessel"));
        shipFabric=new Material(shipSurface);
        shipFabric.EnableKeyword("CANVAS");
        lampHaze=new Material(Resources.Load<Shader>("TulayLantern"));
        boat=new TulayGoldenShip().Build(transform,ShipAnchor,shipSurface,shipFabric,lampHaze).gameObject;
        landing=BuildLanding();
        river=new Material(Resources.Load<Shader>("TulayRiver"));
        river.SetVector("_Ship",ShipAnchor);
        water=world.Shape(PrimitiveType.Cube,new Vector3(300,-.25f,89),new Vector3(200,.5f,166),river);
        water.name="Ilog sa panaginip";
        var renderer=water.GetComponent<Renderer>();
        renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows=false;
    }

    GameObject BuildLanding()
    {
        var pier=new TulayDetailMesh();
        int[] boards={0x302628,0x27232b,0x3f342e,0x332b2e,0x292329};
        for(int i=0;i<52;i++)
        {
            float z=i*.279f;
            pier.Box(0,0,z,3.41f+.11f*Mathf.Sin(i*5),.14f,.271f,boards[i%5],.19f*Mathf.Cos(i));
        }
        for(int s=-1;s<=1;s+=2)
        {
            pier.Box(s*1.33f,-.08f,7.15f,.22f,.27f,14.6f,0x211919);
            for(int i=0;i<6;i++)
            {
                var p=new Vector3(s*1.63f,.67f,i*2.83f);
                pier.Round(p.x,.25f,p.z,.107f,.59f,.107f,0x281f20,1,8);
                for(int j=-2;j<=2;j++)
                    pier.Round(p.x,p.y+.037f*j,p.z,.117f,.014f,.117f,0x967044,1,8);
                if(i==5) break;
                Vector3 Rope(float t) => p+new Vector3(0,-.72f*t*(1-t),2.83f*t);
                for(int j=0;j<6;j++)
                    pier.Beam(Rope(j/6f),Rope((j+1)/6f),.032f,0x6a4f39);
            }
        }
        return pier.Build(transform,"Daungan",new Vector3(300,-.028f,5),shipSurface).gameObject;
    }

    void Drift()
    {
        if(boat==null) return;
        float t=Time.time;
        boat.transform.position=ShipAnchor+new Vector3(.162f*TimeSin(.46f),.061f*TimeSin(1.4f),0);
        boat.transform.rotation=Quaternion.Euler(.54f*TimeSin(1.1f),.58f*TimeSin(.57f),.327f*TimeSin(1.3f));
        float TimeSin(float rate) => Mathf.Sin(rate*t);
    }

    // Project one low-resolution view from below the waterline. Only the ripples
    // change each frame, so we never render the world twice during gameplay.
    void ReflectShip()
    {
        // Ripples and lantern streaks also work without a render target.
        river.SetTexture("_Reflection",Texture2D.blackTexture);
        river.SetMatrix("_ReflectionVP",Matrix4x4.identity);
        if(!SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGB32)) return;
        int width=performance.LowPower?256:512;
        reflection=new RenderTexture(width,width/2,16,RenderTextureFormat.ARGB32);
        if(!reflection.Create()) return;
        var mirror=new GameObject("Ship reflection").AddComponent<Camera>();
        mirror.enabled=false;
        mirror.clearFlags=CameraClearFlags.SolidColor;
        mirror.backgroundColor=Color.black;
        mirror.targetTexture=reflection;
        mirror.nearClipPlane=1;
        mirror.farClipPlane=45;
        mirror.fieldOfView=36;
        mirror.transform.position=ShipAnchor+new Vector3(-2.9f,-1.63f,-28);
        mirror.transform.LookAt(ShipFocus);
        var renderers=boat.GetComponentsInChildren<Renderer>();
        // The ship is the only geometry in the reflection.
        int layer=LayerMask.NameToLayer("Ignore Raycast");
        try
        {
            foreach(var part in renderers) part.gameObject.layer=layer;
            mirror.cullingMask=1<<layer;
            mirror.Render();
            river.SetMatrix("_ReflectionVP",mirror.projectionMatrix*mirror.worldToCameraMatrix);
            river.SetTexture("_Reflection",reflection);
        }
        finally
        {
            foreach(var part in renderers) part.gameObject.layer=0;
            mirror.targetTexture=null;
            Destroy(mirror.gameObject);
        }
    }

    void DisposeShip()
    {
        if(reflection!=null) { reflection.Release(); Destroy(reflection); }
        if(river!=null) Destroy(river);
        if(shipSurface!=null) Destroy(shipSurface);
        if(shipFabric!=null) Destroy(shipFabric);
        if(lampHaze!=null) Destroy(lampHaze);
        if(boat!=null) Destroy(boat);
        if(water!=null) Destroy(water);
        if(landing!=null) Destroy(landing);
    }
}
