using UnityEngine;
using System.Collections.Generic;

public partial class TulayGame
{
    const string InventoryKey="Tulay.Chapter1.Items";
    const int InitialItems=7;
    int itemMask=InitialItems, selectedItem;
    bool inventoryOpen;
    readonly string[] itemNames={"Flashlight","Telepono","Pitaka","Lumang larawan","Nakatuping sulat"};
    readonly string[] itemDescriptions={
        "Ilaw na dala ni Mark. Pindutin ang F sa gabi para buksan o patayin.",
        "Telepono ni Mark. Wala pang bagong mensahe.",
        "Pitaka ni Mark, kasama ang pamasahe niya pauwi.",
        "Isang lumang larawan ng magkakaibigan sa tabi ng tulay.",
        "May nakasulat: ‘Huwag kang tatawid kapag tinawag ka ng ilog.’"
    };
    readonly Dictionary<int,GameObject> itemObjects=new Dictionary<int,GameObject>();
    readonly Dictionary<int,BoxCollider> itemTargets=new Dictionary<int,BoxCollider>();
    Texture2D[] itemIcons;
    bool Owns(int id) => (itemMask & (1<<id))!=0;

    void LoadInventory(bool resume)
    {
        itemMask=resume?PlayerPrefs.GetInt(InventoryKey,InitialItems)|InitialItems:InitialItems;
        itemMask &= 31;
        selectedItem=0;
        SaveInventory();
        RefreshItems();
    }
    void SaveInventory()
    {
        PlayerPrefs.SetInt(InventoryKey,itemMask);PlayerPrefs.Save();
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
            Vector3 pos=id==3?Bebe+new Vector3(-4.05f,.65f,-3.65f):
                Grandparents+new Vector3(-1.2f,.96f,1.8f);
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
    int FindItem()
    {
        foreach(var pair in itemTargets)
            if(pair.Value.gameObject.activeInHierarchy && LookingAt(pair.Value,2.6f)) return pair.Key;
        return -1;
    }
    void CollectItem(int id)
    {
        if(id<3 || id>4 || Owns(id)) return;
        itemMask|=1<<id;selectedItem=id;SaveInventory();RefreshItems();Cue();
        itemNoticeUntil=Time.unscaledTime+3;
        itemNotice="Nakuha: "+itemNames[id];
    }
    float itemNoticeUntil;
    string itemNotice="";
    void SetInventoryOpen(bool value)
    {
        inventoryOpen=value;
        Time.timeScale=value?0:1;AudioListener.pause=value;
        Lock(!value);
    }
    void DrawInventory(float w,float h)
    {
        GUI.color=new Color(.025f,.035f,.035f,.97f);
        GUI.DrawTexture(new Rect(0,0,w,h),shade);GUI.color=Color.white;
        if(itemIcons==null) itemIcons=TulayInventoryIcons.Create();
        GUI.DrawTexture(new Rect(78,33,75,75),itemIcons[5],ScaleMode.ScaleToFit);
        GUI.Label(new Rect(155,38,455,65),"BAG NI MARK",heading);
        GUI.Label(new Rect(80,105,570,25),"Mga gamit  /  Tab o Esc para isara",small);
        for(int slot=0;slot<6;slot++)
        {
            int x=80+(slot%3)*185,y=150+(slot/3)*210;
            bool owned=slot<itemNames.Length && Owns(slot);
            GUI.color=slot==selectedItem && owned?new Color(.42f,.38f,.24f):new Color(.13f,.16f,.15f);
            GUI.DrawTexture(new Rect(x,y,170,195),shade);GUI.color=Color.white;
            if(owned)
            {
                GUI.DrawTexture(new Rect(x+27,y+10,116,116),itemIcons[slot],ScaleMode.ScaleToFit);
                if(GUI.Button(new Rect(x+8,y+141,154,43),itemNames[slot],button)) selectedItem=slot;
                if(GUI.Button(new Rect(x+20,y+12,130,120),GUIContent.none,GUIStyle.none)) selectedItem=slot;
            }
            else GUI.Label(new Rect(x,y+75,170,35),"Walang laman",center);
        }
        GUI.Label(new Rect(665,155,520,50),itemNames[selectedItem],heading);
        GUI.DrawTexture(new Rect(840,210,150,150),itemIcons[selectedItem],ScaleMode.ScaleToFit);
        GUI.Label(new Rect(690,385,475,130),itemDescriptions[selectedItem],body);
        if(selectedItem==0)
        {
            bool enabled=night;
            GUI.enabled=enabled;
            if(GUI.Button(new Rect(805,525,250,42),flashlightOn?"Patayin ang ilaw":"Buksan ang ilaw",button))
            {
                flashlightOn=!flashlightOn;ApplyLightingProfile();SetInventoryOpen(false);Cue();
            }
            GUI.enabled=true;
            if(!enabled) GUI.Label(new Rect(690,575,460,30),"Magagamit sa gabi.",center);
        }
        if(GUI.Button(new Rect(875,640,210,40),"Isara ang bag",button)) SetInventoryOpen(false);
    }
    void DisposeInventory()
    {
        if(itemIcons!=null) foreach(var icon in itemIcons) if(icon!=null) Destroy(icon);
    }
}
