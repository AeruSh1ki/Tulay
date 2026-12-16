using UnityEngine;

public partial class TulayGame
{
    float villageHour = 15;
    float rainAmount, weatherTimer = 30, nextHaunting = 6, hauntingTime;
    bool showers;
    ParticleSystem rain;
    Material rainMaterial;
    Transform apparition;
    Light riverGlow;
    int haunting;
    readonly System.Random weatherRandom = new System.Random();

    void SetDark(bool dark)
    {
        if (night == dark) return;
        night = dark;
        UpdatePalayCover();
        foreach (var lamp in streetLights) lamp.enabled = night;
        villageLife.SetNight(night);
        if (!night) flashlightOn = false;
    }

    void UpdateVillageClock()
    {
        // Free exploration cycles until the meal advances the story to the night of the crossing.
        if (stage == Stage.Visit || stage == Stage.Meal) villageHour = Mathf.Repeat(villageHour + Time.deltaTime / 24,24);
        float daylight = Mathf.Clamp01(Mathf.Min(villageHour-5,19-villageHour)/2);
        float dusk = 1 - Mathf.Abs(2*daylight-1);
        Shader.SetGlobalFloat("_TulayDusk",dusk);
        SetDark(daylight < .35f);
        weatherTimer -= Time.deltaTime;
        if (weatherTimer <= 0)
        {
            showers = !showers;
            weatherTimer = showers ? weatherRandom.Next(24,52) : weatherRandom.Next(48,105);
        }
        rainAmount = Mathf.MoveTowards(rainAmount,showers ? 1 : 0,Time.deltaTime*.17f);
        UpdatePalayCover();
        Shader.SetGlobalFloat("_TulayNight",1-daylight);
        Shader.SetGlobalFloat("_TulayRain",rainAmount);
        sun.color = Color.Lerp(new Color(.58f,.69f,1),new Color(1,.87f,.66f),daylight);
        sun.color = Color.Lerp(sun.color,new Color(1,.48f,.24f),dusk);
        sun.intensity = Mathf.Lerp(.24f,1.15f,daylight)*(1-.42f*rainAmount);
        float arc = Mathf.Clamp01((villageHour-5)/14);
        sun.transform.rotation = Quaternion.Euler(Mathf.Lerp(48,10+65*Mathf.Sin(arc*Mathf.PI),daylight),
            Mathf.Lerp(-45,Mathf.Lerp(-80,100,arc),daylight),0);
        RenderSettings.ambientLight = Color.Lerp(new Color(.16f,.24f,.29f),new Color(.59f,.53f,.47f),daylight);
        RenderSettings.fogColor = Color.Lerp(new Color(.13f,.19f,.23f),Color.Lerp(new Color(.63f,.72f,.76f),new Color(.72f,.57f,.41f),dusk),daylight);
        RenderSettings.fogDensity = Mathf.Lerp(.008f,.0052f,daylight) + rainAmount*.013f;
        UpdateRain();
        UpdateHaunting();
    }

    void UpdateRain()
    {
        if (rainAmount <= 0 && !rain) return;
        if (!rain)
        {
            rain = new GameObject("Ulan").AddComponent<ParticleSystem>();
            rain.transform.SetParent(transform,false);
            rain.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = rain.main;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = .7f;
            main.startSpeed = 0;
            main.startSize = .023f;
            main.startColor = new Color(.73f,.83f,.88f,.45f);
            main.maxParticles = 1400;
            var shape = rain.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(14,.1f,14);
            var velocity = rain.velocityOverLifetime;
            velocity.enabled = true;
            velocity.y = -14;
            velocity.x = 1.2f;
            var renderer = rain.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.velocityScale = .018f;
            rainMaterial = new Material(Shader.Find("Sprites/Default"));
            renderer.sharedMaterial = rainMaterial;
        }
        rain.transform.position = view.position + Vector3.up*6;
        var emission = rain.emission;
        emission.rateOverTime = rainAmount*(performance.LowPower ? 650 : 1650);
        bool covered = false;
        foreach (Transform house in world.transform.Find("Purok homes"))
        {
            if (!house.gameObject.activeSelf || !house.name.Contains(" house")) continue;
            Vector3 p = house.InverseTransformPoint(view.position);
            bool family = house.name.EndsWith(" house");
            if (Mathf.Abs(p.x)<(family?5:3.1f) && Mathf.Abs(p.z)<(family?5:3.8f))
            {
                covered = true;
                break;
            }
        }
        if (covered || rainAmount <= 0)
        {
            if (rain.isPlaying) rain.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        }
        else if (!rain.isPlaying) rain.Play();
    }

    void UpdateHaunting()
    {
        Vector3 center = TulayWorld.MapPosition(new Vector3(58,DeckY,49));
        Vector3 offset = player.transform.position - center;
        if (!night || Mathf.Abs(offset.x)>31 || Mathf.Abs(offset.z)>45)
        {
            ClearHaunting();
            return;
        }
        if (hauntingTime > 0)
        {
            hauntingTime -= Time.deltaTime;
            if (hauntingTime <= 0) ClearHaunting();
            else if (haunting == 1) riverGlow.intensity = 3 + Mathf.Sin(hauntingTime*4);
            else if (haunting == 2) apparition.position += Vector3.right*Time.deltaTime*.45f;
            return;
        }
        nextHaunting -= Time.deltaTime;
        if (nextHaunting > 0) return;
        nextHaunting = weatherRandom.Next(19,40);
        hauntingTime = 4;
        haunting = weatherRandom.Next(3);
        Vector3 spot = center + Vector3.forward*(offset.z < 0 ? -12 : 12);
        distantAudio.transform.position = spot;
        distantAudio.PlayOneShot(knockClip);
        if (haunting == 1)
        {
            if (!riverGlow)
            {
                riverGlow = new GameObject("Gintong liwanag").AddComponent<Light>();
                riverGlow.transform.SetParent(transform,false);
                riverGlow.color = new Color(1,.52f,.1f);
                riverGlow.range = 12;
            }
            riverGlow.transform.position = spot + Vector3.up;
            riverGlow.enabled = true;
        }
        if (haunting == 2)
        {
            if (!apparition)
            {
                var ghost = new TulayDetailMesh();
                ghost.Round(0,.74f,0,.36f,.74f,.19f,0x171918,.48f);
                ghost.Round(0,1.61f,0,.15f,.21f,.16f,0x131515);
                foreach (int side in new[]{-1,1})
                    ghost.Round(side*.052f,1.64f,.15f,.014f,.012f,.015f,0xffcd74,-1,6,235);
                apparition = ghost.Build(transform,"Anino sa tulay",spot,wardrobe.Paint);
            }
            apparition.position = spot;
            apparition.rotation = Quaternion.Euler(0,offset.z < 0 ? 180 : 0,0);
            apparition.gameObject.SetActive(true);
        }
    }

    void ClearHaunting()
    {
        hauntingTime = 0;
        if (riverGlow) riverGlow.enabled = false;
        if (apparition) apparition.gameObject.SetActive(false);
    }
}
