using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

public static class TulayCharacters
{
    internal static GameObject Spawn(string character, Vector3 position, Quaternion rotation, TulayWardrobe wardrobe=null, bool seated=false, TulayResidentLook look=null)
    {
        var model=Resources.Load<GameObject>("Characters/"+character);
        if(model==null)
        {
            Debug.LogError("Missing character model: "+character);
            return new GameObject("Missing "+character);
        }
        var instance=Object.Instantiate(model,position,rotation);
        instance.name=character;
        var head=FindBone(instance.transform,"Head");
        var chest=FindBone(instance.transform,"Chest");
        var right=FindBone(instance.transform,"UpperArm_R");
        var left=FindBone(instance.transform,"UpperArm_L");
        wardrobe?.Fit(instance.transform,head,chest,right,look);
        if(head!=null && wardrobe!=null) instance.AddComponent<TulayGaze>().Initialize(head);
        var animator=instance.GetComponentInChildren<Animator>();
        if(animator==null) animator=instance.AddComponent<Animator>();
        if(seated)
        {
            // Put the hips at seat height and bend the legs toward the table.
            var hips=FindBone(instance.transform,"Hips");
            if (hips!=null) instance.transform.position+=Vector3.up*(position.y+.45f-hips.position.y);
            foreach(string side in new[]{"R","L"})
            {
                var thigh=FindBone(instance.transform,"Thigh_"+side);
                var shin=FindBone(instance.transform,"Shin_"+side);
                if(thigh!=null) thigh.Rotate(instance.transform.right,-86f,Space.World);
                if(shin!=null) shin.Rotate(instance.transform.right,86f,Space.World);
                var arm=side=="R"?right:left;
                var forearm=FindBone(instance.transform,"Forearm_"+side);
                if(arm==null || forearm==null) continue;
                arm.Rotate(instance.transform.forward,side=="R"?-11:11,Space.World);
                arm.Rotate(instance.transform.right,side=="R"?-40:-25,Space.World);
                forearm.Rotate(instance.transform.right,side=="R"?-67:-58,Space.World);
            }
            if(chest!=null) instance.AddComponent<TulaySeatedMotion>().Initialize(chest,right,left);
        }
        else if(wardrobe!=null)
        {
            instance.AddComponent<TulayRelaxedPose>().Initialize(right,left);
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

    internal static Transform FindBone(Transform root,string name)
    {
        foreach(var t in root.GetComponentsInChildren<Transform>(true))
            if(t.name==name) return t;
        return null;
    }
}

// Blend the standing rig's wide bind pose towards a relaxed stance after animation.
internal sealed class TulayRelaxedPose : MonoBehaviour
{
    public float reach;
    Transform thighL,thighR,shinL,shinR;
    Quaternion hipL,hipR,kneeL,kneeR;
    float phase,weight,idleOffset;

    public void PrepareWalk()
    {
        thighL=TulayCharacters.FindBone(transform,"Thigh_L");
        thighR=TulayCharacters.FindBone(transform,"Thigh_R");
        shinL=TulayCharacters.FindBone(transform,"Shin_L");
        shinR=TulayCharacters.FindBone(transform,"Shin_R");
        if(thighL) hipL=thighL.localRotation;
        if(thighR) hipR=thighR.localRotation;
        if(shinL) kneeL=shinL.localRotation;
        if(shinR) kneeR=shinR.localRotation;
    }

    public void Step(float distance,float speed)
    {
        // One cycle per 1.22 metres, independent of frame rate and walking speed.
        phase=Mathf.Repeat(phase+distance*2*Mathf.PI/1.22f,2*Mathf.PI);
        weight=Mathf.Clamp01(speed);
    }

    void Leg(Transform thigh,Transform shin,Quaternion hip,Quaternion knee,float t)
    {
        if(!thigh) return;
        float lift=Mathf.Max(0,Mathf.Cos(t))*weight;
        thigh.localRotation=hip;
        thigh.Rotate(transform.right,-21*weight*Mathf.Sin(t)-13*lift,Space.World);
        if(!shin) return;
        shin.localRotation=knee;
        shin.Rotate(transform.right,31*lift,Space.World);
    }


    Transform right,left;
    Quaternion restRight,restLeft;
    public void Initialize(Transform r, Transform l)
    {
        right=r; left=l;
        idleOffset=transform.position.x*.62f+transform.position.z*.43f;
        if (r!=null) restRight=r.localRotation;
        if (l!=null) restLeft=l.localRotation;
    }
    void LateUpdate()
    {
        void Rest(Transform arm, Quaternion start, float angle)
        {
            if (arm==null) return;
            var axis=arm.parent.InverseTransformDirection(transform.forward);
            arm.localRotation=Quaternion.AngleAxis(angle,axis)*start;
            if(reach>0) arm.Rotate(transform.right,-59*reach,Space.World);
        }
        Leg(thighL,shinL,hipL,kneeL,phase);
        Leg(thighR,shinR,hipR,kneeR,phase+Mathf.PI);
        float drift=Mathf.Sin(Time.time*1.45f+idleOffset);
        Rest(right,restRight,-13+drift);
        Rest(left,restLeft,13+drift);
        float swing=Mathf.Sin(phase)*weight*16;
        if(right && weight>0) right.Rotate(transform.right,-swing,Space.World);
        if(left && weight>0) left.Rotate(transform.right,swing,Space.World);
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
    float turn,expression;
    public bool Speaking {get;set;}
    public Transform Head => head;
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
        expression=Mathf.MoveTowards(expression,Speaking?1:0,Time.deltaTime*5);
        float nod=expression*(Mathf.Sin(Time.time*5)*2.5f+Mathf.Sin(Time.time*3.1f));
        var right=head.parent.InverseTransformDirection(transform.right);
        head.localRotation=Quaternion.AngleAxis(turn,axis)*Quaternion.AngleAxis(nod,right)*rest;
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
    void OnDisable() { if(graph.IsValid()) graph.Stop(); }
    void OnEnable() { if(graph.IsValid()) graph.Play(); }
    void OnDestroy() { if(graph.IsValid()) graph.Destroy(); }
}
