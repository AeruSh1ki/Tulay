using UnityEngine;
using System.Collections;

public partial class TulayGame
{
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
        speaker=name;dialogue=text;Cue();
        yield return null;
        while(!Input.GetKeyDown(KeyCode.E) && !Input.GetKeyDown(KeyCode.Space) &&
              !Input.GetMouseButtonDown(0)) yield return null;
        dialogue="";
    }
    IEnumerator DinnerScene()
    {
        cinematic=true;Lock(false);
        yield return Fade(1,.4f);
        var p=Bebe;
        var focus=p+new Vector3(0,1.18f,1);
        Frame(p+new Vector3(-1.7f,1.6f,-1.65f),focus,56);
        yield return Fade(0,.65f);
        yield return Dolly(p+new Vector3(-1.7f,1.6f,-1.65f),
            p+new Vector3(-1.35f,1.58f,-1.55f),focus,56,.9f);
        yield return SpokenLine(mealNames[0],mealLines[0]);
        yield return SpokenLine(mealNames[1],mealLines[1]);
        yield return Fade(1,.25f);
        Frame(p+new Vector3(1.8f,1.55f,-.85f),p+new Vector3(.2f,1.25f,1.1f),48);
        yield return Fade(0,.35f);
        yield return SpokenLine(mealNames[2],mealLines[2]);
        yield return SpokenLine(mealNames[3],mealLines[3]);
        yield return Fade(1,.7f);
        stage=Stage.Johann;SetNight();
        cam.fieldOfView=68;Place(Bebe+new Vector3(4,.2f,-3),55);
        SaveCheckpoint(2);RefreshItems();
        yield return Fade(0,.8f);
        cinematic=false;Lock(true);
    }
    IEnumerator JohannScene(Conversation person)
    {
        cinematic=true;Lock(false);
        var local=view.localPosition;var rotation=view.localRotation;
        var focus=person.Target.transform.position+Vector3.up*.38f;
        var start=view.position;var end=start+view.right*.18f;
        yield return Dolly(start,end,focus,50,.55f);
        for(int i=0;i<talkLines.Length;i++)
        {
            if(i==2)
            {
                yield return Fade(1,.2f);
                Frame(end,focus,43);
                yield return Fade(0,.25f);
            }
            yield return SpokenLine(talkNames[i],talkLines[i]);
        }
        view.localPosition=local;view.localRotation=rotation;cam.fieldOfView=68;
        yield return BridgeShot();
    }
}
