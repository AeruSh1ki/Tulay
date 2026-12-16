using UnityEngine;

public partial class TulayGame
{
    const string CheckpointKey="Tulay.Chapter1.Checkpoint";
    int Checkpoint => Mathf.Clamp(PlayerPrefs.GetInt(CheckpointKey,0),0,3);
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
        int checkpoint=resume?Checkpoint:1;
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
        else stage=Stage.Meal;
        Theme(stage==Stage.Home ? Sound.Anino : stage==Stage.Johann ? Sound.Bulong : Sound.PagUwi);
        LoadInventory(resume);
        SaveCheckpoint(Mathf.Max(1,checkpoint));
        Lock(true);
    }
}
