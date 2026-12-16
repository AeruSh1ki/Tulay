using UnityEngine;

public partial class TulayGame
{
    const float BankScale=TulayWorld.MapSpread, BankY=TulayWorld.DryingHeight;
    const float BankFront=TulayWorld.DryingFront*BankScale, BankBack=TulayWorld.DryingBack*BankScale;
    const int StairCount=15;
    const float StairRun=StairCount*.34f;
    static readonly float[] StairSites={-46,-12,18};
    GameObject palayCover, exposedPalay;

    // World-space inclined boxes avoid skew from the village's horizontal scale.
    Transform BankRamp(string label,Vector3 start,Vector3 end,float width,float thickness)
    {
        var ramp=new GameObject(label).transform;
        ramp.SetParent(transform,false);
        ramp.SetPositionAndRotation((start+end)*.5f,Quaternion.FromToRotation(Vector3.forward,(end-start).normalized));
        Solid(ramp,Vector3.down*(thickness*.5f),new Vector3(width,thickness,(end-start).magnitude));
        return ramp;
    }

    void DressRiprap()
    {
        var river=world.transform.Find("Nagas Bridge and river");
        const float west=-114.5f*BankScale, east=53.5f*BankScale;
        const float toe=TulayWorld.RiprapToe*BankScale;
        float center=(west+east)*.5f;
        foreach(Transform part in river)
            if(part.name=="Village riprap slope") part.GetComponent<BoxCollider>().enabled=false;
        BankRamp("Riprap • river face",new Vector3(center,BankY,BankBack),
            new Vector3(center,-.15f,toe),east-west,3.8f);

        var detail=new TulayDetailMesh();
        detail.Triangle(new Vector3(west,-.18f,BankBack),new Vector3(west,-.15f,toe),
            new Vector3(west,BankY,BankBack),0x77786a);
        for(int i=0;i<28;i++)
        {
            float x=west+i*6*BankScale;
            // Cast panel joints, weathered coping and weep holes.
            detail.Box(x,BankY+.002f,(BankFront+BankBack)/2,.023f,.006f,BankBack-BankFront,0x575851);
            detail.Box(x,BankY/2,BankFront-.004f,.025f,BankY,.012f,0x52564e);
            detail.Box(x+3*BankScale,BankY-.14f,BankFront-.025f,6*BankScale,.22f,.06f,0x99988b);
            for(int j=0;j<3;j++)
            {
                float drain=x+(1+2*j)*BankScale;
                detail.Box(drain,.48f,BankFront-.012f,.19f,.14f,.035f,0x41463a);
                detail.Box(drain,.18f,BankFront-.006f,.14f,.47f,.015f,0x5c644c);
            }
        }
        foreach(float site in StairSites) BankStairs(detail,site*BankScale);
        detail.Build(transform,"Riprap • hagdan at paagusan",Vector3.zero,wardrobe.Paint);
        LayPalay();
    }

    void BankStairs(TulayDetailMesh mesh,float x)
    {
        const float ground=-.145f, tread=StairRun/StairCount, rise=(BankY-ground)/StairCount;
        const float width=2.6f, start=BankFront-StairRun;
        // A single walking surface smooths the short risers in both directions.
        var low=new Vector3(x,ground,start-tread/2);
        var high=new Vector3(x,BankY,BankFront);
        var ramp=BankRamp("Hagdan • village steps",low,high,width,3.3f);
        for(int i=0;i<StairCount;i++)
        {
            float height=(i+1)*rise;
            float z=start+(i+.5f)*tread;
            mesh.Box(x,ground+height*.5f,z,width,height,tread,i%2==0?0x969685:0x939181);
            mesh.Box(x,ground+height-.021f,z-tread/2,width,.042f,.04f,0xbcb7a3);
        }
        foreach(int side in new[]{-1,1})
        {
            var offset=new Vector3(side*(width/2-.09f),.88f,0);
            Vector3 At(float t) => Vector3.Lerp(low,high,t)+offset;
            for(int i=0;i<4;i++)
            {
                var p=At(.08f+i*.3f);
                mesh.Beam(p-Vector3.up*1.08f,p,.07f,0x5d5444);
            }
            mesh.Beam(At(.04f),At(1),.078f,0x9b6844);
            mesh.Beam(At(.04f)-Vector3.up*.43f,At(1)-Vector3.up*.43f,.04f,0x65584a);
            Solid(ramp,new Vector3(offset.x,.4f,0),new Vector3(.09f,.88f,Vector3.Distance(low,high)));
        }
    }

