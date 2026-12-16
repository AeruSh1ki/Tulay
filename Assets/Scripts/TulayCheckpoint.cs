using UnityEngine;

public partial class TulayGame
{
    const string CheckpointKey="Tulay.Chapter1.Checkpoint";
    int Checkpoint => Mathf.Clamp(PlayerPrefs.GetInt(CheckpointKey,0),0,InvitationSave);
    const string NightTrailKey="Tulay.Chapter1.NightTrail";
    void SaveNightTrail()
    {
        PlayerPrefs.SetInt(NightTrailKey,nightTrailStep);
        PlayerPrefs.Save();
    }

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

    void SaveCheckpoint(int value)
    {
        PlayerPrefs.SetInt(CheckpointKey,value);
        PlayerPrefs.Save();
        if(value>0) checkpointNoticeUntil=Time.unscaledTime+3;
    }
    void BeginChapter(bool resume)
    {
        confirmNew=false;
        int checkpoint=resume?Checkpoint:ArrivalSave;
        if(checkpoint==2)
        {
            stage=Stage.Johann;SetNight();
            PlaceByJohann();
        }
        else if(checkpoint==3)
        {
            stage=Stage.Home;SetNight();
            Place(Grandparents+new Vector3(.49f,.2f,-7),0);
        }
        else if (checkpoint==ArrivalSave)
        {
            stage=Stage.Visit;
            Place(arrivalPoint,-90);
        }
        else
        {
            stage=Stage.Meal;
            if (checkpoint==InvitationSave) Place(Grandparents+new Vector3(0,.2f,-4),180);
        }
        nightTrailStep=checkpoint==3 ? Mathf.Clamp(PlayerPrefs.GetInt(NightTrailKey,0),0,nightTrail.Length) : 0;
        SaveNightTrail();
        RefreshNightTrail();
        PrepareWelcome();
        Theme(stage==Stage.Home ? Sound.Anino : stage==Stage.Johann ? Sound.Bulong : Sound.PagUwi);
        LoadInventory(resume);
        SaveCheckpoint(Mathf.Max(1,checkpoint));
        Lock(true);
        if (!resume) StartCoroutine(Arrival());
    }
}
