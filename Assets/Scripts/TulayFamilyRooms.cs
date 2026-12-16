using System.Collections.Generic;
using UnityEngine;

public partial class TulayGame
{
    readonly List<(Transform item, Transform parent, Vector3 position, Quaternion rotation)> roomItems=new();

    void BringInside(Transform item,Vector3 local)
    {
        roomItems.Add((item,item.parent,item.localPosition,item.localRotation));
        item.SetParent(interiorRoot.transform,true);
        item.localPosition=local;
    }

    void RestoreFamilyRoom()
    {
        foreach(var saved in roomItems)
        {
            if(!saved.item) continue;
            saved.item.SetParent(saved.parent,true);
            if(saved.parent==null && saved.item.gameObject.scene!=gameObject.scene)
                UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(saved.item.gameObject,gameObject.scene);
            saved.item.localPosition=saved.position;
            saved.item.localRotation=saved.rotation;
        }
        roomItems.Clear();
        Shader.SetGlobalVector("_BedroomLight",bedsideLamp.enabled ? bedsideLamp.transform.position : Vector3.down*1000);
    }

    void FurnishFamilyRoom(bool bebe,TulayDetailMesh mesh)
    {
        var home=world.transform.Find(bebe ? "Purok homes/Bebe house" : "Purok homes/Grandparents house");
        BringInside(home.Find("Aparador"),bebe ? new Vector3(1.1f,0,4) : new Vector3(.3f,0,2.48f));
        if(bebe)
        {
            BringInside(mealTarget.transform,new Vector3(0,.95f,.15f));
            foreach(var person in conversations.Values)
            {
                var actor=person.Actor.transform;
                if(!dinnerGuests.Contains(actor)) continue;
                var at=actor.position-Bebe;
                if(person.Id=="Bebe") at=new Vector3(-2.76f,0,2.6f);
                else
                {
                    if(Mathf.Abs(at.x)>2)
                    {
                        at.x=Mathf.Sign(at.x)*1.69f;
                        at.z=.15f;
                    }
                    else
                    {
                        at.x*=.72f;
                        at.z=at.z<1 ? -.82f : 1.12f;
                    }
                    at.y-=.15f;
                }
                BringInside(actor,at);
                BringInside(person.Target.transform,person.Actor.Head.position-RoomOrigin);
            }
            return;
        }
        BringInside(bedTarget.transform,new Vector3(-2,.65f,-1.83f));
        BringInside(itemObjects[4].transform,new Vector3(2.25f,.79f,.8f));
        var tv=new Vector3(.3f,1.22f,2.32f);
        mesh.Box(.3f,1.22f,2.5f,.69f,.52f,.34f,0x322f2c);
        BringInside(screen,tv);
        BringInside(television.transform,tv);
        var lamp=new Vector3(-1.88f,1.27f,2.65f);
        mesh.Box(lamp.x,1.06f,2.78f,.43f,.055f,.26f,0x895638);
        mesh.Round(lamp.x,1.17f,lamp.z,.064f,.095f,.064f,0xb48240);
        mesh.Round(lamp.x,1.34f,lamp.z,.18f,.12f,.18f,0xffcf86,.62f,12);
        BringInside(lampSwitch.transform,lamp);
        BringInside(bedsideLamp.transform,lamp+Vector3.back*.26f);
        Shader.SetGlobalVector("_BedroomLight",bedsideLamp.enabled ? bedsideLamp.transform.position : Vector3.down*1000);
        if(stage!=Stage.Visit) return;
        BringInside(hosts[0].transform,new Vector3(-.67f,0,.85f));
        BringInside(hosts[1].transform,new Vector3(.55f,0,.85f));
        BringInside(welcomeTarget.transform,new Vector3(0,1,.85f));
    }

    bool NeedGrandparents => stage==Stage.Visit || (stage==Stage.Home && NightTrailComplete);
    bool LeaveRoom => room!=Interior.Outside &&
        !(room==Interior.Grandparents && NeedGrandparents || room==Interior.Bebe && stage==Stage.Meal);
    Vector3 VillageGoal => NeedGrandparents ? GrandparentsPorch :
        stage==Stage.Meal ? BebePorch : CurrentDestination.transform.position;
    Vector3 WalkingGoal => room==Interior.Outside ? VillageGoal :
        LeaveRoom ? DoorInside : CurrentDestination.transform.position;
}
