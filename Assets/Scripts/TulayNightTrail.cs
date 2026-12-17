using System.Collections;
using UnityEngine;

public partial class TulayGame
{
    BoxCollider[] nightTrail;
    int nightTrailStep;
    bool NightTrailComplete => nightTrailStep==nightTrail.Length;

    string NightTrailGoal => nightTrailStep switch
    {
        0 => "Basahin ang sulat sa tabi ng tindahan",
        1 => "Siyasatin ang biladan ng palay",
        2 => "Basahin ang sulat sa bahay nina Lolo",
        _ => "Matulog sa silid"
    };

    void BuildNightTrail()
    {
        nightTrail=new[]{
            InteractionTarget("Sulat ni Boby",TulayWorld.MapPosition(new Vector3(5,0,22))
                +new Vector3(-3.2f,1.15f,-2.6f),new Vector3(.75f,1.2f,.75f)),
            InteractionTarget("Biladan",new Vector3(18*BankScale,BankY+.43f,BankFront+.95f),
                new Vector3(1.1f,1.15f,1.1f)),
            InteractionTarget("Sulatan ni Lolo",Grandparents+new Vector3(.49f,1.05f,-5.55f),
                new Vector3(.8f,1.2f,.65f))
        };
        string[] signs={"SULAT NI BOBY","BILADAN NG PALAY","SULAT NI LOLO"};
        for(int i=0;i<nightTrail.Length;i++)
        {
            var target=nightTrail[i];
            target.enabled=false;
            var marker=new GameObject(signs[i]).transform;
            marker.SetParent(target.transform,false);
            var mesh=new TulayDetailMesh();
            if(i==1)
            {
                // A torn drying mat, scattered grain and a trail of footprints.
                marker.localPosition=Vector3.down*.405f;
                mesh.Box(0,0,0,1.34f,.025f,1.02f,0x886338);
                for(int k=0;k<43;k++)
                    mesh.Round(.51f*Mathf.Sin(k*2.4f),.025f,.42f*Mathf.Cos(k*1.7f),
                        .053f,.019f,.023f,k%2==0?0xe3be68:0xc29446,1,6);
                for(int k=-1;k<=1;k++)
                    mesh.Round(k%2==0?.11f:-.11f,.05f,k*.34f,.075f,.012f,.139f,0x412e24);
            }
            else
            {
                // Pinned paper with ink strokes on a wooden support.
                mesh.Box(0,-.55f,.063f,.095f,1.4f,.09f,0x745239);
                mesh.Box(0,0,0,.31f,.395f,.009f,0xf1d7a0);
                for(int k=0;k<7;k++)
                    mesh.Box(-.02f,.102f-k*.032f,-.006f,.15f+.05f*Mathf.Sin(k),.007f,.003f,0x624936);
                mesh.Round(0,.164f,-.012f,.016f,.016f,.012f,0xa53021);
            }
            mesh.Build(marker,"Bakas",Vector3.zero,wardrobe.Paint);
            marker.gameObject.SetActive(false);
        }
    }

    void RefreshNightTrail()
    {
        for(int i=0;i<nightTrail.Length;i++)
        {
            bool active=stage==Stage.Home && i==nightTrailStep;
            nightTrail[i].enabled=active;
            nightTrail[i].transform.GetChild(0).gameObject.SetActive(active);
        }
    }

    readonly struct NightTrailQuery { public readonly bool Available, Blocked; public readonly string Prompt; public NightTrailQuery(bool a,bool b,string p){Available=a;Blocked=b;Prompt=p;} }
    NightTrailQuery QueryNightTrail()
    {
        if(stage!=Stage.Home || NightTrailComplete) return default;
        if(LookingAt(bedTarget,3.5f))
            return new NightTrailQuery(true,true,"Tingnan muna ang susunod na marka sa mapa");
        var target=nightTrail[nightTrailStep];
        if(!LookingAt(target,3.3f)) return default;
        return new NightTrailQuery(true,false,nightTrailStep==1?"Siyasatin ang biladan":"Basahin ang sulat");
    }
    void ExecuteNightTrail(NightTrailQuery query)
    {
        if(query.Blocked) return;
        StartCoroutine(ReadNightTrail());
    }
    bool HandleNightTrail()
    {
        var query=QueryNightTrail();
        if(!query.Available) return false;
        prompt=query.Prompt;
        if(Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0)) ExecuteNightTrail(query);
        return true;
    }

    IEnumerator ReadNightTrail()
    {
        talking=true;
        prompt="";
        switch(nightTrailStep)
        {
            case 0:
                yield return SpokenLine("Sulat ni Boby","Mark, nakita ko si Johann na tumatakbo papunta sa biladan. Sabi niya narinig niya si Nine sa ilalim ng hagdan.");
                yield return SpokenLine("Mark","Kakausap ko lang sa kanya. Hindi niya sinabi na narinig niya si Nine.");
                break;
            case 1:
                yield return SpokenLine("Mark","May mga bakas sa palay. Galing sa ilog, pero walang bakas na pabalik.");
                for(int i=0;i<2;i++)
                {
                    if(knockClip!=null) effects.PlayOneShot(knockClip,.72f);
                    yield return new WaitForSeconds(.85f);
                }
                yield return SpokenLine("Boses sa ilalim ng hagdan","Mark? Isang upuan na lang ang bakante.");
                yield return SpokenLine("Mark","Boses ko ’yon.");
                break;
            case 2:
                yield return SpokenLine("Sulat ni Lolo","Kapag narinig mo ang pangalan mo sa ilog, huwag kang sasagot. Kahit ako pa ang tumatawag.");
                yield return SpokenLine("Mark","Bakit basa ’yung papel? Nasa loob lang naman ’to ng bakod.");
                break;
        }
        nightTrailStep++;
        RefreshNightTrail();
        SaveNightTrail();
        talking=false;
    }
}
