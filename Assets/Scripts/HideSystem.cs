using System;

public enum HideState { NotHiding, Entering, HiddenListening, Exiting }
public static class HideGuards
{
    public static bool IsHiding(HideState? state) => state.HasValue && state.Value != HideState.NotHiding;
    public static bool AllowsMenus(HideState? state) => !IsHiding(state);
}

// Pure state machine. It owns no Unity objects, input, saves, prompts, or story content.
public sealed class HideSystem
{
    public const float TransitionSeconds = .20f;
    public HideState State { get; private set; } = HideState.NotHiding;
    public float Elapsed { get; private set; }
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
        Elapsed = 0;
        return true;
    }

    public bool RequestExit(InteractionContext context)
    {
        if (State != HideState.HiddenListening || !CanExit(context)) return false;
        State = HideState.Exiting;
        Elapsed = 0;
        return true;
    }

    public void Tick(float deltaSeconds)
    {
        if (deltaSeconds < 0) throw new ArgumentOutOfRangeException(nameof(deltaSeconds));
        if (State != HideState.Entering && State != HideState.Exiting) return;
        Elapsed += deltaSeconds;
        if (Elapsed >= TransitionSeconds && State == HideState.Entering)
        {
            State = HideState.HiddenListening;
            Elapsed = 0;
            ListeningStarted?.Invoke();
        }
        else if (Elapsed >= TransitionSeconds && State == HideState.Exiting)
        {
            State = HideState.NotHiding;
            Elapsed = 0;
        }
    }

    public void Reset() { State = HideState.NotHiding; Elapsed = 0; }

    static bool CanEnter(InteractionContext c) => !c.Cinematic && !c.Paused && !c.Talking && !c.Riding && !c.BagOpen && !c.MapOpen && !c.TitleScreen && !c.ConfirmScreen;
    static bool CanExit(InteractionContext c) => !c.Cinematic && !c.Paused && !c.Talking && !c.Riding && !c.BagOpen && !c.MapOpen && !c.TitleScreen && !c.ConfirmScreen;
}
