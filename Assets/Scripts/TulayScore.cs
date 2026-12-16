using System.Collections.Generic;
using UnityEngine;

public partial class TulayGame
{
    // File names in Resources/Score. Long themes stream, short synchronized
    // accents are ready to play when the camera changes.
    enum Sound { Tulay, PagUwi, Bulong, Anino, Tingin, Himbing, Sugod, Hila, Ginto, Gising, Kuliglig }
    readonly Dictionary<Sound,AudioClip> sounds=new();
    AudioSource theme, retiringTheme, sceneMusic, insects, menuSounds;
    float themeGain, retiringGain, themeStart, retiringStart, blendTime, blendDuration, duck=1;
    bool fadeToSilence;
    float musicVolume, effectsVolume, insectGain, windGain=.32f, windTarget=.32f;
    const string MusicKey="Tulay.Music", EffectsKey="Tulay.Effects";

    AudioSource Channel()
    {
        var source=gameObject.AddComponent<AudioSource>();
        source.playOnAwake=false;
        source.spatialBlend=0;
        return source;
    }

    void SetupScore()
    {
        foreach(Sound sound in System.Enum.GetValues(typeof(Sound)))
        {
            var clip=Resources.Load<AudioClip>("Score/"+sound);
            if(clip==null) Debug.LogError("Missing Chapter 1 audio clip "+sound);
            sounds.Add(sound,clip);
        }
        theme=Channel();
        retiringTheme=Channel();
        theme.loop=retiringTheme.loop=true;
        sceneMusic=Channel();
        menuSounds=Channel();
        menuSounds.ignoreListenerPause=true;
        insects=Channel();
        insects.clip=sounds[Sound.Kuliglig];
        insects.loop=true;
        musicVolume=Mathf.Clamp01(PlayerPrefs.GetFloat(MusicKey,.83f));
        effectsVolume=Mathf.Clamp01(PlayerPrefs.GetFloat(EffectsKey,1));
        ApplyMix();
        Theme(Sound.Tulay,.56f);
    }

    void BeginBlend(float seconds,bool stopLoops)
    {
        // Fast dialogue can reach the bridge mid-crossfade. Fade both
        // loops from their current levels when the camera takes over.
        themeStart=themeGain;
        retiringStart=retiringGain;
        fadeToSilence=stopLoops;
        blendTime=0;
        blendDuration=seconds;
    }

    void Theme(Sound sound,float seconds=1.45f)
    {
        if(theme.clip==sounds[sound] && theme.isPlaying) return;
        retiringTheme.Stop();
        (theme,retiringTheme)=(retiringTheme,theme);
        retiringGain=themeGain;
        theme.volume=themeGain=0;
        theme.clip=sounds[sound];
        if(theme.clip!=null) theme.Play();
        BeginBlend(seconds,false);
    }

    void FilmCue(Sound sound,float fadeOut=.6f)
    {
        BeginBlend(fadeOut,true);
        sceneMusic.clip=sounds[sound];
        if(sceneMusic.clip!=null) sceneMusic.Play();
    }

    void Accent(Sound sound)
    {
        if(sounds[sound]!=null) effects.PlayOneShot(sounds[sound]);
    }

    void MenuClick()
    {
        if(menuSounds!=null) menuSounds.PlayOneShot(cueClip,.42f);
    }

    void ApplyMix()
    {
        AudioListener.volume=volume;
        effects.volume=menuSounds.volume=effectsVolume;
        riverAudio.volume=.45f*effectsVolume;
        distantAudio.volume=.55f*effectsVolume;
        ambience.volume=windGain*effectsVolume;
        insects.volume=insectGain*effectsVolume;
        theme.volume=themeGain*musicVolume*duck;
        retiringTheme.volume=retiringGain*musicVolume*duck;
        sceneMusic.volume=musicVolume*duck;
    }

    void UpdateScore()
    {
        if(AudioListener.pause) return;
        float dt=Time.deltaTime;
        bool blending=blendTime<blendDuration;
        if(blending)
        {
            blendTime=Mathf.Min(blendDuration,blendTime+dt);
            float angle=blendTime/blendDuration*Mathf.PI*.5f;
            float tail=Mathf.Max(0,Mathf.Cos(angle));
            themeGain=fadeToSilence ? themeStart*tail : Mathf.Sin(angle);
            retiringGain=retiringStart*tail;
            if(blendTime==blendDuration)
            {
                retiringTheme.Stop();
                if(fadeToSilence) theme.Stop();
            }
        }
        float dialogueTarget=string.IsNullOrEmpty(dialogue)?1:.64f;
        bool outside=stage==Stage.Johann || stage==Stage.Home;
        float chirps=outside?.67f:0;
        if(!blending && duck==dialogueTarget && insectGain==chirps && windGain==windTarget) return;
        duck=Mathf.MoveTowards(duck,dialogueTarget,dt*1.65f);
        if(outside && !insects.isPlaying && insects.clip!=null) insects.Play();
        insectGain=Mathf.MoveTowards(insectGain,chirps,dt*.7f);
        if(!outside && insectGain==0 && insects.isPlaying) insects.Stop();
        windGain=Mathf.MoveTowards(windGain,windTarget,dt*.62f);
        ApplyMix();
    }
}
