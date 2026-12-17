using System.Collections.Generic;
using UnityEngine;

public partial class TulayGame
{
    readonly Dictionary<string,(int cloth,float height,float width,float skin)> variants=new()
    {
        ["Boby"]=(0x3c7f84,0.98f,1.015f,0.96f),
        ["Tiya Sora"]=(0x804975,1.02f,0.985f,1.03f),
        ["Tiyo Erning"]=(0x8f5d2d,1.01f,0.99f,0.98f),
        ["Tiya Ernlina"]=(0x4b7e8b,0.99f,1.01f,1.02f),
        ["Avelino"]=(0x3c5042,0.98f,1.015f,1.04f),
        ["Belinda"]=(0xd38350,1.02f,0.985f,0.96f),
        ["Jerson"]=(0x395f9f,1.01f,0.99f,1.03f),
        ["Jobert"]=(0x8f5032,0.99f,1.01f,0.98f),
        ["Bejed"]=(0x51637b,0.98f,1.015f,1.02f),
        ["Bikal"]=(0x3f3c53,1.02f,0.985f,1.04f),
        ["Mica"]=(0x609899,1.01f,0.99f,0.96f),
        ["Mayet"]=(0x805744,0.99f,1.01f,1.03f),
        ["Vanessa"]=(0x8f7b81,0.98f,1.015f,0.98f),
        ["Andre"]=(0x7b6e3a,1.02f,0.985f,1.02f),
        ["Gemma"]=(0x50564f,1.01f,0.99f,1.04f),
        ["Efren"]=(0x7b895f,0.99f,1.01f,0.96f),
        ["Katsoy"]=(0xa76b39,0.98f,1.015f,1.03f),
        ["Junior"]=(0x247b6c,1.02f,0.985f,0.98f),
        ["Lola Belen"]=(0x68648b,1.01f,0.99f,1.02f),
        ["Lolo Kading"]=(0x5c544e,0.99f,1.01f,1.04f),
        ["Tiya Annie"]=(0xdc7f52,0.98f,1.015f,0.96f),
        ["Ate Aryan"]=(0x6f406d,1.02f,0.985f,1.03f),
        ["Tiyo Yhe"]=(0x5e8474,1.01f,0.99f,0.98f),
        ["Johnpaul"]=(0x8a3c2f,0.99f,1.01f,1.02f),
        ["Anono"]=(0x3c3768,0.98f,1.015f,1.04f),
        ["Shat"]=(0x4b795e,1.02f,0.985f,0.96f),
        ["Baltik"]=(0x542f52,1.01f,0.99f,1.03f),
    };
    readonly Dictionary<string,(Transform body,Vector3 scale,Material shirt,Material face)> outfits=new();

    void TrackOutfit(string label,Transform body,TulayResidentLook look)
    {
        outfits[label]=(body,body.localScale,look.ShirtSurface,look.FaceSurface);
        if(Option("Variety")) ApplyOutfit(label,true);
    }

    void ApplyOutfit(string label,bool enabled)
    {
        if(!variants.TryGetValue(label,out var v)) return;
        var outfit=outfits[label];
        if(!outfit.body) return;
        outfit.body.localScale=enabled?Vector3.Scale(outfit.scale,new Vector3(v.width,v.height,v.width)):outfit.scale;
        int rgb=enabled?v.cloth:TulayResidentLook.Catalog[label].Cloth;
        if(outfit.shirt) outfit.shirt.SetColor("_ResidentCloth",new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255));
        float tone=enabled?v.skin:1;
        if(outfit.face) outfit.face.SetColor("_Skin",new Color(.61f*tone,.405f*tone,.297f*tone));
    }

    partial void DrawCharacterOption()
    {
        bool varied=Option("Variety");
        if(!ActionButton(435,"Pagkakaiba ng mga tao: "+(varied?"Pinahusay":"Orihinal"),false,350,580)) return;
        Remember("Variety",varied?0:1);
        foreach(var label in outfits.Keys) ApplyOutfit(label,!varied);
    }
}
