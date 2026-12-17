using System.Collections.Generic;
using UnityEngine;

public partial class TulayGame
{
    readonly Dictionary<string,string> residentLines = new();

    readonly List<TulayRelaxedPose> passers=new();
    Transform courtBall;
    float passClock;

    void SetUpPasses()
    {
        var mesh=new TulayDetailMesh();
        mesh.Round(0,0,0,.12f,.12f,.12f,0xd06727,-1,16);
        for(int axis=0;axis<3;axis++)
        {
            Vector3 Rim(int i)
            {
                float a=i*Mathf.PI/8;
                var v=new Vector3(Mathf.Cos(a),Mathf.Sin(a),0)*.12f;
                return axis==0?v:axis==1?new Vector3(0,v.x,v.y):new Vector3(v.y,0,v.x);
            }
            for(int i=0;i<16;i++) mesh.Beam(Rim(i),Rim(i+1),.007f,0x362419);
        }
        courtBall=mesh.Build(transform,"Bola",Vector3.zero,wardrobe.Paint);
        courtBall.gameObject.SetActive(false);
    }

    void CourtPasses()
    {
        if(!courtBall) return;
        bool play=!night && rainAmount<.4f && passers.Count==4;
        foreach(var actor in passers)
            if(!actor || !actor.isActiveAndEnabled) play=false;
        if(courtBall.gameObject.activeSelf!=play) courtBall.gameObject.SetActive(play);
        if(!play)
        {
            foreach(var actor in passers) if(actor) actor.reach=0;
            return;
        }
        const float beat=2.7f;
        passClock=Mathf.Repeat(passClock+Time.deltaTime,4*beat);
        int index=Mathf.FloorToInt(passClock/beat);
        float time=passClock-index*beat;
        var from=passers[index].transform;
        var to=passers[(index+1)%4].transform;
        float flight=Mathf.Clamp01((time-1.75f)/.95f);
        for(int i=0;i<4;i++)
        {
            var actor=passers[i];
            var body=actor.transform;
            var other=body==from?to:from;
            var look=Quaternion.LookRotation(other.position-body.position);
            body.rotation=Quaternion.RotateTowards(body.rotation,look,Time.deltaTime*175);
            float reach=body==from ? 1-flight : body==to ? flight : 0;
            actor.reach=Mathf.MoveTowards(actor.reach,reach,Time.deltaTime*4);
        }
        Vector3 Hands(Transform actor) => actor.position+actor.forward*.43f+Vector3.up*1.14f;
        Vector3 ball=Vector3.Lerp(Hands(from),Hands(to),flight);
        ball.y+=4.905f*.95f*.95f*flight*(1-flight);
        courtBall.position=ball;
        courtBall.Rotate(Vector3.right,Time.deltaTime*flight*(1-flight)*1300,Space.World);
    }

