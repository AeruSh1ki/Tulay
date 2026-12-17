using System;

public sealed class InventorySystem
{
    public const int InitialItems = 7;
    public const int ValidMask = (1 << 12) - 1;
    public int ItemMask { get; private set; }
    public int SelectedItem { get; private set; }
    public InventorySystem(int itemMask = InitialItems) { ItemMask = itemMask & ValidMask; SelectedItem = 0; }
    public bool Owns(int id) => id >= 0 && id < 12 && (ItemMask & (1 << id)) != 0;
    public bool Collect(int id) { if (id < 0 || id >= 12 || Owns(id)) return false; ItemMask |= 1 << id; SelectedItem = id; return true; }
    public void ResetSelection() => SelectedItem = 0;
}
