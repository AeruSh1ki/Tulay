using UnityEngine;
using System.Collections.Generic;

// Lightweight ambient animals, kept away from doors and the road.
public sealed class TulayVillageLife : MonoBehaviour
{
    sealed class Animal
    {
        public Transform Root,Head;
        public Vector3 Home;
        public float Phase;
    }
    readonly List<Animal> hens=new List<Animal>();
    readonly List<Transform> butterflies=new List<Transform>();
    readonly List<Vector3> flowerSpots=new List<Vector3>();
    Mesh oval;
    Material feather,cream,red,dark,wing;
    bool night;

    public void Initialize()
    {
        oval=MakeOval();
        feather=Paint(new Color(.48f,.29f,.13f));cream=Paint(new Color(.76f,.65f,.43f));
        red=Paint(new Color(.56f,.12f,.07f));dark=Paint(new Color(.10f,.085f,.06f));
        wing=Paint(new Color(.75f,.42f,.13f));
        var court=TulayWorld.MapPosition(TulayWorld.CourtCenter);
        var bebe=TulayWorld.MapPosition(TulayWorld.BebeHome);
        var spots=new[]{court+new Vector3(-4,0,-4),court+new Vector3(4,0,-3),
            bebe+new Vector3(6,0,4),bebe+new Vector3(-6,0,4)};
        for(int i=0;i<spots.Length;i++) Hen(spots[i],i);
        for(int i=0;i<6;i++)
        {
            var spot=court+new Vector3(-4+i*1.5f,.9f,-5-Mathf.Sin(i)*.7f);
            flowerSpots.Add(spot);
            var root=new GameObject("Butterfly").transform;root.SetParent(transform,false);
            Part(root,Vector3.zero,new Vector3(.035f,.035f,.12f),dark);
            foreach(float side in new[]{-1f,1f})
            {
                var w=Part(root,new Vector3(side*.07f,0,0),new Vector3(.13f,.025f,.13f),wing);
                w.localRotation=Quaternion.Euler(0,0,side*20);
            }
            butterflies.Add(root);
        }
    }
    Material Paint(Color color)
    {
        var m=new Material(Shader.Find("Standard"));m.color=color;m.SetFloat("_Glossiness",.08f);return m;
    }
    Mesh MakeOval()
    {
        var v=new List<Vector3>();var t=new List<int>();
        const int rings=5,sides=8;
        for(int j=0;j<=rings;j++)
            for(int i=0;i<sides;i++)
            {
                float b=Mathf.PI*j/rings,a=2*Mathf.PI*i/sides;
                v.Add(new Vector3(Mathf.Sin(b)*Mathf.Cos(a),Mathf.Cos(b),Mathf.Sin(b)*Mathf.Sin(a))*.5f);
                if(j==rings) continue;
                int n=j*sides+i,k=j*sides+(i+1)%sides;
                t.Add(n);t.Add(k);t.Add(n+sides);t.Add(k);t.Add(k+sides);t.Add(n+sides);
            }
        var mesh=new Mesh {name="Ambient animal mesh"};mesh.SetVertices(v);mesh.SetTriangles(t,0);
        mesh.RecalculateNormals();mesh.RecalculateBounds();return mesh;
    }
    Transform Part(Transform parent,Vector3 position,Vector3 size,Material mat)
    {
        var obj=new GameObject("Animal part");var t=obj.transform;t.SetParent(parent,false);
        t.localPosition=position;t.localScale=size;
        obj.AddComponent<MeshFilter>().sharedMesh=oval;obj.AddComponent<MeshRenderer>().sharedMaterial=mat;
        return t;
    }
    void Hen(Vector3 position,int index)
    {
        var root=new GameObject("Foraging hen").transform;root.SetParent(transform,false);root.position=position;
        Part(root,new Vector3(0,.28f,0),new Vector3(.30f,.32f,.48f),index%2==0?feather:cream);
        Part(root,new Vector3(0,.36f,-.25f),new Vector3(.19f,.24f,.22f),feather).localRotation=Quaternion.Euler(-25,0,0);
        var head=Part(root,new Vector3(0,.46f,.18f),new Vector3(.17f,.20f,.19f),cream);
        Part(head,new Vector3(0,.48f,0),new Vector3(.4f,.35f,.6f),red);
        Part(root,new Vector3(0,.44f,.29f),new Vector3(.09f,.07f,.13f),wing);
        foreach(float s in new[]{-1f,1f})
        {
            Part(root,new Vector3(s*.12f,.29f,0),new Vector3(.11f,.22f,.34f),feather);
            Part(root,new Vector3(s*.07f,.10f,0),new Vector3(.035f,.20f,.035f),wing);
            Part(root,new Vector3(s*.072f,.49f,.23f),new Vector3(.035f,.035f,.035f),dark);
        }
        hens.Add(new Animal {Root=root,Head=head,Home=position,Phase=index*1.8f});
    }
    public void SetNight(bool value) { night=value; }
    void Update()
    {
        float t=Time.time;
        foreach(var hen in hens)
        {
            float p=t*.36f+hen.Phase;
            var d=new Vector3(Mathf.Sin(p)*.8f,0,Mathf.Cos(p*.8f)*.7f);
            hen.Root.position=hen.Home+d;
            var direction=new Vector3(Mathf.Cos(p),0,-.7f*Mathf.Sin(p*.8f));
            hen.Root.rotation=Quaternion.LookRotation(direction);
            hen.Head.localRotation=Quaternion.Euler(20+25*Mathf.Sin(t*4+hen.Phase),0,0);
        }
        for(int i=0;i<butterflies.Count;i++)
        {
            var b=butterflies[i];if(b.gameObject.activeSelf==night) b.gameObject.SetActive(!night);
            if(night) continue;
            float p=t*.8f+i*1.7f;
            b.position=flowerSpots[i]+new Vector3(Mathf.Sin(p)*.65f,Mathf.Sin(p*2)*.18f,Mathf.Cos(p)*.55f);
            b.rotation=Quaternion.Euler(0,p*Mathf.Rad2Deg+90,0);
            for(int j=1;j<b.childCount;j++)
                b.GetChild(j).localRotation=Quaternion.Euler(0,0,(j==1?-1:1)*(35+30*Mathf.Sin(t*18)));
        }
    }
}
