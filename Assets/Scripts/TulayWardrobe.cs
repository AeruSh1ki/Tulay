using System.Collections.Generic;
using UnityEngine;

// All fittings are in the same 1.75 m reference pose as build_characters.py.
// Bind them in the rest pose, before the sitting and idle animations move the joints.
internal sealed class TulayWardrobe
{
    readonly Dictionary<Material,Material> fabrics = new();
    public readonly Material Paint = new Material(Resources.Load<Shader>("TulayPaint"));

    readonly List<Material> residentMaterials = new();

    public void Dispose()
    {
        foreach (var fabric in fabrics.Values) Object.Destroy(fabric);
        foreach (var material in residentMaterials) Object.Destroy(material);
        Object.Destroy(Paint);
    }

    static int ShirtColor(string name) => name switch
        {
            "Lolo_Santor" => 0xb5a78b, "Lola_Puring" => 0xb09b80, "Bebe" => 0x939398,
            "Netnet" => 0x915847, "Sho" => 0x626445, "Padang" => 0x536075,
            "Johann" => 0x754447, "Ivan" => 0xa78642, "Cynna" => 0x8e748c,
            "Daniel" => 0x53677a, "David" => 0x995744, "Danica" => 0x69856d, _ => 0x385a60
        };

    public void Fit(Transform actor, Transform head, Transform chest, Transform shoulder, TulayResidentLook look)
    {
        if (head == null || chest == null || shoulder == null) return;
        string name = actor.name;
        foreach (var renderer in actor.GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            var slots = renderer.sharedMaterials;
            for (int i=0; i<slots.Length; i++)
            {
                var source = slots[i];
                if (source == null || source.mainTexture == null) continue;
                if (!fabrics.TryGetValue(source,out var surface))
                {
                    bool portrait = source.name.StartsWith("Face_");
                    surface = new Material(Paint) {name = source.name, mainTexture = source.mainTexture};
                    surface.EnableKeyword(portrait ? "PORTRAIT" : "FABRIC");
                    if (portrait) surface.SetColor("_Skin",new Color(.61f,.405f,.297f));
                    fabrics.Add(source,surface);
                }
                if (look != null && (source.name.StartsWith("Face_") ||
                    source.name == "Color_" + ShirtColor(name).ToString("x6")))
                {
                    surface = new Material(surface);
                    residentMaterials.Add(surface);
                    look.Customize(surface,source.name.StartsWith("Face_"));
                }
                slots[i] = surface;
            }
            renderer.sharedMaterials = slots;
        }
        float scale = actor.InverseTransformPoint(head.position).y/1.5f;
        float width = actor.InverseTransformPoint(shoulder.position).x/(scale*.195f);
        void FitPiece(TulayDetailMesh piece, string label, Transform joint)
        {
            var t = piece.Build(actor,label,Vector3.zero,Paint);
            t.localScale = Vector3.one*scale;
            t.SetParent(joint,true);
        }

        var shirt = new TulayDetailMesh();
        bool child = scale < .85f;
        bool floral = name is "Lola_Puring" or "Cynna" or "Danica";
        bool formal = name is "Bebe" or "Netnet" or "Lolo_Santor" or "Sho";
        int cloth = look?.Cloth ?? ShirtColor(name);
        for(int s=-1;s<=1;s+=2)
            shirt.Round(.181f*s*width,1.354f,0,.065f*width,.051f,.064f,cloth,-1,12);
        int piping = name switch
        {
            "Bebe" => 0x35465c, "Netnet" => 0xf2c497, "Lolo_Santor" => 0x654334,
            "Lola_Puring" => 0x794551, "Johann" => 0xf1c988, "Sho" => 0xd8c593,
            "David" => 0x7a392f, "Daniel" => 0xb7c5c1, _ => 0xf0ddac
        };
        if (look!=null) piping=look.Trim;
        shirt.Round(0,1.416f,0,.103f*width,.012f,.088f,piping,.88f,16);
        if (formal)
        {
            for (int s=-1; s<=1; s+=2)
            {
                var point = new Vector3(s*.065f,1.319f,.127f);
                shirt.Beam(new Vector3(s*.025f,1.428f,.103f),point,.006f,piping);
                shirt.Beam(new Vector3(s*.13f,1.401f,.092f),point,.006f,piping);
            }
            shirt.Box(0,1.207f,.111f,.02f,.242f,.007f,piping);
            for (int i=0;i<3;i++) shirt.Round(0,1.12f+i*.09f,.119f,.007f,.007f,.004f,0xf5deaf,1,6);
            // Pocket and the teacher's clipped pen.
            shirt.Box(-.094f,1.233f,.099f,.088f,.078f,.008f,piping,-18);
            shirt.Box(-.094f,1.276f,.101f,.09f,.008f,.009f,0xe7d4b3,-18);
            if (name == "Bebe") shirt.Box(-.075f,1.285f,.115f,.009f,.053f,.008f,0x28354e);
        }
        else if (floral)
        {
            for (int i=0; i<9; i++)
            {
                float x = (i%3-1)*.104f + (i/3%2==0 ? .024f : -.012f);
                float y = 1.06f+(i/3)*.136f+.02f*Mathf.Sin(i*4);
                float z = .116f-.017f*Mathf.Abs(x/.11f);
                for (int k=0;k<5;k++)
                {
                    float a = k*1.257f;
                    shirt.Round(x+.011f*Mathf.Cos(a),y+.011f*Mathf.Sin(a),z,.009f,.009f,.004f,
                        i%2==0?piping:0xedbb93,1,5);
                }
                shirt.Round(x,y,z+.004f,.006f,.006f,.005f,0xc4863a,1,5);
            }
            if (name == "Lola_Puring")
            {
                for (int s=-1;s<=1;s+=2)
                    shirt.Beam(new Vector3(s*.085f,1.41f,.107f),new Vector3(0,1.297f,.123f),.004f,0xe8be70);
                shirt.Round(0,1.29f,.125f,.014f,.019f,.006f,0xe1b461);
            }
        }
        else if (name == "Johann")
        {
            // A faded track jersey with a sewn number 07.
            for (int s=-1;s<=1;s+=2)
            {
                shirt.Beam(new Vector3(.16f*s,1.37f,.078f),new Vector3(0,1.295f,.12f),.02f,piping);
                shirt.Beam(new Vector3(.16f*s,1.34f,.078f),new Vector3(0,1.265f,.12f),.007f,0xf1e4c9);
                shirt.Box(.038f+s*.022f,1.181f,.112f,.012f,.09f,.007f,piping);
                shirt.Box(.038f,1.181f+s*.045f,.112f,.054f,.012f,.007f,piping);
            }
            shirt.Box(-.038f,1.226f,.112f,.056f,.012f,.007f,piping);
            shirt.Beam(new Vector3(-.06f,1.224f,.112f),new Vector3(-.02f,1.133f,.112f),.013f,piping);
        }
        else if (name!="Mark")
        {
            shirt.Round(-.08f,1.29f,.108f,.031f,.031f,.008f,piping,1,8);
            shirt.Box(-.08f,1.29f,.119f,.055f,.012f,.005f,0x474844);
        }


        var hair = new TulayDetailMesh();
        float ear = child ? .127f : .108f;
        if (floral || name is "Bebe" or "Netnet")
        {
            foreach (int side in new[]{-1,1})
                hair.Round(side*ear,1.553f,.025f,.01f,.015f,.009f,0xffcf80);
            if (child)
            {
                for (int i=-1;i<=1;i+=2)
                    hair.Round(.09f+i*.018f,1.681f,.078f,.023f,.017f,.015f,piping);
                hair.Round(.09f,1.68f,.091f,.012f,.014f,.012f,0xad4545);
            }
            else
                for (int i=0;i<2;i++) hair.Beam(new Vector3(.087f,1.66f+i*.012f,.064f),
                    new Vector3(.104f,1.676f+i*.012f,.004f),.006f,piping);
        }
        else
        {
            // Offset the part and silhouette for each cousin.
            bool gray = name == "Lolo_Santor";
            int side = name is "Johann" or "Daniel" or "Lolo_Santor" ? -1 : 1;
            for (int i=0;i<5;i++)
            {
                float x = (i-2)*.034f*side;
                float y = 1.70f-.009f*Mathf.Abs(i-2);
                hair.Round(x,y,.064f-.009f*Mathf.Abs(i-2),.039f,.044f,.039f,gray ? 0x77716a : 0x241e19,-1,8);
                if (!gray) hair.Triangle(new Vector3(x-.024f,y,.091f),new Vector3(x+.022f,y,.091f),
                    new Vector3(x+.026f*side,1.634f+.011f*(i%3),.101f-.007f*Mathf.Abs(i-2)),0x241c18);
            }
        }
        look?.Fit(actor,head,hair,shirt,scale);
        FitPiece(shirt,"Stitching",chest);
        FitPiece(hair,"Hair and accessories",head);
    }
}
