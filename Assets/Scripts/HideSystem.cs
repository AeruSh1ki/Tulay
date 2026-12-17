using System;

public enum HideState { NotHiding, Entering, HiddenListening, Exiting }

// Pure state machine. It owns no Unity objects, input, saves, prompts, or story content.
public sealed class HideSystem
{
    public const float TransitionSeconds = .20f;
    public HideState State { get; private set; } = HideState.NotHiding;
    public event Action? ListeningStarted;

    public bool CanInteract(InteractionContext context)
    {
        if (context.Cinematic || context.Paused || context.Talking || context.Riding || context.BagOpen || context.MapOpen || context.TitleScreen || context.ConfirmScreen)
            return false;
        return State == HideState.NotHiding || State == HideState.HiddenListening;
    }

    public bool RequestEnter(InteractionContext context)
    {
        if (State != HideState.NotHiding || !CanEnter(context)) return false;
        State = HideState.Entering;
        return true;
    }

    public bool RequestExit(InteractionContext context)
    {
        if (State != HideState.HiddenListening || !CanExit(context)) return false;
        State = HideState.Exiting;
        return true;
    }

    public void Tick(float deltaSeconds)
    {
        if (deltaSeconds < 0) throw new ArgumentOutOfRangeException(nameof(deltaSeconds));
        if (State == HideState.Entering && deltaSeconds >= TransitionSeconds)
        {
            State = HideState.HiddenListening;
            ListeningStarted?.Invoke();
        }
        else if (State == HideState.Exiting && deltaSeconds >= TransitionSeconds)
            State = HideState.NotHiding;
    }

    static bool CanEnter(InteractionContext c) => !c.Cinematic && !c.Paused && !c.Talking && !c.Riding && !c.BagOpen && !c.MapOpen && !c.TitleScreen && !c.ConfirmScreen;
    static bool CanExit(InteractionContext c) => !c.Cinematic && !c.Paused && !c.Talking && !c.Riding && !c.BagOpen && !c.MapOpen && !c.TitleScreen && !c.ConfirmScreen;
}
