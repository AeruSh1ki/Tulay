using UnityEngine;

// Thin Unity adapter; no Chapter 1/2 scene creates this component.
public sealed class TulayHideSpot : MonoBehaviour, IInteractable
{
    public const float HideRange = 2.5f;
    public const int HidePriority = (int)InteractionPriority.Furniture;
    public const string EnterPrompt = "Magtago";
    public const string ExitPrompt = "Lumabas sa pinagtataguan";
    public HideSystem System { get; } = new HideSystem();
    InteractionContext lastContext;

    public string Prompt => System.State == HideState.HiddenListening ? ExitPrompt : EnterPrompt;
    public int Priority => HidePriority;
    public float MaxRange => HideRange;
    public bool CanInteract(InteractionContext context) => QueryHide(context).Available;
    public void Interact() => ExecuteHide(lastContext);

    public readonly struct HideQuery
    {
        public readonly bool Available;
        public readonly string Prompt;
        public readonly float Range;
        public HideQuery(bool available, string prompt, float range) { Available = available; Prompt = prompt; Range = range; }
    }

    public HideQuery QueryHide(InteractionContext context)
    {
        lastContext = context;
        return new HideQuery(System.CanInteract(context), Prompt, HideRange);
    }

    public bool ExecuteHide(InteractionContext context)
    {
        lastContext = context;
        if (System.State == HideState.NotHiding) return System.RequestEnter(context);
        if (System.State == HideState.HiddenListening) return System.RequestExit(context);
        return false;
    }

    public void Tick(float deltaSeconds) => System.Tick(deltaSeconds);
    public bool MovementLocked => System.State != HideState.NotHiding;
    public bool LookAroundAllowed => true;
    public bool FlashlightShouldBeOff => System.State != HideState.NotHiding;
    public void Reset() => System.Reset();
}
