using UnityEngine;
using System.Collections.Generic;

// Lightweight ambient animals, kept away from doors and the road.
public sealed class TulayVillageLife : MonoBehaviour
{
    sealed class Animal
    {
        public Transform Root,Head;
        public Vector3 Home;
        public float Phase, nextMove;
        public Vector3 destination;
    }
    readonly List<Animal> hens=new List<Animal>();
    readonly List<Transform> butterflies=new List<Transform>();
    readonly List<Vector3> flowerSpots=new List<Vector3>();
    Transform fantail, skink;
    Vector3 fantailPerch, skinkShelter;
    readonly System.Random roaming = new System.Random();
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
        for(int i=0;i<spots.Length;i++) Hen(Grounded(spots[i],0),i);
        Physics.SyncTransforms();
        AddNativeWildlife(court, bebe);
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
    void AddNativeWildlife(Vector3 court, Vector3 bebe)
    {
        // Philippine pied fantail and common sun skink are native to the Philippines.
        fantail = new GameObject("Philippine pied fantail").transform;
        fantail.SetParent(transform, false);
        fantailPerch = Grounded(court + new Vector3(-5.5f, 0, -6f), .14f);
        fantail.position = fantailPerch;
        var white = Paint(new Color(.84f, .82f, .73f));
        Part(fantail, Vector3.zero, new Vector3(.085f, .091f, .14f), dark);
        Part(fantail, new Vector3(0, -.026f, .022f), new Vector3(.065f, .05f, .094f), white);
        Part(fantail, new Vector3(0, .049f, .052f), new Vector3(.059f, .06f, .062f), dark);
        Part(fantail, new Vector3(0, .044f, .088f), new Vector3(.014f, .015f, .036f), dark);
        foreach (float side in new[] { -1f, 1f })
        {
            Part(fantail, new Vector3(side * .025f, .061f, .053f), new Vector3(.012f, .009f, .04f), white);
            Part(fantail, new Vector3(side * .021f, -.085f, 0), new Vector3(.011f, .1f, .011f), dark);
        }
        for (int i = -3; i <= 3; i++)
        {
            var rotation = Quaternion.Euler(22, i * 12, 0);
            var tail = new Vector3(0, -.009f, -.06f);
            Part(fantail, tail + rotation * new Vector3(0, 0, -.067f),
                new Vector3(.024f, .013f, .155f), dark).localRotation = rotation;
            Part(fantail, tail + rotation * new Vector3(0, 0, -.136f),
                new Vector3(.023f, .013f, .028f), white).localRotation = rotation;
        }

        skink = new GameObject("Common sun skink").transform;
        skink.SetParent(transform, false);
        skinkShelter = Grounded(bebe + new Vector3(7.7f, 0, 4.5f), .028f);
        skink.position = skinkShelter;
        var bronze = Paint(new Color(.48f, .34f, .19f));
        Part(skink, Vector3.zero, new Vector3(.052f, .033f, .13f), bronze);
        Part(skink, new Vector3(0, .007f, .074f), new Vector3(.037f, .027f, .062f), bronze);
        for (int i = 0; i < 5; i++)
        {
            float z = -.075f - i * .028f;
            Part(skink, new Vector3(Mathf.Sin(i * .6f) * .024f, -.008f, z),
                new Vector3(.024f - i * .0036f, .017f - i * .0025f, .049f), bronze);
        }
        foreach (float side in new[] { -1f, 1f })
        {
            Part(skink, new Vector3(side * .021f, .005f, -.002f), new Vector3(.014f, .014f, .112f), dark);
            Part(skink, new Vector3(side * .016f, .014f, .085f), new Vector3(.008f, .008f, .008f), dark);
            foreach (float z in new[] { -.041f, .041f })
                Part(skink, new Vector3(side * .035f, -.016f, z),
                    new Vector3(.062f, .012f, .014f), bronze).localRotation = Quaternion.Euler(0, side * 32, 0);
        }
    }

    static Vector3 Grounded(Vector3 position, float clearance)
    {
        if (Physics.Raycast(position + Vector3.up * 2f, Vector3.down, out var hit, 4f,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            position.y = hit.point.y;
        return position + Vector3.up * clearance;
    }

    void MoveNativeWildlife(float time)
    {
        if (fantail.gameObject.activeSelf == night) fantail.gameObject.SetActive(!night);
        if (skink.gameObject.activeSelf == night) skink.gameObject.SetActive(!night);
        if (night) return;

        float phase = Mathf.Repeat(time, 6f);
        float hop = Mathf.Clamp01((phase - 3.7f) / .28f);
        float returnHop = Mathf.Clamp01((phase - 5.2f) / .28f);
        float progress = hop - returnHop;
        fantail.position = fantailPerch + new Vector3(.55f * progress,
            (Mathf.Sin(hop * Mathf.PI) + Mathf.Sin(returnHop * Mathf.PI)) * .18f, .22f * progress);
        fantail.rotation = Quaternion.Euler(0, (phase < 5 ? 68 : -112) + Mathf.Sin(time * 2f) * 14, 0);

        float step = Mathf.Sin(time * .72f);
        skink.position = skinkShelter + new Vector3(step * .23f, 0, Mathf.Sin(time * 1.44f) * .08f);
        skink.rotation = Quaternion.Euler(0, Mathf.Cos(time * .72f) >= 0 ? 90 : -90, 0);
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
    public void SetNight(bool value)
    {
        night = value;
        foreach (var hen in hens) hen.Root.gameObject.SetActive(!night);
    }
    void Update()
    {
        if (fantail == null) return;
        float t=Time.time;
        MoveNativeWildlife(t);
        foreach(var hen in hens)
        {
            if (night) continue;
            if (t >= hen.nextMove)
            {
                hen.nextMove = t + 4 + (float)roaming.NextDouble()*4;
                float angle = (float)roaming.NextDouble()*2*Mathf.PI;
                var spot = hen.Home + new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle))*1.25f;
                hen.destination = Grounded(spot,0);
                if (Mathf.Abs(hen.destination.y-hen.Home.y)>.23f) hen.destination=hen.Home;
            }
            var direction = hen.destination - hen.Root.position;
            direction.y=0;
            if (direction.sqrMagnitude>.003f)
            {
                hen.Root.rotation=Quaternion.RotateTowards(hen.Root.rotation,Quaternion.LookRotation(direction),230*Time.deltaTime);
                hen.Root.position=Vector3.MoveTowards(hen.Root.position,hen.destination,.43f*Time.deltaTime);
            }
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
