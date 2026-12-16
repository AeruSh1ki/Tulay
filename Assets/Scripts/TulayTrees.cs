using System.Collections.Generic;
using UnityEngine;

// Replace the original crowns in the shared landscape mesh while retaining
// the river stones, garden plants, grass and distant forest.
internal static class TulayTrees
{
    enum Species { Coconut, Papaya, Mango, Banana }
    static readonly Vector3 Up = Vector3.up;

    internal static void Plant(Transform grove, Material bark, Material foliage)
    {
        if (!grove) return;
        var original = grove.Find("Coconut fronds");
        if (!original) return;
        var filter = original.GetComponent<MeshFilter>();
        if (!filter.sharedMesh.isReadable) return;

        var trunks = new List<(Transform trunk, Species kind)>();
        foreach (Transform part in grove)
        {
            var size = part.localScale;
            if (size.y < 2.4f || Mathf.Abs(size.x-size.z)>.001f) continue;
            if (Mathf.Abs(size.x-.25f)<.001f) trunks.Add((part,Species.Coconut));
            if (Mathf.Abs(size.x-.22f)<.001f) trunks.Add((part,Species.Mango));
            if (Mathf.Abs(size.x-.13f)<.001f) trunks.Add((part,Species.Papaya));
        }
        var bananas = new Dictionary<Vector2,Transform>();
        void FindBananas(Transform group)
        {
            if (!group) return;
            foreach (Transform part in group)
            {
                if ((part.localScale-new Vector3(.18f,1.8f,.18f)).sqrMagnitude>.000001f) continue;
                var pos=part.localPosition;
                bananas[new Vector2(pos.x,pos.z)]=part;
            }
        }
        FindBananas(grove);
        FindBananas(grove.parent.Find("Purok homes"));
        if (trunks.Count==0 || !RemoveCrowns(filter,bananas,trunks)) return;

        var random = new System.Random(1847);
        var sizes = new System.Random(311);
        var variants = new Dictionary<(Species,int),Transform>();
        foreach (var (trunk,kind) in trunks)
        {
            var key = (kind,random.Next(5));
            var basePoint = trunk.TransformPoint(Vector3.down*.5f);
            if (!variants.TryGetValue(key,out var model))
            {
                model = new GameObject(kind.ToString()).transform;
                model.SetParent(grove.parent,false);
                var wood = new TulayDetailMesh();
                var leaves = new TulayDetailMesh();
                int variantSeed=random.Next();
                var shape=new System.Random(variantSeed);
                var distant = new TulayDetailMesh();
                if (kind==Species.Mango) Mango(wood,leaves,distant,shape);
                else if (kind==Species.Banana)
                {
                    float angle=(float)shape.NextDouble()*6.28f;
                    Banana(wood,leaves,Vector3.zero,1,angle);
                    Banana(distant,distant,Vector3.zero,1,angle,true);
                }
                else Palm(wood,leaves,shape,kind==Species.Papaya);
                wood.Build(model,"Trunk and limbs",Vector3.zero,bark);
                leaves.Build(model,"Crown",Vector3.zero,foliage);
                if (kind==Species.Papaya || kind==Species.Coconut) Palm(distant,distant,new System.Random(variantSeed),kind==Species.Papaya,true);
                distant.Build(model,"Distant tree",Vector3.zero,foliage);
                variants.Add(key,model);
            }
            else
            {
                // Reuse both meshes. Only the source has TulayOwnedMesh lifetime hooks.
                var copy = new GameObject(kind.ToString()).transform;
                copy.SetParent(grove.parent,false);
                foreach (Transform layer in model)
                {
                    var child = new GameObject(layer.name);
                    child.transform.SetParent(copy,false);
                    child.AddComponent<MeshFilter>().sharedMesh = layer.GetComponent<MeshFilter>().sharedMesh;
                    child.AddComponent<MeshRenderer>().sharedMaterial = layer.GetComponent<MeshRenderer>().sharedMaterial;
                }
                model = copy;
            }
            model.position = basePoint;
            model.rotation = Quaternion.Euler(0,360*(float)random.NextDouble(),0);
            // Preserve the variant sequence while varying growth and crown aspect independently.
            float age = (float)random.NextDouble();
            float width = Mathf.Lerp(.73f,1.28f,age);
            float aspect = Mathf.Lerp(.85f,1.14f,(float)sizes.NextDouble());
            float height = kind switch
            {
                Species.Coconut => Mathf.Clamp(trunk.localScale.y*Mathf.Lerp(.77f,1.36f,age),5.2f,13f)/8,
                Species.Banana => Mathf.Lerp(.76f,1.43f,age),
                Species.Papaya => Mathf.Clamp(trunk.localScale.y*Mathf.Lerp(.72f,1.19f,age),2.35f,5.25f)/3.8f,
                _ => Mathf.Clamp(trunk.localScale.y*Mathf.Lerp(.82f,1.28f,age),2.35f,5.65f)/3.6f
            };
            float spread = width/TulayWorld.MapSpread;
            model.localScale = new Vector3(spread*aspect,height,spread/aspect);
            var lod = model.gameObject.AddComponent<LODGroup>();
            lod.SetLODs(new[] {
                new LOD(.10f,new Renderer[]{model.GetChild(0).GetComponent<Renderer>(),model.GetChild(1).GetComponent<Renderer>()}),
                new LOD(0,new Renderer[]{model.GetChild(2).GetComponent<Renderer>()})
            });
            lod.RecalculateBounds();
            trunk.gameObject.SetActive(false);
        }
    }

