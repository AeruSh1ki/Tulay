using System.Collections.Generic;
using UnityEngine;

public partial class TulayGame
{
    readonly Dictionary<string,string> residentLines = new();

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
        foreach (Transform house in world.transform.Find("Purok homes"))
        {
            if (!house.gameObject.activeSelf || !house.name.Contains(" house ") ||
                !int.TryParse(house.name.Substring(house.name.LastIndexOf(' ')+1),out int number) ||
                number<1 || number>porches.Length) continue;
            var resident = porches[number-1];
            var floor = house.GetComponent<BoxCollider>();
            float height = floor.center.y + floor.size.y*.5f;
            var position = house.TransformPoint(new Vector3(number%2==0?1.56f:-1.56f,height,-3.07f));
            Resident(resident.name,resident.model,resident.line,position,house.rotation*Quaternion.Euler(0,180,0));
        }

        var court = TulayWorld.MapPosition(TulayWorld.CourtCenter);
        void PlayerAtCourt(string label,string model,string line,float x,float z)
        {
            var offset = new Vector3(x,0,z);
            Resident(label,model,line,court+offset+Vector3.up*.015f,Quaternion.LookRotation(-offset));
        }
        PlayerAtCourt("Johnpaul","Daniel","Pinsan ako ni Johann sa panig ng tatay niya. Magkasama kami rito kanina bago siya pumunta kina Bebe.",-2.7f,-2.7f);
        PlayerAtCourt("Anono","David","Mark, kulang kami ng isa. Sali ka sa susunod na laro!",2.7f,-2.7f);
        PlayerAtCourt("Shat","Ivan","Tatlong puntos daw ’yon, sabi ni Baltik. Wala ngang guhit dito!",-2.7f,1.8f);
        PlayerAtCourt("Baltik","Padang","Mula roon sa bato ako tumira. Sabihin mo nga kay Shat, tres ’yon!",2.7f,1.8f);
        Resident("Boby","Sho","May malamig na tubig pa, Mark. Sa susunod na lang ang bayad.",
            storeCounter.transform.position+new Vector3(1.18f,-1.31f,-.68f),Quaternion.Euler(0,205,0));
    }

    void Resident(string label,string model,string line,Vector3 position,Quaternion rotation)
    {
        var actor = TulayCharacters.Spawn(model,position,rotation,wardrobe,look:TulayResidentLook.Catalog[label]);
        actor.name = label;
        RegisterConversation(label,actor);
        performance.TrackResident(actor);
        residentLines.Add(label,line);
    }
}
