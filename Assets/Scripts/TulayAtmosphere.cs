using UnityEngine;

public partial class TulayGame
{
    Light flashlight;
    AudioSource riverAudio, distantAudio;
    AudioClip riverClip, knockClip;
    bool flashlightOn;
    float nextUnease;
    readonly System.Random atmosphereRandom=new System.Random(721);

    void SetupAtmosphere()
    {
        var lamp=new GameObject("Mark's flashlight");
        lamp.transform.SetParent(view,false);
        lamp.transform.localPosition=new Vector3(.10f,-.08f,.06f);
        flashlight=lamp.AddComponent<Light>();
        flashlight.type=LightType.Spot;
        flashlight.spotAngle=55;flashlight.innerSpotAngle=27;
        flashlight.range=17;flashlight.intensity=2.4f;
        flashlight.color=new Color(1,.87f,.66f);
        flashlight.renderMode=LightRenderMode.ForcePixel;
        flashlight.enabled=false;
        riverClip=AtmosphereClip(false);
        BuildCulvert();
        knockClip=AtmosphereClip(true);
        var river=new GameObject("River sound");
        river.transform.position=TulayWorld.MapPosition(new Vector3(48,0,42));
        riverAudio=river.AddComponent<AudioSource>();
        riverAudio.clip=riverClip;riverAudio.loop=true;riverAudio.spatialBlend=1;
        riverAudio.minDistance=4;riverAudio.maxDistance=48;riverAudio.volume=0;
        riverAudio.Play();
        var distant=new GameObject("Distant wooden sounds");
        distantAudio=distant.AddComponent<AudioSource>();
        distantAudio.spatialBlend=1;distantAudio.minDistance=2;
        distantAudio.maxDistance=32;
    }
    AudioClip AtmosphereClip(bool knock)
    {
        const int rate=22050;
        int count=(int)(rate*(knock?1.15f:3f));
        var data=new float[count];float low=0;
        var onsets=new[]{0f,.32f,.73f};
        for(int i=0;i<count;i++)
        {
            float t=(float)i/rate;
            float noise=(float)atmosphereRandom.NextDouble()*2-1;
            low=low*.94f+noise*.06f;
            if(knock)
            {
                float sample=0;
                foreach(float onset in onsets)
                {
                    float d=t-onset;
                    if(d<0) continue;
                    sample+=Mathf.Exp(-d*30)*(.28f*Mathf.Sin(d*2*Mathf.PI*113)+low*.4f);
                }
                data[i]=sample;
            }
            else
            {
                float edge=Mathf.Min(1,Mathf.Min(t,3-t)*15);
                data[i]=(low*.8f+noise*.035f)*edge;
            }
        }
        var clip=AudioClip.Create(knock?"Distant knocks":"River water",count,1,rate,false);
        clip.SetData(data,0);return clip;
    }
    void UpdateAtmosphere()
    {
        if(night && Input.GetKeyDown(KeyCode.F))
        {
            flashlightOn=!flashlightOn;Cue();ApplyLightingProfile();
        }
        if(!night || paused || cinematic || talking) return;
        if(nextUnease==0) nextUnease=Time.time+20;
        if(Time.time<nextUnease) return;
        var towardBridge=TulayWorld.MapPosition(new Vector3(58,0,49))-player.transform.position;
        towardBridge.y=0;
        if(towardBridge.sqrMagnitude<.01f) towardBridge=Vector3.forward;
        distantAudio.transform.position=player.transform.position+towardBridge.normalized*16+Vector3.up;
        distantAudio.PlayOneShot(knockClip);
        nextUnease=Time.time+35+(float)atmosphereRandom.NextDouble()*25;
    }
    void LateUpdate()
    {
        if (cinematic || talking)
        {
            if (rain && rain.isPlaying) rain.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            ClearHaunting();
        }
        // Gameplay advances neighbors before interaction tests. During exterior
        // shots keep background movement alive while the speaker holds position.
        if(cinematic && (arriving || conversationPartner || stage==Stage.Bridge || stage==Stage.Johann))
            MoveNeighbors();
        UpdateScore();
        if(areaSound || areaLoops!=null) UpdateAreaLoops();
        UpdateDrainage();
        if(!interiorScene.IsValid()) UpdateTraffic();
        if(stage==Stage.Dream) Drift();
        if(flashlight!=null)
            flashlight.enabled=flashlightOn && night && !paused && !cinematic && !talking &&
                (chapterTwo || (stage!=Stage.Title && stage!=Stage.End));
    }
    void OnDestroy()
    {
        if(runoff) Destroy(runoff);
        if (rainMaterial) Destroy(rainMaterial);
        Shader.SetGlobalFloat("_TulayRain",0);
        DisposeInventory();
        DisposeShip();
        if(strangerSkin!=null) Destroy(strangerSkin);
        wardrobe?.Dispose();
        if(foliageGrain!=null) Destroy(foliageGrain);
        if(highlands) Destroy(highlands);
        if(shopInk) Destroy(shopInk);
        if(canopy!=null) Destroy(canopy);
        if(treeBark!=null) Destroy(treeBark);
        if(windowGlass!=null) Destroy(windowGlass);
        Time.timeScale=1;AudioListener.pause=false;
        if(stepClip!=null) Destroy(stepClip);
        if(cueClip!=null) Destroy(cueClip);
        if(ambience!=null && ambience.clip!=null) Destroy(ambience.clip);
        if(runtimeSky!=null) Destroy(runtimeSky);
        ReleaseGrade();
        if(vignette!=null) Destroy(vignette);
        if(serif!=null) Destroy(serif);
        if(arrow!=null) Destroy(arrow);
        if(riverClip!=null) Destroy(riverClip);
        if(knockClip!=null) Destroy(knockClip);
        if(riverAudio!=null) Destroy(riverAudio.gameObject);
        if(distantAudio!=null) Destroy(distantAudio.gameObject);
    }
}
