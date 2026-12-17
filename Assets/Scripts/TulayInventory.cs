using UnityEngine;
using System.Collections.Generic;

public partial class TulayGame
{
    const string InventoryKey="Tulay.Chapter1.Items";
    const int InitialItems=InventorySystem.InitialItems;
    InventorySystem inventory;
    int itemMask=InitialItems, selectedItem;
    bool inventoryOpen;
    internal const int WetLedgerFragmentId=5;
    internal const int WetLedgerIconIndex=6;
    readonly string[] itemNames={"Flashlight","Telepono","Pitaka","Lumang larawan","Nakatuping sulat","Basang piraso ng ledger"};
    readonly string[] itemDescriptions={
        "Ilaw na dala ni Mark. Pindutin ang F sa gabi para buksan o patayin.",
        "Telepono ni Mark. Wala pang bagong mensahe.",
        "Pitaka ni Mark, kasama ang pamasahe niya pauwi.",
        "Isang lumang larawan ng magkakaibigan sa tabi ng tulay.",
        "May nakasulat: ‘Huwag kang tatawid kapag tinawag ka ng ilog.’",
        "Basang pahina ng ledger na may bahagyang naburang pangalan."
    };
    readonly Dictionary<int,GameObject> itemObjects=new Dictionary<int,GameObject>();
    readonly Dictionary<int,BoxCollider> itemTargets=new Dictionary<int,BoxCollider>();
    Texture2D[] itemIcons;
    bool Owns(int id) => inventory!=null ? inventory.Owns(id) : (itemMask & (1<<id))!=0;

    void LoadInventory(bool resume)
    {
        itemMask=resume?savedState.InventoryMask|InitialItems:InitialItems;
        inventory=new InventorySystem(itemMask); itemMask=inventory.ItemMask;
        selectedItem=0;
        SaveInventory();
        RefreshItems();
    }
    void SaveInventory()
    {
        if(inventory!=null) itemMask=inventory.ItemMask;
    }
    void SetupItems()
    {
        void Piece(Transform root,Vector3 p,Vector3 size,string color)
        {
            var part=world.Box(p,size,color);
            part.transform.SetParent(root,true);
        }
        for(int id=3;id<=4;id++)
        {
            Vector3 pos=id==3?Bebe+new Vector3(-4.05f,.65f,-3.65f):Grandparents+new Vector3(-1.2f,.96f,1.8f);
            var root=new GameObject(itemNames[id]);root.transform.position=pos;
            if(id==3)
            {
                Piece(root.transform,pos,new Vector3(.26f,.018f,.19f),"b9a57c");
                Piece(root.transform,pos+Vector3.up*.012f,new Vector3(.21f,.012f,.14f),"52645b");
                Piece(root.transform,pos+new Vector3(.045f,.02f,.02f),new Vector3(.07f,.009f,.065f),"9a845c");
            }
            else
            {
                Piece(root.transform,pos,new Vector3(.24f,.024f,.16f),"c7b58d");
                Piece(root.transform,pos+Vector3.up*.015f,new Vector3(.11f,.012f,.16f),"ae986f");
            }
            var target=InteractionTarget(itemNames[id],pos+Vector3.up*.04f,new Vector3(.48f,.18f,.42f));
            target.transform.SetParent(root.transform,true);
            itemObjects[id]=root;itemTargets[id]=target;
        }
        RefreshItems();
    }
    void RefreshItems()
    {
        foreach(var pair in itemObjects)
            pair.Value.SetActive(!Owns(pair.Key) && stage!=Stage.Title && stage!=Stage.End &&
                (pair.Key==3 || stage==Stage.Home));
    }
    readonly struct PickupQuery
    {
        public readonly int Id;
        public bool Available => Id >= 0;
        public PickupQuery(int id) { Id=id; }
    }

    PickupQuery QueryPickup()
    {
        foreach(var pair in itemTargets)
            if(pair.Value.gameObject.activeInHierarchy && LookingAt(pair.Value,InteractionValues.PickupRange)) return new PickupQuery(pair.Key);
        return new PickupQuery(-1);
    }

    void ExecutePickup(PickupQuery query) { if(query.Available) CollectItem(query.Id); }

    int FindItem() => QueryPickup().Id;
    void CollectItem(int id)
    {
        if(id<3 || id>4 || Owns(id)) return;
        if(inventory==null || !inventory.Collect(id)) return;
        itemMask=inventory.ItemMask;selectedItem=id;PersistState();RefreshItems();Cue();
        itemNoticeUntil=Time.unscaledTime+3;
        itemNotice="Nakuha: "+itemNames[id];
    }
    // Chapter 3 will call this explicitly; it is intentionally not part of the Chapter 1/2 pickup path.
    internal bool GrantWetLedgerFragment()
    {
        if(inventory==null || inventory.Owns(WetLedgerFragmentId) || !inventory.Collect(WetLedgerFragmentId)) return false;
        itemMask=inventory.ItemMask; selectedItem=WetLedgerFragmentId; PersistState(); RefreshItems(); return true;
    }
    float itemNoticeUntil;
    string itemNotice="";
    void SetInventoryOpen(bool value)
    {
        inventoryOpen=value;
        Time.timeScale=value?0:1;AudioListener.pause=value;
        Lock(!value);
    }
    void DisposeInventory()
    {
        if(itemIcons!=null) foreach(var icon in itemIcons) if(icon!=null) Destroy(icon);
    }
}
