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
            mesh.Box(0,-.48f,0,.11f,1.14f,.11f,0x654e39);
            mesh.Box(0,0,0,.83f,.31f,.095f,0x443931);
            mesh.Build(marker,"Sign board",Vector3.zero,wardrobe.Paint);
            PaintedSign(marker,new Vector3(0,0,-.054f),signs[i],.74f);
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

    bool HandleNightTrail()
    {
        if(stage!=Stage.Home || NightTrailComplete) return false;
        if(LookingAt(bedTarget,3.5f))
        {
            prompt="Tingnan muna ang susunod na marka sa mapa";
            return true;
        }
        var target=nightTrail[nightTrailStep];
        if(!LookingAt(target,3.3f)) return false;
        prompt=nightTrailStep==1?"Siyasatin ang biladan":"Basahin ang sulat";
        if(Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0))
            StartCoroutine(ReadNightTrail());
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