    static bool RemoveCrowns(MeshFilter filter,Dictionary<Vector2,Transform> bananas,
        List<(Transform trunk,Species kind)> trunks)
    {
        var source = filter.sharedMesh;
        var vertices = source.vertices;
        var indices = source.triangles;
        // FinishLeaves emits palm triangles before verge grass, then village
        // trees between the yard grass and the forest beyond the river.
        int palms = 0;
        while (palms<indices.Length && !(vertices[indices[palms]].z>60 && vertices[indices[palms]].y>5)) palms+=3;
        int grass = palms;
        while (grass<indices.Length && vertices[indices[grass]].y>3) grass+=3;
        int forest = indices.Length;
        while (forest>0 && vertices[indices[forest-3]].z>60) forest-=3;
        int village = forest;
        while (village>0 && vertices[indices[village-3]].y>1) village-=3;
        if (palms>=grass || grass>=village || village>=forest || forest==indices.Length) return false;
        // Each BananaPlant produces seven blades of four segments, four triangles each.
        // Only remove a crown when all seven blades start at a known stem.
        const int blade=4*4*3, crown=7*blade;
        var cuts=new List<int>();
        for(int i=0;i+crown<=village;i+=3)
        {
            var v=vertices[indices[i]];
            if(v.y<1.19f || v.y>1.86f) continue;
            var key=new Vector2(v.x,v.z);
            if(!bananas.TryGetValue(key,out var stem)) continue;
            bool match=true;
            for(int j=0;j<7;j++)
            {
                var a=vertices[indices[i+j*blade]];
                var b=vertices[indices[i+j*blade+1]];
                if(a.x!=v.x || a.z!=v.z || Mathf.Abs(b.y-a.y-.25f)>.001f) { match=false; break; }
            }
            if(!match) continue;
            cuts.Add(i);
            trunks.Add((stem,Species.Banana));
            bananas.Remove(key);
            i+=crown-3;
        }
        // Compact once, preserving the original order of grass, stones and forest.
        var kept = new List<int>(indices.Length);
        int cut=0;
        for(int i=0;i<indices.Length;)
        {
            if(i==palms) i=grass;
            else if(i==village) i=forest;
            else if(cut<cuts.Count && i==cuts[cut]) { i+=crown; cut++; }
            else kept.Add(indices[i++]);
        }
        var ground = Object.Instantiate(source);
        ground.SetTriangles(kept,0);
        ground.UploadMeshData(true);
        filter.sharedMesh = ground;
        filter.gameObject.AddComponent<TulayOwnedMesh>().Mesh = ground;
        return true;
    }

