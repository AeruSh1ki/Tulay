using UnityEngine;

public partial class TulayGame
{
    static readonly string[] LoopNames={"river","crickets","roosters","tricycles","room-tone","wind"};
    AudioSource[] areaLoops;
    bool areaSound;

    partial void DrawAmbienceOption()
    {
        areaSound=OptionButton(315,"Tunog ng paligid","Ambience",areaSound);
    }

    void UpdateAreaLoops()
    {
        if(!areaSound)
        {
            if(areaLoops!=null)
            {
                foreach(var source in areaLoops) if(source) Destroy(source.gameObject);
                areaLoops=null;
            }
            return;
        }
        if(areaLoops==null)
        {
            areaLoops=new AudioSource[LoopNames.Length];
            for(int i=0;i<LoopNames.Length;i++)
            {
                var clip=Resources.Load<AudioClip>("Ambience/"+LoopNames[i]);
                if(!clip) continue;
                var source=new GameObject("Ambience "+LoopNames[i]).AddComponent<AudioSource>();
                source.transform.SetParent(transform,false);
                source.playOnAwake=false;
                source.clip=clip;
                source.loop=true;
                source.spatialBlend=1;
                source.rolloffMode=AudioRolloffMode.Linear;
                source.minDistance=4;
                source.maxDistance=i==4?16:45;
                areaLoops[i]=source;
            }
        }
        for(int i=0;i<areaLoops.Length;i++)
        {
            var source=areaLoops[i];
            if(!source) continue;
            bool play=(stage!=Stage.Title || chapterTwo) && !chapterTwoEnded && !thirdEnded &&
                stage!=Stage.End && (room==Interior.Outside ? i!=4 : i==4) &&
                (i!=1 || night) && (i!=2 || !night);
            if(!play) { if(source.isPlaying) source.Stop(); continue; }
            source.transform.position=i switch
            {
                0 => new Vector3(player.transform.position.x,1,42*BankScale),
                1 => Yard,
                2 => BebePorch,
                3 => TulayWorld.MapPosition(new Vector3(58,4,32)),
                4 => RoomOrigin+Vector3.up*2,
                _ => BankLanding
            };
            source.volume=.24f*effectsVolume;
            if(!AudioListener.pause && source.gameObject.activeInHierarchy && !source.isPlaying) source.Play();
        }
    }
}