    void SpawnResidents()
    {
        // The house number is stable across prefab and procedural layouts.
        var porches = new (string name, string model, string line)[]
        {
            ("Tiya Sora","Netnet","Mark, ang tangkad mo na! Dati, sa bintana ka pa sumisilip para humingi ng suman."),
            ("Tiyo Erning","Sho","Iniwan ko sa bakuran ang bisikleta. Lambot na naman ng gulong sa likod."),
            ("Tiya Ernlina","Bebe","Kung dadaan ka kina Puring, pakisabi bukas ko isasauli ang bilao."),
            ("Avelino","Daniel","Mababaw ang ilog ngayon. Kita mo pa ang mga batong tinatalunan natin noon."),
            ("Belinda","Cynna","Narinig mo rin ba ang kampana? Ang layo ng simbahan para marinig dito."),
            ("Jerson","David","May pustahan sa court mamaya. Isang litrong gulaman ang taya."),
            ("Jobert","Ivan","Ako ’to, si Jobert, kapatid ni Nini. Hinahanap ka niya kanina sa court."),
            ("Bejed","Padang","May nakita akong tsinelas sa pampang. Isa lang. Iniwan ko sa may bato."),
            ("Bikal","Sho","Pag may bus na dumaan, nanginginig pati mga baso sa kusina namin."),
            ("Mica","Danica","Tingnan mo ang mga alitaptap sa gabi. Parang may mga bituin sa damuhan."),
            ("Mayet","Netnet","Naalala mo pa ba ang daan? Sa may tindahan ka lumiko papuntang court."),
            ("Vanessa","Cynna","May litrato pa tayo sa lumang album ni Lola. Ikaw lang ang nakapikit."),
            ("Andre","Daniel","Balik ka bukas nang maaga. Mangingisda kami ni Efren."),
            ("Gemma","Bebe","Pati mga sinampay ko, amoy usok na. Sino kaya ang nagsisiga?"),
            ("Efren","David","Kagabi may narinig akong sagwan sa ilalim ng tulay. Wala namang bangka."),
            ("Katsoy","Ivan","Pag nakita mo si Junior, sabihin mong nasa akin na ang bola."),
            ("Junior","Padang","Kanina pa ako naghahanap ng bola. Nakita mo ba si Katsoy?"),
            ("Lola Belen","Lola_Puring","Apo, sandali lang. Tanggalin ko muna ’yang dahon sa balikat mo."),
            ("Lolo Kading","Lolo_Santor","Noong wala pa ang tulay, sa mababaw kami tumatawid. Alam namin kung saan malakas ang agos."),
            ("Tiya Annie","Netnet","Nagluto si Bebe ng paborito mo. Mabuti at nakauwi ka."),
            ("Ate Aryan","Danica","Mark, may signal sa tapat ng tindahan. Doon ako nagte-text kay Nanay."),
            ("Tiyo Yhe","Sho","Ingat sa pagtawid sa highway. Mabilis ang mga sasakyan paglagpas sa tulay.")
        };
        var road=world.transform.Find("Land/Village road to tulay");
        var mesh=road?road.GetComponent<MeshFilter>().sharedMesh:null;
        var vertices=mesh && mesh.isReadable?mesh.vertices:null;
        foreach (Transform house in world.transform.Find("Purok homes"))
        {
            if (!house.gameObject.activeSelf || !house.name.Contains(" house ") ||
                !int.TryParse(house.name.Substring(house.name.LastIndexOf(' ')+1),out int number) ||
                number<1 || number>porches.Length) continue;
            var resident = porches[number-1];
            var floor = house.GetComponent<BoxCollider>();
            float height = floor.center.y + floor.size.y*.5f;
            var position = house.TransformPoint(new Vector3(number%2==0?1.56f:-1.56f,height,-3.07f));
            var neighbor=Resident(resident.name,resident.model,resident.line,position,house.rotation*Quaternion.Euler(0,180,0));
            if(resident.name=="Avelino")
            {
                // Follow the free strip between the stair landing and the drying mats.
                Vector3 At(float x) => new Vector3(x*BankScale,BankY,BankFront+.85f);
                StartWalk(neighbor,new[]{At(19.5f),At(24)},.76f,5);
                continue;
            }
            if(vertices==null) continue;
            // Independent errands between the entrance, store, court and Santor bend.
            (float west,float east,float lane,float speed,bool reverse) trip=resident.name switch
            {
                "Bikal" => (30f,50f,.78f,1.12f,true),
                "Ate Aryan" => (5f,28f,.27f,1.26f,false),
                "Mayet" => (-16f,4f,.73f,.91f,true),
                "Jerson" => (-35f,-18f,.32f,1.35f,false),
                "Tiya Ernlina" => (-55f,-37f,.7f,.87f,true),
                _ => default
            };
            if(trip.speed==0) continue;
            var path=StreetRoute(road,vertices,trip.west,trip.east,trip.lane);
            if(path.Length>1) StartWalk(neighbor,path,trip.speed,2+number%5,trip.reverse);
        }

        var court = TulayWorld.MapPosition(TulayWorld.CourtCenter);
        void PlayerAtCourt(string label,string model,string line,float x,float z)
        {
            var offset = new Vector3(x,0,z);
            var actor=Resident(label,model,line,court+offset+Vector3.up*.015f,Quaternion.LookRotation(-offset));
            passers.Add(actor.GetComponent<TulayRelaxedPose>());
            TrackMovingTarget(actor.transform);
        }
        PlayerAtCourt("Johnpaul","Daniel","Pinsan ako ni Johann sa panig ng tatay niya. Magkasama kami rito kanina bago siya pumunta kina Bebe.",-2.7f,-2.7f);
        PlayerAtCourt("Anono","David","Mark, kulang kami ng isa. Sali ka sa susunod na laro!",2.7f,-2.7f);
        PlayerAtCourt("Shat","Ivan","Tatlong puntos daw ’yon, sabi ni Baltik. Wala ngang guhit dito!",-2.7f,1.8f);
        PlayerAtCourt("Baltik","Padang","Mula roon sa bato ako tumira. Sabihin mo nga kay Shat, tres ’yon!",2.7f,1.8f);
        SetUpPasses();
        Resident("Boby","Sho","May malamig na tubig pa, Mark. Sa susunod na lang ang bayad.",
            storeCounter.transform.position+new Vector3(1.18f,-1.31f,-.68f),Quaternion.Euler(0,205,0));
    }

    GameObject Resident(string label,string model,string line,Vector3 position,Quaternion rotation)
    {
        var actor = TulayCharacters.Spawn(model,position,rotation,wardrobe,look:TulayResidentLook.Catalog[label]);
        actor.name = label;
        RegisterConversation(label,actor);
        performance.TrackResident(actor);
        TrackOutfit(label,actor.transform,TulayResidentLook.Catalog[label]);
        residentLines.Add(label,line);
        return actor;
    }
}
