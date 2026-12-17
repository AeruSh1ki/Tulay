using System;
using System.Collections.Generic;

public enum InteractionPriority { HouseReturn, Bicycle, Doors, WelcomeConversation, NightTrail, Furniture, Conversation, Store, Pickup, Meal, Bed }
public static class InteractionValues
{
    public const float DoorRange=2.5f, PickupRange=2.6f;
    public const string DoorOpenPrompt="Buksan ang pinto", DoorClosePrompt="Isara ang pinto";
    public static string PickupPrompt(string item)=>"Kunin ang "+item.ToLowerInvariant();
}

public readonly struct InteractionContext
{
    public readonly bool Cinematic, Paused, Talking, Riding, BagOpen, MapOpen, TitleScreen, ConfirmScreen, Night, ChapterTwo, ChapterTwoUnlocked, InteractPressed;
    public InteractionContext(bool cinematic=false,bool paused=false,bool talking=false,bool riding=false,bool bagOpen=false,bool mapOpen=false,bool titleScreen=false,bool confirmScreen=false,bool night=false,bool chapterTwo=false,bool chapterTwoUnlocked=false,bool interactPressed=false)
    { Cinematic=cinematic;Paused=paused;Talking=talking;Riding=riding;BagOpen=bagOpen;MapOpen=mapOpen;TitleScreen=titleScreen;ConfirmScreen=confirmScreen;Night=night;ChapterTwo=chapterTwo;ChapterTwoUnlocked=chapterTwoUnlocked;InteractPressed=interactPressed; }
    public bool BlocksWorldInteraction => Cinematic||Paused||Talking||BagOpen||MapOpen||TitleScreen||ConfirmScreen;
    public bool AllowsDismount => Riding && InteractPressed && !Paused && !Cinematic && !Talking;
}

public interface IInteractable { string Prompt { get; } int Priority { get; } float MaxRange { get; } bool CanInteract(InteractionContext context); void Interact(); }

public readonly struct InteractionCandidate
{
    public readonly IInteractable Target; public readonly float Distance, AimScore; public readonly bool InRange, AimedAt, Blocked;
    public InteractionCandidate(IInteractable target,float distance,float aimScore,bool inRange,bool aimedAt,bool blocked=false) { Target=target;Distance=distance;AimScore=aimScore;InRange=inRange;AimedAt=aimedAt;Blocked=blocked; }
}

public static class InteractionTargetFinder
{
    public static InteractionCandidate? ChooseFirstValid(IReadOnlyList<InteractionCandidate> candidates, InteractionContext context)
    {
        InteractionCandidate? best=null;
        foreach(var candidate in candidates)
        {
            if(candidate.Target==null || candidate.Blocked || !candidate.InRange || !candidate.AimedAt || !candidate.Target.CanInteract(context)) continue;
            if(best==null || candidate.Target.Priority < best.Value.Target.Priority ||
                (candidate.Target.Priority==best.Value.Target.Priority && (candidate.Distance<best.Value.Distance ||
                (candidate.Distance==best.Value.Distance && candidate.AimScore>best.Value.AimScore)))) best=candidate;
        }
        return best;
    }
}

public sealed class InteractionState { public string Prompt { get; private set; }=""; public bool CrosshairActive { get; private set; } public void Clear(){Prompt="";CrosshairActive=false;} public void Show(string prompt){Prompt=prompt??"";CrosshairActive=Prompt.Length>0;} }
