using System.Collections.Generic;
using UnityEngine;

internal sealed class TulayResidentLook
{
    public readonly string Portrait;
    public readonly int Cloth, Trim;
    readonly float height, build, faceWidth;
    readonly string style;

    TulayResidentLook(string portrait, int cloth, int trim, float height, float build, float faceWidth, string style)
    {
        Portrait=portrait;
        Cloth=cloth;
        Trim=trim;
        this.height=height;
        this.build=build;
        this.faceWidth=faceWidth;
        this.style=style;
    }

    // Secondary portraits share the same UV layout as the host rig.
    internal static readonly Dictionary<string,TulayResidentLook> Catalog = new()
    {
        ["Boby"] = new("Padang",0x347876,0xe8bd74,1.01f,1.12f,1.05f,"apron"),
        ["Tiya Sora"] = new("Bebe",0x985065,0xffdda3,1.02f,1.04f,.97f,"bun"),
        ["Tiyo Erning"] = new("Lolo_Santor",0x875336,0xe1b17a,.97f,1.06f,1.08f,"straw"),
        ["Tiya Ernlina"] = new("Lola_Puring",0x526d83,0xebdabc,.98f,1.1f,1.06f,"glasses"),
        ["Avelino"] = new("Johann",0x365f49,0xd7bc84,1.11f,1.03f,.97f,"cap"),
        ["Belinda"] = new("Danica",0xb67c47,0xffe4bd,1.08f,.97f,1.02f,"bow"),
        ["Jerson"] = new("Ivan",0x446889,0xeed9a3,1.09f,1.04f,1.05f,"band"),
        ["Jobert"] = new("Daniel",0x87473c,0xe4c885,1.05f,.95f,.96f,"swept"),
        ["Bejed"] = new("Mark",0x595574,0xcbb68a,1.03f,1.09f,1.03f,"glasses"),
        ["Bikal"] = new("Nine",0x38475b,0xe0a658,1.06f,.96f,.92f,"beard"),
        ["Mica"] = new("Cynna",0x538f89,0xffcbb6,1.07f,1.01f,.97f,"bow"),
        ["Mayet"] = new("Lola_Puring",0x98603b,0xe3d8ad,.96f,1.09f,1.07f,"scarf"),
        ["Vanessa"] = new("Danica",0x876e9a,0xf4c9d0,1.02f,1.03f,.94f,"band"),
        ["Andre"] = new("David",0x875f37,0xf0dfb5,1.04f,1.12f,1.07f,"bucket"),
        ["Gemma"] = new("Netnet",0x476657,0xe6b07e,1.04f,.96f,.94f,"bun"),
        ["Efren"] = new("Daniel",0x6a8155,0xf2dfac,1.15f,.93f,.93f,"straw"),
        ["Katsoy"] = new("David",0xc77631,0x342f32,.96f,1.02f,1.09f,"cap"),
        ["Junior"] = new("Johann",0x226e81,0xf4d07d,.96f,.92f,.96f,"band"),
        ["Lola Belen"] = new("Netnet",0x725683,0xf0c28e,.97f,.96f,1.05f,"glasses"),
        ["Lolo Kading"] = new("Sho",0x526456,0xccbb94,1.02f,1.02f,.94f,"beard"),
        ["Tiya Annie"] = new("Bebe",0xbe7849,0x66332d,1.06f,.94f,1.04f,"glasses"),
        ["Ate Aryan"] = new("Netnet",0x84465e,0xf4ddc4,1.29f,1.19f,.92f,"scarf"),
        ["Tiyo Yhe"] = new("Mark",0x59768a,0xf7dca2,.99f,1.02f,1.01f,"bucket"),
        ["Johnpaul"] = new("Johann",0x98342c,0xffdc99,1.1f,1.07f,1.01f,"jersey"),
        ["Anono"] = new("Johann",0x364172,0xfaaf45,1.13f,1.01f,.99f,"jersey"),
        ["Shat"] = new("Padang",0x417254,0xe4e6b0,1.08f,1.04f,.95f,"jersey"),
        ["Baltik"] = new("Daniel",0x643447,0xe2ce86,1.04f,1.13f,1.08f,"jersey")
    };

