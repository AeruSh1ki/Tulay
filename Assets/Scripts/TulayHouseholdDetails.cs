using UnityEngine;

public partial class TulayWorld
{
    void HouseholdDetails()
    {
        var homes=VillageLots();
        homes.InsertRange(0,new[]{BebeHome,NetnetHome,GrandparentsHome});
        for(int i=0;i<homes.Count;i++)
        {
            var home=homes[i];
            // Details sit beside each dwelling, clear of its entrance.
            var pivot=home+new Vector3(i%2==0?6.2f:-6.2f,0,.8f);
            Group("Yard "+i,()=>{
                var drum=Shape(PrimitiveType.Cylinder,pivot+Vector3.up*.43f,
                    new Vector3(.63f,.47f,.63f),M(i%3==0?"526e78":"64766a"),true);
                drum.name="Water drum";
                foreach(float y in new[]{.15f,.72f})
                    Shape(PrimitiveType.Cylinder,pivot+Vector3.up*y,
                        new Vector3(.65f,.035f,.65f),M("55574d"));
                Shape(PrimitiveType.Cylinder,pivot+Vector3.up*.91f,
                    new Vector3(.64f,.035f,.64f),M("55574d"));
                if(i%3==0)
                {
                    // Clay pots and a simple slatted garden bench.
                    for(int j=0;j<3;j++)
                    {
                        var p=pivot+new Vector3(0,.18f,1+j*.48f);
                        Shape(PrimitiveType.Cylinder,p,new Vector3(.34f,.18f,.34f),M("926347"));
                        for(int k=0;k<5;k++)
                        {
                            float a=k*1.2566f;
                            var leaf=Shape(PrimitiveType.Sphere,p+new Vector3(Mathf.Sin(a)*.09f,.25f,Mathf.Cos(a)*.09f),
                                new Vector3(.12f,.32f,.12f),M("526b37"));
                            leaf.transform.rotation=Quaternion.Euler(Mathf.Cos(a)*28,0,-Mathf.Sin(a)*28);
                        }
                    }
                }
                else if(i%3==1)
                {
                    var a=pivot+new Vector3(0,0,1.2f);
                    var b=pivot+new Vector3(0,0,4.2f);
                    Beam(a,a+Vector3.up*1.85f,.075f,"695640");
                    Beam(b,b+Vector3.up*1.85f,.075f,"695640");
                    Beam(a+Vector3.up*1.78f,b+Vector3.up*1.78f,.018f,"555047");
                    string[] colors={"977f64","647c86","a16a58","b3a78a"};
                    for(int j=0;j<4;j++)
                    {
                        var cloth=Box(Vector3.Lerp(a,b,(j+.5f)/4)+Vector3.up*1.42f,
                            new Vector3(.035f,.65f,.55f),colors[(i+j)%4]);
                        cloth.transform.rotation=Quaternion.Euler(0,0,5);
                    }
                }
                else
                {
                    for(int j=0;j<3;j++)
                        Shape(PrimitiveType.Sphere,pivot+new Vector3(0,.21f,1+j*.55f),
                            new Vector3(.45f,.42f,.52f),M("a49470"));
                }
            });
            var yard=transform.GetChild(transform.childCount-1);
            foreach(Transform child in yard) child.localPosition-=pivot;
            yard.localPosition=pivot;
        }
    }
}
