using NUnit.Framework;
using System.Collections.Generic;

sealed class StubInteractable : IInteractable { public string Prompt{get;} public int Priority{get;} public float MaxRange{get;} public bool Allowed=true; public StubInteractable(int p,float r){Priority=p;MaxRange=r;Prompt=p.ToString();} public bool CanInteract(InteractionContext c)=>Allowed&&!c.BlocksWorldInteraction&&(!c.Riding||p()==(int)InteractionPriority.Bicycle); int p()=>Priority; public void Interact(){} }
public class InteractionSystemTests
{
    [Test] public void FixedPriorityFirstValidWins(){var low=new StubInteractable(8,2.6f);var high=new StubInteractable(2,2.5f);var r=InteractionTargetFinder.ChooseFirstValid(new[]{new InteractionCandidate(low,1,1,true,true),new InteractionCandidate(high,2,1,true,true)},new InteractionContext());Assert.That(r!.Value.Target,Is.SameAs(high));}
    [Test] public void RangeAndAimArePerCandidate(){var d=new StubInteractable(2,2.5f);Assert.That(InteractionTargetFinder.ChooseFirstValid(new[]{new InteractionCandidate(d,2.6f,1,false,true)},new InteractionContext()),Is.Null);Assert.That(InteractionTargetFinder.ChooseFirstValid(new[]{new InteractionCandidate(d,2,1,true,false)},new InteractionContext()),Is.Null);}
    [Test] public void SamePriorityUsesDistanceThenAim(){var a=new StubInteractable(2,2.5f);var b=new StubInteractable(2,2.5f);var r=InteractionTargetFinder.ChooseFirstValid(new[]{new InteractionCandidate(a,2,1,true,true),new InteractionCandidate(b,1,1,true,true)},new InteractionContext());Assert.That(r!.Value.Target,Is.SameAs(b));}
    [Test] public void WorldGatesBlockAndRidingOnlyAllowsBike(){var d=new StubInteractable(2,2.5f);Assert.That(InteractionTargetFinder.ChooseFirstValid(new[]{new InteractionCandidate(d,1,1,true,true)},new InteractionContext(cinematic:true)),Is.Null);Assert.That(InteractionTargetFinder.ChooseFirstValid(new[]{new InteractionCandidate(d,1,1,true,true)},new InteractionContext(riding:true)),Is.Null);}
    [Test] public void InteractionStateOwnsPromptAndCrosshair(){var s=new InteractionState();s.Show("Buksan");Assert.That(s.CrosshairActive);s.Clear();Assert.That(s.Prompt,Is.Empty);Assert.That(s.CrosshairActive,Is.False);}
    [Test] public void DoorUsesCurrentRangeAndPrompts(){Assert.That(InteractionValues.DoorRange,Is.EqualTo(2.5f));Assert.That(InteractionValues.DoorOpenPrompt,Is.EqualTo("Buksan ang pinto"));Assert.That(InteractionValues.DoorClosePrompt,Is.EqualTo("Isara ang pinto"));}
    [Test] public void PickupUsesCurrentRangeAndPrompt(){Assert.That(InteractionValues.PickupRange,Is.EqualTo(2.6f));Assert.That(InteractionValues.PickupPrompt("Lumang larawan"),Is.EqualTo("Kunin ang lumang larawan"));}
}
