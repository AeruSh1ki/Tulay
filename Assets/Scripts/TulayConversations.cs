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
    sealed class Walker
    {
        public Transform body;
        public TulayRelaxedPose pose;
        public Vector3[] route;
        public int next, direction;
        public float speed, pace, wait, pause;
    }
    readonly List<Walker> walkers=new();
    readonly List<Conversation> movingTargets=new();
    Transform conversationPartner;

    void StartWalk(GameObject actor,Vector3[] path,float speed,float pause,bool reverse=false)
    {
        int start=reverse?path.Length-1:0;
        int dir=reverse?-1:1;
        var body=actor.transform;
        body.SetPositionAndRotation(path[start],Quaternion.LookRotation(Vector3.ProjectOnPlane(path[start+dir]-path[start],Vector3.up)));
        var pose=actor.GetComponent<TulayRelaxedPose>();
        if(pose) pose.PrepareWalk();
        walkers.Add(new Walker {
            body=body, pose=pose, route=path, next=start+dir, direction=dir,
            speed=speed, pause=pause
        });
        TrackMovingTarget(body);
    }

    void TrackMovingTarget(Transform body)
    {
        foreach(var person in conversations.Values)
        {
            if(person.Actor.transform!=body) continue;
            person.Target.transform.position=person.Actor.Head.position;
            movingTargets.Add(person);
            break;
        }
    }

    void SpawnNeighbors()
    {
        var court=TulayWorld.MapPosition(TulayWorld.CourtCenter);
        string[] models={"Netnet","Sho"}, names={"Nena","Mang Isko"};
        for(int i=0;i<2;i++)
        {
            var lane=court+new Vector3(i==0?-5:5,-.145f,0);
            var actor=TulayCharacters.Spawn(models[i],lane,Quaternion.identity,wardrobe);
            RegisterConversation(names[i],actor);
            StartWalk(actor,new[]{lane-Vector3.forward*4,lane+Vector3.forward*4},
                i==0?.84f:1.06f, i==0?3:5,i==1);
        }
    }

    // Read the two inside edges of each section of VillageRoad. Staying
    // between these vertices keeps feet on the actual curved, raised surface.
    static Vector3[] StreetRoute(Transform road,Vector3[] vertices,float west,float east,float lane)
    {
        var path=new List<Vector3>();
        for(int i=0;i+3<vertices.Length;i+=4)
        {
            var a=vertices[i+1];
            var b=vertices[i+2];
            float x=(a.x+b.x)*.5f;
            if(x>=west && x<=east)
                path.Add(road.TransformPoint(Vector3.Lerp(a,b,lane)));
        }
        return path.ToArray();
    }

    void MoveNeighbors()
    {
        if(!conversationPartner || !passers.Exists(p=>p && p.transform==conversationPartner))
            CourtPasses();
        float dt=Time.deltaTime;
        foreach(var walker in walkers)
        {
            var body=walker.body;
            if(body==conversationPartner)
            {
                walker.pace=0;
                if(walker.pose) walker.pose.Step(0,0);
                continue;
            }
            Vector3 nearby=player.transform.position-body.position;
            nearby.y=0;
            bool greet=!arriving && nearby.sqrMagnitude<2.1f*2.1f;
            Vector3 delta=walker.route[walker.next]-body.position;
            Vector3 heading=greet ? nearby : Vector3.ProjectOnPlane(delta,Vector3.up);
            if(heading.sqrMagnitude>.0001f)
                body.rotation=Quaternion.RotateTowards(body.rotation,Quaternion.LookRotation(heading),dt*205);
            walker.wait=Mathf.Max(0,walker.wait-dt);
            bool go=!greet && walker.wait<=0 && Vector3.Dot(body.forward,delta.normalized)>.72f;
            float speed=walker.speed*(night?.78f:1+rainAmount*.32f);
            walker.pace=Mathf.MoveTowards(walker.pace,go?speed:0,dt*4);
            float distance=go?Mathf.Min(delta.magnitude,walker.pace*dt):0;
            body.position+=delta.normalized*distance;
            if(go && delta.sqrMagnitude<=distance*distance+.00001f)
            {
                if(walker.next==0 || walker.next==walker.route.Length-1)
                {
                    walker.direction=-walker.direction;
                    walker.wait=walker.pause*(rainAmount>.4f?.25f:1);
                }
                walker.next+=walker.direction;
            }
            if(walker.pose) walker.pose.Step(distance,walker.pace);
        }
        foreach(var person in movingTargets)
            if(person.Actor.isActiveAndEnabled)
                person.Target.transform.position=person.Actor.Head.position;
        if(!cinematic) Physics.SyncTransforms();
    }

    Conversation QueryConversation()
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
                if(!person.Actor.isActiveAndEnabled || (person.Id=="Johann" && stage!=Stage.Johann)) continue;
                if(hit.distance<nearest) { nearest=hit.distance;found=person; }
            }
            else if(!hit.collider.isTrigger && hit.collider!=controller)
                blocker=Mathf.Min(blocker,hit.distance);
        }
        return nearest<blocker?found:null;
    }
    Conversation FindConversation() => QueryConversation();
    string[] LinesFor(string id)
    {
        if (id=="Boby" && night) return new[]{"Bukas na ulit, Mark. Magsasara na ako. Ingat sa pag-uwi."};
        if (id=="Avelino" && palayCover && !palayCover.activeSelf)
            return new[]{"Mark, sa gilid ka muna dumaan. Kakaikot ko lang ng palay para pantay ang tuyo."};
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
        conversationPartner=person.Actor.transform;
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
        conversationPartner=null;
        cinematic=false;
        Lock(true);
    }
}
