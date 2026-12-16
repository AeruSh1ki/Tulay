using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public partial class TulayGame
{
    sealed class Conversation
    {
        public string Id,Display;
        public BoxCollider Target;
    }
    readonly Dictionary<Collider,Conversation> conversations=new Dictionary<Collider,Conversation>();

    void RegisterConversation(string id,Vector3 focus,BoxCollider target=null)
    {
        if(target==null) target=InteractionTarget(id,focus,new Vector3(.62f,.62f,.62f));
        string display=id.Replace("_"," ");
        if(id=="Bebe" || id=="Netnet") display="Auntie "+id;
        conversations[target]=new Conversation {Id=id,Display=display,Target=target};
    }
    void SpawnNeighbors()
    {
        var court=TulayWorld.MapPosition(TulayWorld.CourtCenter);
        var places=new[]{court+new Vector3(-5,.15f,-2),court+new Vector3(5,.15f,1)};
        string[] models={"Netnet","Sho"}, names={"Nena","Mang Isko"};
        for(int i=0;i<places.Length;i++)
        {
            TulayCharacters.Spawn(models[i],places[i],Quaternion.Euler(0,i==0?85:-85,0));
            RegisterConversation(names[i],places[i]+Vector3.up*1.55f);
        }
    }
    Conversation FindConversation()
    {
        if(stage!=Stage.Meal && stage!=Stage.Johann && stage!=Stage.Home) return null;
        int count=Physics.RaycastNonAlloc(view.position,view.forward,interactionHits,3.3f,
            Physics.DefaultRaycastLayers,QueryTriggerInteraction.Collide);
        RaycastHit[] hits=interactionHits;
        if(count==hits.Length)
        {
            hits=Physics.RaycastAll(view.position,view.forward,3.3f,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Collide);
            count=hits.Length;
        }
        float nearest=float.PositiveInfinity, blocker=float.PositiveInfinity;
        Conversation found=null;
        for(int i=0;i<count;i++)
        {
            var hit=hits[i];
            if(conversations.TryGetValue(hit.collider,out var person))
            {
                if(person.Id=="Johann" && stage!=Stage.Johann) continue;
                if(hit.distance<nearest) { nearest=hit.distance;found=person; }
            }
            else if(!hit.collider.isTrigger && hit.collider!=controller)
                blocker=Mathf.Min(blocker,hit.distance);
        }
        return nearest<blocker?found:null;
    }
    string[] LinesFor(string id)
    {
        switch(id)
        {
            case "Johann": return talkLines;
            case "Lolo_Santor": return new[]{"Ang laki mo na, Mark. Kumain ka nang mabuti.","Bukas, ikot tayo sa purok."};
            case "Lola_Puring": return new[]{"Mabuti at nakauwi ka rin, apo.","May pagkain pa sa mesa kung gusto mo."};
            case "Bebe": return new[]{"Mark, kuha ka pa ng ulam.","Ang tagal naming hinintay ang pag-uwi mo."};
            case "Netnet": return new[]{"Kumusta ang biyahe mo galing Maynila?","Magpahinga ka rin mamaya."};
            case "Sho": return new[]{"Dito ka muna sa amin, Mark. Kain lang.","Ang saya, kumpleto na ulit tayo."};
            case "Padang": return new[]{"Matagal ka ba rito ngayong bakasyon?","Sana makapaglibot ka ulit sa purok."};
            case "Nena": return new[]{"Magandang gabi. Dito ka lang sa may daan, ha."};
            case "Mang Isko": return new[]{"Tahimik na ang ilog ngayong gabi.","Ingat ka sa pagtawid sa tulay."};
            default: return new[]{"Kuya Mark, dito ka muna!","Maglaro tayo bukas."};
        }
    }
    IEnumerator CharacterScene(Conversation person)
    {
        if(person.Id=="Johann" && stage==Stage.Johann)
        {
            yield return JohannScene(person);
            yield break;
        }
        cinematic=true;Lock(false);
        Vector3 localPosition=view.localPosition;
        Quaternion localRotation=view.localRotation;
        Vector3 start=view.position;
        Quaternion rotation=view.rotation;
        Vector3 focus=person.Target.transform.position;
        Vector3 end=start+view.right*.12f;
        Quaternion look=Quaternion.LookRotation(focus-end);
        for(float t=0;t<.45f;t+=Time.deltaTime)
        {
            float s=Mathf.SmoothStep(0,1,t/.45f);
            view.position=Vector3.Lerp(start,end,s);
            view.rotation=Quaternion.Slerp(rotation,look,s);
            yield return null;
        }
        view.position=end;view.rotation=look;
        foreach(string text in LinesFor(person.Id))
        {
            speaker=person.Display;dialogue=text;Cue();
            yield return null;
            while(!Input.GetKeyDown(KeyCode.E) && !Input.GetKeyDown(KeyCode.Space) &&
                  !Input.GetMouseButtonDown(0)) yield return null;
        }
        dialogue="";
        view.localPosition=localPosition;view.localRotation=localRotation;
        cinematic=false;
        if(person.Id=="Johann" && stage==Stage.Johann)
            yield return BridgeShot();
        else Lock(true);
    }
}
