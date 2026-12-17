using NUnit.Framework;

public class HideSystemTests
{
    [Test] public void NullSpotAllowsMenus() { HideState? none=null; Assert.That(HideGuards.IsHiding(none),Is.False); Assert.That(HideGuards.AllowsMenus(none),Is.True); Assert.That(HideGuards.AllowsMenus(HideState.NotHiding),Is.True); }
    [Test] public void ActiveStatesBlockMenus() { Assert.That(HideGuards.IsHiding(HideState.Entering),Is.True); Assert.That(HideGuards.IsHiding(HideState.HiddenListening),Is.True); Assert.That(HideGuards.IsHiding(HideState.Exiting),Is.True); Assert.That(HideGuards.AllowsMenus(HideState.HiddenListening),Is.False); }
    static InteractionContext Context(bool cinematic=false, bool paused=false, bool talking=false, bool riding=false, bool bag=false, bool map=false)
        => new(cinematic:cinematic, paused:paused, talking:talking, riding:riding, bagOpen:bag, mapOpen:map);

    [Test] public void StartsOutsideAndEntersAfterTick()
    {
        var h = new HideSystem(); var heard = 0; h.ListeningStarted += () => heard++;
        Assert.That(h.State, Is.EqualTo(HideState.NotHiding)); Assert.That(h.RequestEnter(Context()), Is.True);
        Assert.That(h.State, Is.EqualTo(HideState.Entering)); for(int i=0;i<60;i++) h.Tick(1f/60f);
        Assert.That(h.State, Is.EqualTo(HideState.HiddenListening)); Assert.That(heard, Is.EqualTo(1));
    }
    [Test] public void ExitsAfterManySmallTicks() { var h=new HideSystem(); h.RequestEnter(Context()); for(int i=0;i<13;i++) h.Tick(.016f); Assert.That(h.State,Is.EqualTo(HideState.HiddenListening)); Assert.That(h.RequestExit(Context()),Is.True); for(int i=0;i<13;i++) h.Tick(.016f); Assert.That(h.State,Is.EqualTo(HideState.NotHiding)); }
    [Test] public void InvalidTransitionsAreRejected() { var h=new HideSystem(); Assert.That(h.RequestExit(Context()),Is.False); h.RequestEnter(Context()); Assert.That(h.RequestEnter(Context()),Is.False); for(int i=0;i<13;i++) h.Tick(.016f); Assert.That(h.RequestExit(Context()),Is.True); Assert.That(h.RequestExit(Context()),Is.False); }
    [Test] public void HideAndExitCycleAlwaysReturnsOutside() { var h=new HideSystem(); h.RequestEnter(Context()); for(int i=0;i<20;i++) h.Tick(.016f); h.RequestExit(Context()); for(int i=0;i<20;i++) h.Tick(.016f); Assert.That(h.State,Is.EqualTo(HideState.NotHiding)); Assert.That(h.Elapsed,Is.Zero); }
    [Test] public void ResetReturnsOutsideWithoutListeningEvent() { var h=new HideSystem(); var heard=0; h.ListeningStarted+=()=>heard++; h.RequestEnter(Context()); h.Tick(.1f); h.Reset(); Assert.That(h.State,Is.EqualTo(HideState.NotHiding)); Assert.That(h.Elapsed,Is.Zero); Assert.That(heard,Is.Zero); }
    [TestCase(true,false,false,false,false,false, TestName="Cinematic blocks enter")]
    [TestCase(false,true,false,false,false,false, TestName="Pause blocks enter")]
    [TestCase(false,false,true,false,false,false, TestName="Talking blocks enter")]
    [TestCase(false,false,false,true,false,false, TestName="Riding blocks enter")]
    [TestCase(false,false,false,false,true,false, TestName="Bag blocks enter")]
    [TestCase(false,false,false,false,false,true, TestName="Map blocks enter")]
    public void ContextGatesRejectEnter(bool cinematic,bool paused,bool talking,bool riding,bool bag,bool map)
        => Assert.That(new HideSystem().RequestEnter(Context(cinematic,paused,talking,riding,bag,map)),Is.False);
    [Test] public void HiddenStateAllowsOnlyAValidExitContext() { var h=new HideSystem(); h.RequestEnter(Context()); h.Tick(.2f); Assert.That(h.CanInteract(Context()),Is.True); Assert.That(h.CanInteract(Context(paused:true)),Is.False); Assert.That(h.RequestExit(Context(paused:true)),Is.False); }
    [Test] public void TickRejectsNegativeTime() => Assert.Throws<System.ArgumentOutOfRangeException>(()=>new HideSystem().Tick(-.01f));
}