    internal Material ShirtSurface, FaceSurface;
    internal void Customize(Material material,bool face)
    {
        if (!face)
        {
            ShirtSurface=material;
            var color = new Color32((byte)(Cloth>>16),(byte)(Cloth>>8),(byte)Cloth,255);
            material.SetColor("_ResidentCloth",color);
            return;
        }
        FaceSurface=material;
        var model = Resources.Load<GameObject>("Characters/"+Portrait);
        foreach (var renderer in model.GetComponentsInChildren<SkinnedMeshRenderer>())
        foreach (var slot in renderer.sharedMaterials)
        {
            if (!slot || slot.name!="Face_"+Portrait) continue;
            material.SetTexture("_SecondFace",slot.mainTexture);
            material.SetVector("_Features",new Vector4(.44f+(build-1)*1.4f,
                faceWidth-1,(height-1)*.35f,0));
            return;
        }
    }

    internal void Fit(Transform actor,Transform head,TulayDetailMesh hair,TulayDetailMesh shirt,float scale)
    {
        float h=scale<.85f?1.14f:1;
        int dark=0x30241f;
        if (style=="cap" || style=="apron" || style=="bucket" || style=="straw")
        {
            int hat=style=="straw"?0xc19b5c:Cloth;
            hair.Round(0,1.736f,0,.134f*h,.077f,.14f*h,hat,.76f,16);
            hair.Round(0,1.689f,0,.136f*h,.014f,.142f*h,Trim,1,16);
            if (style=="bucket" || style=="straw")
            {
                float brim=style=="straw"?.268f:.19f;
                hair.Round(0,1.646f,0,brim,.034f,brim,hat,.135f*h/brim,20);
            }
            else hair.Round(0,1.68f,.123f*h,.112f*h,.011f,.093f,hat,-1,16);
        }
        if (style=="glasses")
        {
            foreach (int side in new[]{-1,1})
            {
                Vector3 Rim(float a) => new Vector3((side*.052f+.044f*Mathf.Cos(a))*h,
                    1.603f+.03f*Mathf.Sin(a),.113f*h);
                for (int j=0;j<14;j++) hair.Beam(Rim(j*Mathf.PI/7),Rim((j+1)*Mathf.PI/7),.005f,dark);
                hair.Beam(new Vector3(side*.096f*h,1.603f,.113f*h),new Vector3(side*.107f*h,1.60f,0),.005f,dark);
            }
            hair.Box(0,1.609f,.114f*h,.025f,.005f,.006f,dark);
        }
        if (style=="beard")
        {
            int beard=Portrait=="Sho"?0x82796c:dark;
            hair.Round(0,1.495f,.05f,.073f,.038f,.058f,beard);
            foreach (int side in new[]{-1,1})
                hair.Beam(new Vector3(0,1.558f,.109f),new Vector3(.041f*side,1.545f,.1f),.012f,beard);
        }
        if (style=="bun") hair.Round(0,1.725f,-.086f,.084f,.077f,.079f,dark);
        if (style=="bow")
            foreach (int side in new[]{-1,1})
                hair.Round(-.088f+side*.028f,1.699f,.091f,.03f,.035f,.018f,Trim);
        if (style=="band" || style=="jersey")
            hair.Round(0,1.657f,0,.119f*h,.019f,.116f*h,style=="jersey"?Cloth:Trim,1,18);
        if (style=="swept")
            for (int i=0;i<7;i++)
                hair.Beam(new Vector3(-.083f+i*.018f,1.724f,.052f),
                    new Vector3(-.038f+i*.02f,1.662f,.099f),.026f,dark);
        if (style=="apron")
        {
            shirt.Box(0,1.106f,.128f,.304f,.387f,.012f,0x374758);
            shirt.Box(0,1.06f,.139f,.201f,.102f,.01f,Cloth);
            shirt.Box(0,1.11f,.147f,.206f,.012f,.006f,Trim);
        }
        foreach (int side in new[]{-1,1})
        {
            if (style=="apron" || style=="jersey" || style=="scarf")
                shirt.Beam(new Vector3(side*.113f,1.4f,.083f),
                    new Vector3(side*(style=="apron"?.105f:0),1.276f,.137f),style=="scarf"?.052f:.018f,Trim);
            if (style=="jersey")
                shirt.Box(0,1.13f+side*.038f,.118f,.28f,.022f,.009f,Trim);
        }
        actor.localScale=Vector3.Scale(actor.localScale,new Vector3(build,height,build));
        head.localScale=Vector3.Scale(head.localScale,new Vector3(faceWidth,1,1));
    }
}
