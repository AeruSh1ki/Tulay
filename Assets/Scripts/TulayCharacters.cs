using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

public static class TulayCharacters
{
    public static GameObject Spawn(string character, Vector3 position, Quaternion rotation, bool seated=false)
    {
        var model=Resources.Load<GameObject>("Characters/"+character);
        if(model==null)
        {
            Debug.LogError("Missing character model: "+character);
            return new GameObject("Missing "+character);
        }
        var instance=Object.Instantiate(model,position,rotation);
        instance.name=character;
        if(character=="Mark") TulayBackpack.Attach(instance.transform);
        var head=FindBone(instance.transform,"Head");
        if(head!=null) instance.AddComponent<TulayGaze>().Initialize(head);
        var animator=instance.GetComponentInChildren<Animator>();
        if(animator==null) animator=instance.AddComponent<Animator>();
        if(seated)
        {
            // Put the hips at seat height and bend the legs toward the table.
            float scale=character=="Cynna" || character=="Danica" ? .67f : 1f;
            instance.transform.position-=Vector3.up*(.34f*scale);
            foreach(string side in new[]{"R","L"})
            {
                var thigh=FindBone(instance.transform,"Thigh_"+side);
                var shin=FindBone(instance.transform,"Shin_"+side);
                if(thigh!=null) thigh.Rotate(instance.transform.right,-78f,Space.World);
                if(shin!=null) shin.Rotate(instance.transform.right,78f,Space.World);
            }
            var chest=FindBone(instance.transform,"Chest");
            var right=FindBone(instance.transform,"UpperArm_R");
            var left=FindBone(instance.transform,"UpperArm_L");
            if(chest!=null) instance.AddComponent<TulaySeatedMotion>().Initialize(chest,right,left);
        }
        else
        {
            foreach(var clip in Resources.LoadAll<AnimationClip>("Characters/"+character))
            {
                if(!clip.name.Contains("Idle")) continue;
                var motion=instance.AddComponent<TulayCharacterIdle>();
                motion.Initialize(animator,clip);
                break;
            }
        }
        return instance;
    }

    static Transform FindBone(Transform root,string name)
    {
        foreach(var t in root.GetComponentsInChildren<Transform>(true))
            if(t.name==name) return t;
        return null;
    }
}

public sealed class TulaySeatedMotion : MonoBehaviour
{
    Transform chest,right,left;
    Quaternion chestRest,rightRest,leftRest;
    float phase;
    public void Initialize(Transform c,Transform r,Transform l)
    {
        chest=c;right=r;left=l;chestRest=c.localRotation;
        if(r!=null) rightRest=r.localRotation;
        if(l!=null) leftRest=l.localRotation;
        phase=(Mathf.Abs(GetInstanceID())%100)*.0628f;
    }
    void LateUpdate()
    {
        float t=Time.time;
        if(chest!=null) chest.localRotation=chestRest*Quaternion.Euler(
            1.1f*Mathf.Sin(t*1.7f+phase),1.5f*Mathf.Sin(t*.7f+phase),0);
        float gesture=Mathf.Pow(Mathf.Max(0,Mathf.Sin(t*.8f+phase)),8);
        if(right!=null) right.localRotation=rightRest*Quaternion.Euler(8*gesture,0,3*gesture);
        if(left!=null) left.localRotation=leftRest*Quaternion.Euler(3*gesture,0,-2*gesture);
    }
}

// Small head turns help nearby characters acknowledge the player.
public sealed class TulayGaze : MonoBehaviour
{
    Transform head,observer;
    Quaternion rest;
    float turn;
    public void Initialize(Transform bone)
    {
        head=bone;rest=head.localRotation;
    }
    void LateUpdate()
    {
        if(head==null) return;
        if(observer==null && Camera.main!=null) observer=Camera.main.transform;
        float desired=0;
        if(observer!=null && (observer.position-head.position).sqrMagnitude<36)
        {
            var direction=observer.position-head.position;direction.y=0;
            if(direction.sqrMagnitude>.01f)
                desired=Mathf.Clamp(Vector3.SignedAngle(transform.forward,direction,Vector3.up),-28,28);
        }
        turn=Mathf.MoveTowards(turn,desired,Time.deltaTime*65);
        var axis=head.parent.InverseTransformDirection(Vector3.up);
        head.localRotation=Quaternion.AngleAxis(turn,axis)*rest;
    }
}

public sealed class TulayCharacterIdle : MonoBehaviour
{
    PlayableGraph graph;
    public void Initialize(Animator animator,AnimationClip clip)
    {
        graph=PlayableGraph.Create("Character idle");
        var output=AnimationPlayableOutput.Create(graph,"Idle",animator);
        var playable=AnimationClipPlayable.Create(graph,clip);
        playable.SetApplyFootIK(false);
        output.SetSourcePlayable(playable);
        graph.Play();
    }
    void OnDestroy() { if(graph.IsValid()) graph.Destroy(); }
}
