using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public partial class TulayGame
{
    sealed class Conversation
    {
        public string Id,Display;
        public BoxCollider Target;
        public TulayGaze Actor;
    }
    readonly Dictionary<Collider,Conversation> conversations=new Dictionary<Collider,Conversation>();

    void RegisterConversation(string id,GameObject actor,BoxCollider target=null)
    {
        var gaze=actor.GetComponent<TulayGaze>();
        if(gaze==null) return;
        if(target==null) target=InteractionTarget(id,gaze.Head.position,new Vector3(.53f,.55f,.53f));
        string display=id.Replace("_"," ");
        if(id=="Bebe" || id=="Netnet") display="Auntie "+id;
        conversations[target]=new Conversation {Id=id,Display=display,Target=target,Actor=gaze};
    }
    void SpawnNeighbors()
    {
        var court=TulayWorld.MapPosition(TulayWorld.CourtCenter);
        var places=new[]{court+new Vector3(-5,.15f,-2),court+new Vector3(5,.15f,1)};
        string[] models={"Netnet","Sho"}, names={"Nena","Mang Isko"};
        for(int i=0;i<places.Length;i++)
        {
            var actor=TulayCharacters.Spawn(models[i],places[i],Quaternion.Euler(0,i==0?85:-85,0),wardrobe);
            RegisterConversation(names[i],actor);
            walkers.Add(new Walker {
                body=actor.transform, home=places[i], side=i==0?-1:1,
                left=TulayCharacters.FindBone(actor.transform,"Thigh_L"),
                right=TulayCharacters.FindBone(actor.transform,"Thigh_R")
            });
            var walker = walkers[i];
            if (walker.left) walker.leftRest = walker.left.localRotation;
            if (walker.right) walker.rightRest = walker.right.localRotation;
        }
    }
    sealed class Walker
    {
        public Transform body,left,right;
        public Vector3 home;
        public int side;
        public float stride, swing, elapsed;
        public Quaternion leftRest, rightRest;
    }
    readonly List<Walker> walkers = new();

    void MoveNeighbors()
    {
        CourtPasses();
        foreach (var walker in walkers)
        {
            var body = walker.body;
            // Walk along opposite sidelines, avoiding the court and its hoops.
            float stop = night ? -3.8f : rainAmount > .4f ? 3.4f :
                Mathf.Clamp(Mathf.PingPong(walker.elapsed*(walker.side<0?.78f:.94f)+walker.side*3,12)-6,-4,4);
            Vector3 target = walker.home;
            target.z = TulayWorld.MapPosition(TulayWorld.CourtCenter).z + stop;
            Vector3 delta = target-body.position;
            bool walking = delta.sqrMagnitude > .025f &&
                (player.transform.position-body.position).sqrMagnitude > 2.25f;
            Vector3 nearby=player.transform.position-body.position;
            nearby.y=0;
            if(nearby.sqrMagnitude>2.25f) walker.elapsed+=Time.deltaTime;
            Vector3 facing = walking ? delta : Vector3.left*walker.side;
            if(!walking && nearby.sqrMagnitude>.01f && nearby.sqrMagnitude<6.25f) facing=nearby;
            body.rotation = Quaternion.RotateTowards(body.rotation,Quaternion.LookRotation(facing),180*Time.deltaTime);
            if (walking)
            {
                body.position = Vector3.MoveTowards(body.position,target,Time.deltaTime*1.08f);
                walker.stride += Time.deltaTime*7;
            }
            walker.swing = Mathf.MoveTowards(walker.swing,walking?1:0,Time.deltaTime*5);
        }
        foreach (var person in conversations.Values)
            if (person.Id=="Nena" || person.Id=="Mang Isko" || person.Id=="Johnpaul" ||
                person.Id=="Anono" || person.Id=="Shat" || person.Id=="Baltik")
                person.Target.transform.position = person.Actor.Head.position;
        Physics.SyncTransforms();
    }

    Conversation FindConversation()
    {
        if(stage!=Stage.Visit && stage!=Stage.Meal && stage!=Stage.Johann && stage!=Stage.Home) return null;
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
        if (id=="Boby" && night) return new[]{"Bukas na ulit, Mark. Magsasara na ako. Ingat sa pag-uwi."};
        if (residentLines.TryGetValue(id,out var line)) return new[]{line};
        switch(id)
        {
            case "Johann": return talkLines;
            case "Lolo_Santor": return new[]{"Ang laki mo na, Mark. Kumain ka nang mabuti.","Bukas, ikot tayo sa purok."};
            case "Lola_Puring": return new[]{"Mabuti at nakauwi ka rin, apo.","May pagkain pa sa mesa kung gusto mo."};
            case "Bebe" when stage==Stage.Visit: return new[]{"Mark, dumaan ka muna kina Lolo at Lola. Kanina ka pa nila hinihintay."};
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
            yield return JohannScene();
            yield break;
        }
        cinematic=true;Lock(true);
        Vector3 localPosition=view.localPosition;
        Quaternion localRotation=view.localRotation;
        Vector3 start=view.position;
        Quaternion rotation=view.rotation;
        Vector3 focus=person.Actor.Head.position;
        var actor=person.Actor.transform;
        Vector3 end=focus+actor.forward*.93f+actor.right*.18f+Vector3.up*.13f;
        var previousFov=cam.fieldOfView;
        Quaternion look=Quaternion.LookRotation(focus-end);
        // A dolly would go through the actor if approached from behind.
        bool reverse=Vector3.Dot(start-focus,actor.forward)<.41f;
        if(reverse) yield return Fade(1,.14f);
        for(float t=0;!reverse && t<.38f;t+=Time.deltaTime)
        {
            float s=Mathf.SmoothStep(0,1,t/.38f);
            view.position=Vector3.Lerp(start,end,s);
            view.rotation=Quaternion.Slerp(rotation,look,s);
            cam.fieldOfView=Mathf.Lerp(previousFov,42,s);
            yield return null;
        }
        Frame(end,focus,42);
        if(reverse) yield return Fade(0,.21f);
        foreach(string text in LinesFor(person.Id))
        {
            yield return SpokenLine(person.Display,text);
        }
        if(reverse) yield return Fade(1,.12f);
        cam.fieldOfView=previousFov;
        view.localPosition=localPosition;view.localRotation=localRotation;
        if(reverse) yield return Fade(0,.14f);
        cinematic=false;
        Lock(true);
    }
}