    void UpdatePalayCover()
    {
        bool cover=night || showers || rainAmount>0;
        if(!palayCover || palayCover.activeSelf==cover) return;
        palayCover.SetActive(cover);
        exposedPalay.SetActive(!cover);
    }

    void LayPalay()
    {
        var tools=new TulayDetailMesh();
        var harvest=new TulayDetailMesh();
        var origin=Vector3.up*BankY;
        var covers=new TulayDetailMesh();
        var rng=new System.Random(2017);
        float Roll() => (float)rng.NextDouble();
        const float z=BankBack-1.28f;
        // Leave the village edge open for walking and the top of every flight clear.
        foreach(float site in StairSites)
        foreach(int side in new[]{-1,1})
        {
            float x=site*BankScale+side*(5.4f+Roll());
            int tarp=side<0?0x267d91:0x34629b;
            tools.Box(x,.009f,z,5.6f,.018f,2.12f,tarp);
            // Shallow alternating ridges left by the wooden rake.
            harvest.Grid(48,16,(u,v)=>{
                float ripple=Mathf.Cos(u*48*Mathf.PI+v*.77f);
                float edge=Mathf.Min(Mathf.Min(u,1-u),Mathf.Min(v,1-v));
                float y=.021f+Mathf.Clamp01(edge*35)*(.035f+.014f*ripple+.012f*Roll());
                var p=new Vector3(x+(u-.5f)*5.31f+.052f*Roll(),y,z+(.5f-v)*1.91f+.048f*Roll());
                int shade=(int)(Roll()*19+12*ripple);
                return (p,new Color32((byte)(221+shade),(byte)(172+shade),(byte)(71+shade),0));
            });
            // Fold a blue sheet over the harvest during showers and overnight.
            covers.Grid(12,6,(u,v)=>{
                float edge=Mathf.Min(Mathf.Min(u,1-u),Mathf.Min(v,1-v));
                float y=.02f+Mathf.Clamp01(edge*13)*(.075f+Roll()*.036f);
                var p=new Vector3(x+(u-.5f)*5.6f,y,z+(.5f-v)*2.12f);
                return (p,new Color32(55,(byte)(112+Roll()*24),166,0));
            });
            foreach(int dx in new[]{-1,1})
            foreach(int dz in new[]{-1,1})
                tools.Round(x+dx*2.72f,.053f,z+dz*.99f,.12f,.066f,.083f,0x777260,-1,6);

            // Tied sacks and a wooden palay rake at the river edge.
            float end=x+side*3.23f;
            Solid(transform,new Vector3(end,BankY+.38f,z+.28f),new Vector3(.54f,.76f,1.06f));
            for(int j=0;j<2;j++)
            {
                float at=z+j*.57f;
                tools.Round(end,.37f,at,.29f,.425f,.25f,0xddd2ae,-1,8);
                tools.Round(end,.36f,at,.295f,.032f,.254f,0x9a503e,1,8);
                tools.Round(end,.76f,at,.075f,.072f,.069f,0xdbcea3,1.55f,7);
                tools.Round(end,.725f,at,.094f,.019f,.089f,0x775239,1,7);
            }
            tools.Box(end,.06f,z-.64f,.74f,.12f,.05f,0x986537);
            tools.Beam(new Vector3(end,.08f,z-.64f),new Vector3(end+side*.33f,1.27f,z+.43f),.047f,0xb58449);
        }
        tools.Build(transform,"Sako at kalaykay",origin,wardrobe.Paint);
        exposedPalay=harvest.Build(transform,"Bilad na palay",origin,wardrobe.Paint).gameObject;
        palayCover=covers.Build(transform,"Takip sa palay",origin,wardrobe.Paint).gameObject;
        palayCover.SetActive(false);
        UpdatePalayCover();
    }
}
