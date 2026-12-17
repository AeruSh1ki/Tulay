using UnityEngine;

public partial class TulayGame
{
    const string WarningText="May mga tema ng pagkawala ng mga bata, katatakutan, at pagkislap ng ilaw sa larong ito.";
    const string PrefRoot="Tulay.Options.";
    bool optionsOpen, warningAccepted, reduceMotion, reduceFlash;
    int subtitleSize;
    float displayedFade;
    partial void DrawVisualOption();
    partial void DrawCharacterOption();
    partial void DrawAmbienceOption();

    void LoadOptions()
    {
        warningAccepted=PlayerPrefs.GetInt(PrefRoot+"Warning")==1;
        subtitleSize=Mathf.Clamp(PlayerPrefs.GetInt(PrefRoot+"Size",1),0,2);
        areaSound=Option("Ambience");
        reduceMotion=Option("Motion");
        reduceFlash=Option("Flash");
    }

    static bool Option(string id) => PlayerPrefs.GetInt(PrefRoot+id,0)==1;
    static void Remember(string id,int value)
    {
        PlayerPrefs.SetInt(PrefRoot+id,value);
        PlayerPrefs.Save();
    }
    bool OptionButton(int y,string label,string key,bool value)
    {
        if(!ActionButton(y,label+(value?"   ON":"   OFF"),false,350,580)) return value;
        Remember(key,value?0:1);
        return !value;
    }

    void DrawOptions()
    {
        Panel(canvas,Color.black);
        if(!warningAccepted)
        {
            ChapterLabel(198,"BABALA");
            GUI.Label(new Rect(260,270,760,140),WarningText,bodyStyle);
            if(ActionButton(438,"Magpatuloy",true))
            {
                warningAccepted=true;
                Remember("Warning",1);
            }
            return;
        }
        ChapterLabel(65,"MGA SETTING");
        string size=subtitleSize==0?"Small":subtitleSize==1?"Normal":"Large";
        if(ActionButton(135,"Subtitle   /   "+size))
        {
            subtitleSize=(subtitleSize+1)%3;
            Remember("Size",subtitleSize);
        }
        reduceMotion=OptionButton(195,"Reduce camera sway","Motion",reduceMotion);
        reduceFlash=OptionButton(255,"Reduce flashing","Flash",reduceFlash);
        DrawAmbienceOption();
        DrawVisualOption();
        DrawCharacterOption();
        if(ActionButton(555,"Bumalik")) optionsOpen=false;
    }

    void DrawOptionLink()
    {
        if(ActionButton(52,"Mga setting  +",false,1010,220)) optionsOpen=true;
    }
}
