using NUnit.Framework;
using System;
using System.IO;

public class InventorySystemTests
{
    [Test] public void MasksAndCollectsItems() { var inventory=new InventorySystem(); Assert.That(inventory.Owns(0)); Assert.That(inventory.Collect(3)); Assert.That(inventory.Owns(3)); Assert.That(inventory.SelectedItem,Is.EqualTo(3)); }
    [Test] public void DuplicateAndInvalidItemsAreRejected() { var inventory=new InventorySystem(); Assert.That(inventory.Collect(0),Is.False); Assert.That(inventory.Collect(12),Is.False); }
    [Test] public void InventorySupportsWetLedgerAndAtLeastTwelveSlots() { var inventory=new InventorySystem(0); Assert.That(inventory.Collect(5),Is.True); Assert.That(inventory.Owns(5)); Assert.That(inventory.Collect(11),Is.True); }
    [Test] public void WetLedgerIsNotInFreshOrLegacyInventory() { Assert.That(new InventorySystem().Owns(5),Is.False); Assert.That(new InventorySystem(31).Owns(5),Is.False); }
    [Test] public void GrantingWetLedgerPersistsWithoutChangingSaveState() { var dir=Path.Combine(Path.GetTempPath(),"tulay-v4-"+Guid.NewGuid()); try { var s=new SaveSystem(dir,3,_=>{}); var before=new SaveState(new Progress(CheckpointId.Home,3),7,true,true); Assert.That(s.TrySave(before)); var inventory=new InventorySystem(before.InventoryMask); Assert.That(inventory.Collect(5)); Assert.That(s.TrySave(new SaveState(before.Progress,inventory.ItemMask,before.ChapterTwoUnlocked,before.ChapterTwoCompleted))); var after=s.LoadState(()=>default); Assert.That(after.InventoryMask,(Is.EqualTo(39))); Assert.That(after.Progress.Checkpoint,Is.EqualTo(CheckpointId.Home)); Assert.That(after.Progress.NightTrailStep,Is.EqualTo(3)); Assert.That(after.ChapterTwoUnlocked,Is.True); Assert.That(after.ChapterTwoCompleted,Is.True); } finally { if(Directory.Exists(dir)) Directory.Delete(dir,true); } }
}
