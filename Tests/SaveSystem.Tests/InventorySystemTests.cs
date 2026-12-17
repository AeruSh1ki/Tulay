using NUnit.Framework;

public class InventorySystemTests
{
    [Test] public void MasksAndCollectsItems() { var inventory=new InventorySystem(); Assert.That(inventory.Owns(0)); Assert.That(inventory.Collect(3)); Assert.That(inventory.Owns(3)); Assert.That(inventory.SelectedItem,Is.EqualTo(3)); }
    [Test] public void DuplicateAndInvalidItemsAreRejected() { var inventory=new InventorySystem(); Assert.That(inventory.Collect(0),Is.False); Assert.That(inventory.Collect(12),Is.False); }
    [Test] public void InventorySupportsWetLedgerAndAtLeastTwelveSlots() { var inventory=new InventorySystem(0); Assert.That(inventory.Collect(5),Is.True); Assert.That(inventory.Owns(5)); Assert.That(inventory.Collect(11),Is.True); }
}
