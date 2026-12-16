using UnityEngine;

public partial class TulayGame
{
    void AddSpillwayVegetation()
    {
        var tree = new TulayDetailMesh();
        var random = new System.Random(819);
        Vector3 crown = new Vector3(.33f, 3.35f, .12f);
        Bark(tree, Vector3.down * .1f, new Vector3(-.38f, 1.55f, 0), .62f, .39f);
        Bark(tree, new Vector3(-.38f, 1.55f, 0), crown, .40f, .26f);
        for (int i = 0; i < 13; i++)
        {
            float angle = i * 2.4f;
            var direction = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle));
            Vector3 bend = direction * (1.05f + .15f * (i % 3)) + Vector3.up * .21f;
            Bark(tree, new Vector3(-.15f, .61f, 0), bend, .24f, .105f);
            var sideways=Vector3.Cross(direction,Vector3.up);
            var tip=direction*(1.93f+.24f*(i%4))+sideways*.42f-Vector3.up*.055f;
            Bark(tree,bend,tip,.126f,.024f);
            Bark(tree,bend,direction*1.84f-sideways*.38f-Vector3.up*.035f,.078f,.009f);
        }
        for (int i = 0; i < 6; i++)
        {
            float angle = i * 2.4f;
            Vector3 direction = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle));
            Vector3 basePoint = Vector3.Lerp(new Vector3(-.38f, 1.55f, 0), crown, .50f + .10f * i);
            Fork(tree, random, basePoint, direction + Vector3.up * (.4f + .13f * i), 1.68f + .35f * (i % 3), .235f, 5);
        }
        Vector3 treeSite = TulayWorld.MapPosition(new Vector3(72, 0, 37));
        var root = tree.Build(transform, "Mossy wayside tree", treeSite, treeBark);
        Solid(root, new Vector3(0, .95f, 0), new Vector3(1.05f, 1.9f, 1.05f));

        var grove = new TulayDetailMesh();
        TulayTrees.Banana(grove, grove, new Vector3(-1.75f, 0, .7f), 1.12f, 1.1f);
        TulayTrees.Banana(grove, grove, Vector3.zero, .87f, 2.5f);
        TulayTrees.Banana(grove, grove, new Vector3(1.45f, 0, 1.1f), 1.32f, .3f);
        TulayTrees.Banana(grove, grove, new Vector3(.1f, 0, 2.2f), .68f, 3.5f);
        grove.Build(transform, "Wayside banana clump", TulayWorld.MapPosition(new Vector3(69, 0, 36)), canopy);
    }

    // Fluted wood with an irregular centreline and moss along upward-facing ridges.
    static void Bark(TulayDetailMesh mesh,Vector3 start,Vector3 end,float bottom,float top)
    {
        Vector3 axis=(end-start).normalized;
        var across=Vector3.Cross(axis,Mathf.Abs(axis.z)>.9f?Vector3.right:Vector3.forward).normalized;
        var around=Vector3.Cross(axis,across);
        float phase=start.x*3+start.z*5+end.y;
        int sides=bottom>.3f?28:bottom>.08f?14:6;
        float bend=Mathf.Min(bottom*.74f,Vector3.Distance(start,end)*.14f);
        mesh.Grid(sides,sides>6?10:4,(u,t)=>
        {
            float arc=Mathf.Sin(t*Mathf.PI);
            float wave=Mathf.Sin(phase+6*t);
            Vector3 center=Vector3.Lerp(start,end,t)+arc*bend*(wave*across+.65f*around);
            float a=u*2*Mathf.PI;
            float angle=a+.83f*t+.18f*wave;
            Vector3 radial=across*Mathf.Cos(angle)+around*Mathf.Sin(angle);
            float ridge=.16f*Mathf.Sin(5*a+phase)+.09f*Mathf.Cos(3*a+4*t);
            float radius=Mathf.Lerp(bottom,top,t)*(1+ridge+.08f*arc);
            Vector3 point=center+radius*radial;
            float stain=Mathf.PerlinNoise(point.x*2+point.y,point.z*2+point.y*.7f);
            float moss=bottom>.07f?Mathf.SmoothStep(0,1,5*(stain+.22f*radial.y-.51f)):0;
            Color32 bark=Color32.Lerp(new Color32(57,43,32,0),new Color32(142,123,95,0),.48f+ridge*1.8f);
            Color32 green=Color32.Lerp(new Color32(61,65,24,0),new Color32(135,145,49,0),stain);
            return (point,Color32.Lerp(bark,green,moss));
        });
    }

    static void Fork(TulayDetailMesh mesh,System.Random random,Vector3 start,Vector3 direction,
        float length,float radius,int depth)
    {
        Vector3 end=start+direction.normalized*length;
        Bark(mesh,start,end,radius,depth==0?.002f:radius*.66f);
        if(depth==0) return;
        float turn=(random.Next(2)==0?-1:1)*(19+random.Next(32));
        Vector3 next=Quaternion.Euler(0,turn,0)*direction.normalized;
        next.y=Mathf.Clamp(next.y+random.Next(-38,44)*.01f,-.25f,.96f);
        Fork(mesh,random,end,next,length*.73f,radius*.69f,depth-1);
        Vector3 side=Quaternion.Euler(0,-turn*1.65f,0)*direction.normalized;
        side.y=random.Next(-16,97)*.01f;
        Fork(mesh,random,end,side,length*.57f,radius*.46f,depth-1);
    }

    void AddBedroomProps(Vector3 origin)
    {
        var props = new TulayDetailMesh();
        const int wood = 0x614b37, edge = 0x80674e, panel = 0x75543a;
        const float shelfX = -.25f, back = 4.54f;
        props.Box(shelfX, 1.15f, back, 1.15f, 2f, .07f, wood);
        foreach (float side in new[] { -.55f, .55f })
            props.Box(shelfX + side, 1.15f, 4.31f, .085f, 1.99f, .47f, wood);
        for (int i = 0; i <= 4; i++)
            props.Box(shelfX, .19f + .485f * i, 4.3f, 1.22f, .07f, .51f, edge);
        int[] covers = { 0x5a5749, 0x784839, 0x79734e, 0x415453 };
        for (int i = 0; i < 9; i++)
        {
            float x = shelfX - .44f + i * .103f;
            float h = .19f + .035f * (i % 4);
            float y = .71f + h * .5f;
            props.Box(x, y, 4.21f, .086f, h, .22f, covers[i % covers.Length]);
            props.Box(x, y - .015f, 4.095f, .054f, .018f, .012f, 0xb29a73);
        }
        props.Box(shelfX + .18f, 1.27f, 4.29f, .42f, .15f, .32f, 0x725745);
        props.Box(shelfX + .18f, 1.35f, 4.29f, .45f, .038f, .34f, edge);

        const float wardrobeX = -3.8f;
        props.Box(wardrobeX, 1.22f, 4.25f, 1.32f, 2.1f, .74f, wood);
        props.Box(wardrobeX, 2.29f, 4.23f, 1.42f, .09f, .81f, edge);
        foreach (float side in new[] { -1f, 1f })
        {
            props.Box(wardrobeX + side * .32f, 1.48f, 3.856f, .61f, 1.47f, .06f, panel);
            props.Box(wardrobeX + side * .32f, 1.48f, 3.815f, .46f, 1.25f, .043f, edge);
            props.Box(wardrobeX + side * .11f, 1.29f, 3.777f, .042f, .15f, .045f, 0x322c25);
        }
        for (int i = 0; i < 2; i++)
        {
            float y = .39f + .25f * i;
            props.Box(wardrobeX, y, 3.84f, 1.24f, .225f, .078f, panel);
            props.Box(wardrobeX, y, 3.775f, .19f, .037f, .06f, 0x322c25);
        }

        const float tv = 1.45f;
        props.Box(tv, .44f, 4.23f, 1.22f, .55f, .64f, panel);
        props.Box(tv, .47f, 3.9f, 1.08f, .33f, .035f, 0x47362b);
        props.Box(tv, .98f, 4.24f, .8f, .5f, .53f, 0x302c27);
        props.Box(tv - .085f, .99f, 3.962f, .59f, .382f, .05f, 0x45443c);
        props.Box(tv - .085f, .99f, 3.929f, .535f, .322f, .036f, 0x66665a);
        for (int i = 0; i < 5; i++)
            props.Box(tv + .309f, .89f + i * .03f, 3.961f, .091f, .009f, .013f, 0x191b18);
        props.Round(tv + .31f, 1.11f, 3.949f, .029f, .029f, .024f, 0x887b61);

        // Unbranded electronics and a guitar beside the television stand.
        props.Box(tv + .46f, .75f, 4.26f, .26f, .072f, .26f, 0x81796b);
        props.Box(tv + .46f, .796f, 4.26f, .118f, .019f, .12f, 0x5f594f);
        props.Box(tv + .41f, .821f, 4.19f, .129f, .028f, .074f, 0x323638);
        props.Box(2.28f, .38f, 4.26f, .38f, .42f, .35f, 0x302e28);
        props.Box(2.28f, .35f, 4.075f, .325f, .29f, .028f, 0x726d5a);
        for (int i = 0; i < 7; i++)
            props.Box(2.28f, .235f + .038f * i, 4.054f, .317f, .009f, .014f, 0x4c4a40);
        for (int i = 0; i < 4; i++)
            props.Round(2.164f + i * .06f, .542f, 4.063f, .012f, .012f, .017f, 0xae9d7d);

        props.Round(.52f, .36f, 4.27f, .148f, .196f, .052f, 0x413932);
        props.Round(.58f, .5f, 4.29f, .109f, .144f, .043f, 0x413932);
        Vector3 neckBase = new Vector3(.577f, .49f, 4.238f);
        Vector3 neckTop = new Vector3(.735f, 1.17f, 4.45f);
        props.Beam(neckBase, neckTop, .052f, 0x866b48);
        props.Beam(neckTop, neckTop + new Vector3(.026f, .115f, .035f), .077f, 0xb3976c);
        props.Box(.556f, .46f, 4.215f, .075f, .096f, .018f, 0xc3b69a);
        for (int i = -1; i <= 1; i++)
        {
            Vector3 offset = new Vector3(i * .012f, 0, -.032f);
            props.Beam(new Vector3(.523f, .36f, 4.238f) + offset, neckTop + offset, .0025f, 0xd6c7a8);
        }

        var root = props.Build(transform, "Santor • mga libro at lumang telebisyon", origin, wardrobe.Paint);
        Solid(root, new Vector3(shelfX, 1.15f, 4.3f), new Vector3(1.22f, 2, .51f));
        Solid(root, new Vector3(wardrobeX, 1.2f, 4.23f), new Vector3(1.42f, 2.18f, .81f));
        Solid(root, new Vector3(tv, .45f, 4.23f), new Vector3(1.22f, .56f, .66f));
    }
}