    static Vector3 Radial(float angle) => new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle));

    static void Limb(TulayDetailMesh mesh,Vector3 a,Vector3 b,float bottom,float top,int color,int sides=9)
    {
        var rotation = Quaternion.FromToRotation(Up,b-a);
        for (int i=0;i<sides;i++)
        {
            Vector3 r = rotation*Radial(i*2*Mathf.PI/sides);
            Vector3 s = rotation*Radial((i+1)*2*Mathf.PI/sides);
            mesh.Panel(a+r*bottom,b+r*top,b+s*top,a+s*bottom,color+(i%3)*0x050403,0);
        }
    }

    // Fold each blade along a high midrib so the two faces catch different light.
    static void Blade(TulayDetailMesh mesh,Vector3 origin,Vector3 tip,float width,int color)
    {
        Vector3 cross = Vector3.Cross(Up,tip-origin).normalized*width;
        Vector3 mid = Vector3.Lerp(origin,tip,.44f)+Up*width*.64f;
        Vector3 ridge = mid+Up*width*.38f;
        mesh.Triangle(origin,mid-cross,ridge,color);
        mesh.Triangle(ridge,mid-cross,tip,color);
        mesh.Triangle(origin,ridge,mid+cross,color+0x090c04);
        mesh.Triangle(ridge,tip,mid+cross,color+0x090c04);
    }

    internal static void Banana(TulayDetailMesh wood,TulayDetailMesh leaves,Vector3 origin,float scale,float angle,bool far=false)
    {
        Vector3 At(Vector3 p) => origin+p*scale;
        var lean=Radial(angle)*.15f;
        Limb(wood,origin,At(Up*1.87f+lean),.125f*scale,.063f*scale,0x948334,far?5:10);
        int steps=far?4:12;
        for(int j=0;j<12;j++)
        {
            if(far && j%3==0) continue;
            bool dry=j<4;
            float phase=angle+j*2.4f;
            var dir=Radial(phase);
            var lateral=Vector3.Cross(Up,dir);
            float lift=(j-4)/7f;
            float length=dry?.58f:1.94f-.98f*lift*lift+.18f*Mathf.Sin(phase*4);
            float h=1.28f+j*.052f;
            Vector3 Spine(float t) => At((Up+lean/1.87f)*h+dir*(length*t)+
                Up*(dry?.68f*t-1.82f*t*t:(1.82f+lift)*t-(2.36f-1.54f*lift)*t*t)
                +lateral*(.16f*t*t*Mathf.Sin(phase)));
            int green=j%3==0?0x728833:j%3==1?0x526b24:0x8b9b39;
            for(int k=0;k<steps;k++)
            {
                float a=(float)k/steps,b=(k+1f)/steps;
                Vector3 p=Spine(a),q=Spine(b);
                float rib=(far?0:.014f)*scale;
                if(!far) leaves.Panel(p-lateral*rib,q-lateral*rib,q+lateral*rib,p+lateral*rib,dry?0xe1c38b:0xb5bc59,0);
                if(!far && k==0) continue;
                for(int sign=-1;sign<=1;sign+=2)
                {
                    bool split=!far && k>2 && (k+j*3+sign)% (dry?2:5)==0;
                    Vector3 Edge(float t)
                    {
                        float width=(dry?.156f:.29f)*Mathf.Pow(Mathf.Max(0,Mathf.Sin(Mathf.PI*t)),.63f);
                        float curl=.37f+.18f*Mathf.Sin(phase+12*t)+sign*.22f*t;
                        return Spine(t)+(lateral*sign-Up*curl+dir*.14f)*width*scale;
                    }
                    Vector3 c=Edge(a),d=Edge(b);
                    if(split) c=Vector3.Lerp(c,d,.44f)-Up*(.094f*scale);
                    int col=dry?(j%2==0?0xb48a52:0xd6b77b):green;
                    if(sign<0) col-=0x0c0a05;
                    if(k%2==0) col+=0x060502;
                    leaves.Panel(p+sign*lateral*rib,q+sign*lateral*rib,d,c,col,0);
                }
            }
        }
    }

    static void Palm(TulayDetailMesh wood,TulayDetailMesh leaves,System.Random rng,bool papaya,bool far=false)
    {
        float height = papaya ? 3.8f : 8;
        float lean = papaya ? .17f : .55f+(float)rng.NextDouble();
        Vector3 Axis(float t) => new Vector3(lean*t*t,height*t,.22f*Mathf.Sin(t*3));
        int rings = far ? 5 : papaya ? 14 : 32;
        float radius = papaya ? .115f : .205f;
        float Width(float t) => radius*(1-.38f*t+.54f*Mathf.Exp(-16*t));
        for (int i=0;i<rings;i++)
        {
            float a=(float)i/rings,b=(i+1f)/rings;
            if (far)
            {
                Limb(wood,i==0 ? Up*-.26f : Axis(a),Axis(b),Width(a),Width(b),papaya?0x73764a:0x79654f,6);
                continue;
            }
            Limb(wood,i==0 ? Up*-.26f : Axis(a),Axis(b-.006f),Width(a),Width(b),papaya?0x73764a:0x79654f);
            Limb(wood,Axis(b-.006f),Axis(b),Width(b)*1.08f,Width(b),papaya?0x555b34:0x514335);
        }
        var crown=Axis(1);
        for (int i=0;!far && i<7;i++)
        {
            var fruit=crown+Radial(i*2.4f)*.2f-Up*(papaya?.22f+i*.105f:.17f+i*.039f);
            wood.Round(fruit.x,fruit.y,fruit.z,.112f,papaya?.212f:.14f,.11f,i==5?0xa88a38:0x788039,-1,7);
        }
        for (int i=0;i<(papaya?13:17);i++)
        {
            float angle=i*2.39996f+.14f*(float)rng.NextDouble();
            Vector3 d=Radial(angle),side=Radial(angle+Mathf.PI/2);
            if (papaya)
            {
                var start=crown-Up*i*.045f;
                var end=start+d*(.76f+i*.052f)+Up*(.72f-i*.087f);
                if (far)
                {
                    Blade(leaves,start,end+d*.4f,.31f,0x5b7939);
                    continue;
                }
                Limb(wood,start,end,.028f,.012f,0x819043,5);
                for (int j=-4;j<=4;j++)
                    Blade(leaves,end,end+Radial(angle+j*.49f)*(.59f-Mathf.Abs(j)*.062f)-Up*.092f,
                        .101f,i<5?0x779441:0x47682e);
                continue;
            }
            float length=1.65f+Mathf.Sin(i*.16f)*1.85f;
            float rise=3.55f-i*.22f;
            Vector3 Spine(float t) => crown+d*(length*t)+Up*(rise*t-2.4f*t*t);
            if (far)
            {
                for (int j=0;j<5;j++)
                {
                    float t=j*.2f;
                    Vector3 edge=side*(.46f*Mathf.Sin(t*Mathf.PI)+.045f);
                    Vector3 next=side*(.46f*Mathf.Sin((t+.2f)*Mathf.PI)+.045f);
                    leaves.Panel(Spine(t)-edge,Spine(t)+edge,Spine(t+.2f)+next,Spine(t+.2f)-next,
                        i>14?0x81733e:i<6?0x728a3b:0x47632f,0);
                }
                continue;
            }
            for (int j=0;j<15;j++)
            {
                float t=j/15f;
                var start=Spine(t);
                Limb(leaves,start,Spine((j+1)/15f),.046f-.038f*t,.043f-.038f*t,0x87904b,4);
                float span=.19f+.55f*Mathf.Sin(Mathf.PI*t);
                foreach (int sign in new[]{-1,1})
                {
                    var tip=start+side*sign*span+d*.38f-Up*(.18f+.22f*t+.08f*(float)rng.NextDouble());
                    Blade(leaves,start,tip,.092f,i>14?0x81733e:i<6?0x728a3b:0x47632f);
                }
            }
        }
    }

    static void Mango(TulayDetailMesh wood,TulayDetailMesh leaves,TulayDetailMesh distant,System.Random rng)
    {
        float R() => (float)rng.NextDouble();
        var fork = new Vector3(.28f,2.3f,-.14f);
        Limb(distant,Up*-.23f,fork,.37f,.19f,0x5a4532,6);
        Limb(wood,Up*-.23f,Up*.64f,.47f,.27f,0x594630);
        Limb(wood,Up*.64f,fork,.27f,.2f,0x65503a);
        for (int i=0;i<7;i++)
        {
            Vector3 d=Radial(i*2.4f);
            Limb(wood,Up*.49f,d*(.71f+R()*.56f)-Up*.09f,.19f,.035f,0x51432d,6);
            var elbow=fork+d*(.65f+R()*.57f)+Up*(.45f+R()*.76f);
            var center=i==6 ? fork+Up*2.68f : elbow+d*.65f+Up*.57f;
            Limb(distant,fork,center,.13f,.04f,0x55402c,4);
            int shade=i==6 ? 0x617d38 : i%2==0 ? 0x466831 : 0x38572c;
            distant.Round(center.x,center.y,center.z,1.64f,1.15f,1.62f,shade,-1,7);
            Limb(wood,fork,elbow,.157f,.086f,0x594532);
            for (int j=-1;j<=1;j++)
            {
                var end=elbow+Radial(i*2.4f+j*.84f)*(.62f+R()*.49f)+Up*(.31f+R()*.81f);
                if (i==6) end=fork+Up*2.68f+Radial(j*2.1f)*.61f;
                Limb(wood,elbow,end,.078f,.024f,0x655338,6);
                float radius=.67f+R()*.51f;
                // A shaded interior under irregular sprays keeps the crown dense at distance.
                var spray = new System.Random(rng.Next());
                leaves.Round(end.x,end.y,end.z,radius,.72f*radius,radius,0x304929,-1,7);
                for (int k=0;k<17;k++)
                {
                    float angle=k*2.4f+j*.57f+i*.31f;
                    float y=(float)spray.NextDouble()*1.8f-.76f;
                    var outward=Radial(angle)*Mathf.Sqrt(Mathf.Max(0,1-y*y));
                    var basePoint=end+(outward*.81f+Up*y*.6f)*radius;
                    var shoot=basePoint+Radial(angle)*.36f+Up*(.25f+y*.19f);
                    int tint=y>.46f?0x688436:y<-.22f?0x38592e:0x506e31;
                    if (i==6 && y>0) tint+=0x101006;
                    if (k==0 && j==0 && i<5)
                    {
                        var fruit=end-Up*radius*.72f;
                        wood.Round(fruit.x,fruit.y,fruit.z,.058f,.096f,.057f,0xb19737,-1,6);
                        wood.Round(fruit.x+.08f,fruit.y+.04f,fruit.z,.053f,.091f,.054f,0x929532,-1,6);
                    }
                    for (int n=-1;n<=1;n++)
                        Blade(leaves,basePoint,shoot+Radial(angle+n*.98f)*.31f-Up*(.15f+(float)spray.NextDouble()*.29f),.15f,tint);
                }
            }
        }
    }
}
