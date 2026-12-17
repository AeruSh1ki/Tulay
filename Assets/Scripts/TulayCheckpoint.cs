using UnityEngine;

public partial class TulayGame
{
    const string LegacyCheckpointKey="Tulay.Chapter1.Checkpoint";
    const string LegacyTrailKey="Tulay.Chapter1.NightTrail";
    static readonly Vector3 HomeResumeOffset=new Vector3(.49f,.2f,-7);
    static readonly Vector3 InvitationOffset=new Vector3(0,.2f,-4);
    SaveSystem saves;
    Progress savedProgress;
    SaveState savedState;
    int photoMask, thirdCheckpoint;
    bool chapterThreeCompleted;
    bool HasCheckpoint => savedProgress.Checkpoint!=CheckpointId.Cleared;

    void InitializeSaves()
    {
        saves=new SaveSystem(Application.persistentDataPath,nightTrail.Length,Debug.LogWarning);
        savedState=saves.LoadState(ReadLegacyProgress, ReadLegacyInventoryState);
        savedProgress=savedState.Progress;
        chapterTwoUnlocked=savedState.ChapterTwoUnlocked;
        photoMask=savedState.PhotoMask;
        thirdCheckpoint=savedState.ThirdCheckpoint;
        chapterThreeCompleted=savedState.ChapterThreeCompleted;
        chapterTwoCompleted=savedState.ChapterTwoCompleted;
    }

    Progress ReadLegacyProgress()
    {
        int checkpoint=Mathf.Clamp(PlayerPrefs.GetInt(LegacyCheckpointKey,0),0,(int)CheckpointId.Invited);
        int clue=Mathf.Clamp(PlayerPrefs.GetInt(LegacyTrailKey,0),0,nightTrail.Length);
        return new Progress((CheckpointId)checkpoint,clue);
    }

    (int inventoryMask, bool chapterTwoUnlocked) ReadLegacyInventoryState() =>
        (PlayerPrefs.GetInt("Tulay.Chapter1.Items", InventorySystem.InitialItems),
         PlayerPrefs.GetInt("Tulay.Chapter2.Unlocked",0)==1);

    void PersistState()
    {
        var state=new SaveState(savedProgress,itemMask,chapterTwoUnlocked,chapterTwoCompleted,photoMask,thirdCheckpoint,chapterThreeCompleted);
        if(saves.TrySave(state)) savedState=state;
    }

    void SaveNightTrail() => SaveCheckpoint(CheckpointId.Home);

    bool confirmNew;
    float checkpointNoticeUntil;
    void SetPaused(bool value)
    {
        paused=value;
        Time.timeScale=value?0:1;
        AudioListener.pause=value;
        if(!value) { showSettings=false;PlayerPrefs.Save(); }
        Lock(!value);
    }

    void SaveCheckpoint(CheckpointId value)
    {
        var progress=new Progress(value,nightTrailStep);
        var state=new SaveState(progress,itemMask,chapterTwoUnlocked,chapterTwoCompleted,photoMask,thirdCheckpoint,chapterThreeCompleted);
        if(!saves.TrySave(state))
        {
            checkpointNoticeUntil=0;
            itemNotice="Hindi na-save ang laro";
            itemNoticeUntil=Time.unscaledTime+4;
            return;
        }
        savedProgress=progress;
        savedState=state;
        if(HasCheckpoint) checkpointNoticeUntil=Time.unscaledTime+3;
    }

    void BeginChapter(bool resume)
    {
        confirmNew=false;
        var checkpoint=resume && HasCheckpoint ? savedProgress.Checkpoint : CheckpointId.Arrival;
        if(checkpoint==CheckpointId.Johann)
        {
            stage=Stage.Johann;SetNight();
            PlaceByJohann();
        }
        else if(checkpoint==CheckpointId.Home)
        {
            stage=Stage.Home;SetNight();
            Place(Grandparents+HomeResumeOffset,0);
        }
        else if (checkpoint==CheckpointId.Arrival)
        {
            stage=Stage.Visit;
            Place(arrivalPoint,-90);
        }
        else
        {
            stage=Stage.Meal;
            if (checkpoint==CheckpointId.Invited) Place(Grandparents+InvitationOffset,180);
        }
        nightTrailStep=checkpoint==CheckpointId.Home ? savedProgress.NightTrailStep : 0;
        RefreshNightTrail();
        PrepareWelcome();
        Theme(stage==Stage.Home ? Sound.Anino : stage==Stage.Johann ? Sound.Bulong : Sound.PagUwi);
        LoadInventory(resume);
        if(!resume) SaveCheckpoint(checkpoint);
        Lock(true);
        if (!resume) StartCoroutine(Arrival());
    }
}
