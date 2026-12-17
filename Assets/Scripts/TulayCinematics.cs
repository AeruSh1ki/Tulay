using UnityEngine;
using System.Collections;

public partial class TulayGame
{
    static bool AdvancePressed() => Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space)
        || Input.GetMouseButtonDown(0);

    void Frame(Vector3 position,Vector3 focus,float fov)
    {
        view.position=position;
        view.rotation=Quaternion.LookRotation(focus-position);
        cam.fieldOfView=fov;
    }

    IEnumerator Dolly(Vector3 from,Vector3 to,Vector3 focus,float fov,float duration)
    {
        for(float t=0;t<duration;t+=Time.deltaTime)
        {
            float s=Mathf.SmoothStep(0,1,t/duration);
            Frame(Vector3.Lerp(from,to,s),focus,fov);
            yield return null;
        }
        Frame(to,focus,fov);
    }

    IEnumerator SpokenLine(string name,string text)
    {
        speaker=name; dialogue=text;
        TulayGaze actor=null;
        if(name=="Mark" && markActor.activeSelf) actor=markActor.GetComponent<TulayGaze>();
        foreach(var person in conversations.Values)
            if(person.Display==name) {actor=person.Actor;break;}
        if (stage==Stage.Visit && name=="Lolo Santor") actor=hosts[0].GetComponent<TulayGaze>();
        if (stage==Stage.Visit && name=="Lola Puring") actor=hosts[1].GetComponent<TulayGaze>();
        if(actor!=null) actor.Speaking=true;
        Cue();
        yield return null;
        while(!AdvancePressed()) yield return null;
        if(actor!=null) actor.Speaking=false;
        dialogue="";
    }

    IEnumerator DinnerScene()
    {
        cinematic=true; Lock(true);
        yield return Fade(1,.35f);
        CloseChapterInterior();
        var p=Bebe;
        var focus=p+new Vector3(0,1.11f,1);
        var start=p+new Vector3(-3.69f,2.11f,-.89f);
        Frame(start,focus,50);
        yield return Fade(0,.56f);
        yield return Dolly(start,p+new Vector3(-3.36f,1.92f,-.37f),focus,50,1.32f);

        // Stay on the table side of the bench to see both grandparents' faces.
        Frame(p+new Vector3(-.84f,1.42f,1.15f),p+new Vector3(-.61f,1.25f,0),36);
        yield return SpokenLine(mealNames[0],mealLines[0]);
        Frame(p+new Vector3(-1.27f,1.47f,1.17f),p+new Vector3(-1.39f,1.32f,0),36);
        yield return SpokenLine(mealNames[1],mealLines[1]);

        Frame(p+new Vector3(2.39f,1.66f,1.32f),p+new Vector3(3.12f,1.49f,2.52f),38);
        yield return SpokenLine(mealNames[2],mealLines[2]);
        Frame(p+new Vector3(-1.12f,1.6f,.68f),p+new Vector3(.65f,1.09f,1.39f),50);
        yield return SpokenLine(mealNames[3],mealLines[3]);
        yield return Fade(1,.7f);
        stage=Stage.Johann;
        Theme(Sound.Bulong);
        SetNight();
        PlaceByJohann();
        SaveCheckpoint(CheckpointId.Johann); RefreshItems();
        yield return Fade(0,.8f);
        cinematic=false;
    }

    void PlaceByJohann()
    {
        cam.fieldOfView=68;
        Place(Johann+new Vector3(-2.48f,.2f,-1.78f),54);
    }

    IEnumerator JohannScene()
    {
        cinematic=true; Lock(true);
        yield return Fade(1,.19f);
        var mark=Johann+new Vector3(-.57f,0,-1.56f);
        markActor.transform.SetPositionAndRotation(mark,Quaternion.LookRotation(Johann-mark));
        markActor.SetActive(true);
        var focus=Johann+Vector3.up*1.402f;
        var start=Johann+new Vector3(.14f,1.61f,-1.52f);
        Frame(start,focus,40);
        yield return Fade(0,.32f);
        yield return Dolly(start,Johann+new Vector3(-.12f,1.55f,-1.29f),focus,40,.65f);
        yield return SpokenLine(talkNames[0],talkLines[0]);

        Frame(mark+new Vector3(.97f,1.61f,1.28f),mark+Vector3.up*1.49f,34);
        yield return SpokenLine(talkNames[1],Owns(3) ?
            "Sina Atan at Nine? Nakita ko nga 'yung litrato naming tatlo sa may tulay. Bakit?" : talkLines[1]);
        Frame(Johann+new Vector3(-.28f,1.56f,-1.14f),Johann+Vector3.up*1.435f,30);
        Theme(Sound.Anino,.74f);
        yield return SpokenLine(talkNames[2],talkLines[2]);
        Frame(mark+new Vector3(.67f,1.57f,1.14f),mark+Vector3.up*1.55f,29);
        yield return SpokenLine(talkNames[3],talkLines[3]);
        yield return BridgeShot();
    }

    IEnumerator BridgeShot()
    {
        stage=Stage.Bridge;
        FilmCue(Sound.Tingin);
        var bridge=TulayWorld.MapPosition(new Vector3(58,DeckY+1.04f,49));
        var mark=markActor.transform;
        var turn=mark.rotation;
        var toward=Quaternion.LookRotation(Vector3.ProjectOnPlane(bridge-mark.position,Vector3.up));
        for(float t=0;t<.72f;t+=Time.deltaTime)
        {
            mark.rotation=Quaternion.Slerp(turn,toward,Mathf.SmoothStep(0,1,t/.72f));
            yield return null;
        }
        var field=Bebe+new Vector3(16,2.1f,-2);
        Frame(field,bridge,16);
        yield return new WaitForSeconds(1.25f);
        yield return Dolly(new Vector3(63,3.1f,51),new Vector3(65,2.7f,52),bridge,34,2.3f);

        // Cut back down the sight line. For a moment the bridge is watching them.
        if(knockClip!=null) effects.PlayOneShot(knockClip,.58f);
        yield return Dolly(new Vector3(97.1f,DeckY+2.44f,59),new Vector3(97.05f,DeckY+2.24f,58),
            Johann+new Vector3(-1,1.33f,0),7.2f,2.25f);
        yield return Fade(1,.65f);
        markActor.SetActive(false);
        cam.fieldOfView=68;
        Place(Grandparents+HomeResumeOffset,0);
        stage=Stage.Home;
        nightTrailStep=0;
        RefreshNightTrail();
        SaveCheckpoint(CheckpointId.Home); RefreshItems();
        Theme(Sound.Anino,2.15f);
        yield return Fade(0,1);
        cinematic=false; Lock(true);
    }
}
