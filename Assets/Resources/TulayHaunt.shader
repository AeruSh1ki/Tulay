Shader "Tulay/Stranger"
{
    Properties
    {
        _Awake ("Face exposure", Range(0,1)) = 1
        _Gape ("Jaw", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Cull Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float _Awake, _Gape;
            struct varyings
            {
                float4 pos:SV_POSITION;
                float3 local:TEXCOORD0;
                half3 n:TEXCOORD1;
                half4 tint:COLOR;
            };
            varyings vert(appdata_full v)
            {
                varyings o;
                o.local=v.vertex.xyz;
                float jaw=smoothstep(.078,.098,-v.vertex.y)*smoothstep(-.01,.076,v.vertex.z);
                v.vertex.y-=jaw*_Gape*.013;
                v.vertex.z-=jaw*_Gape*.004;
                o.pos=UnityObjectToClipPos(v.vertex);
                o.n=v.normal;
                o.tint=v.color;
                return o;
            }
            float hash(float2 p)
            {
                float3 a=frac(p.xyx*float3(.1031,.1030,.0973));
                a+=dot(a,a.yzx+33.33);
                return frac((a.x+a.y)*a.z);
            }
            float noise(float2 p)
            {
                float2 a=floor(p), b=frac(p);
                b=b*b*(3-2*b);
                return lerp(lerp(hash(a),hash(a+float2(1,0)),b.x),
                            lerp(hash(a+float2(0,1)),hash(a+1),b.x),b.y);
            }
            half4 frag(varyings i):SV_Target
            {
                // Keep grain fixed to the moving head. Vertex alpha tags irises
                // and enamel, so all the features share one draw.
                half3 n=normalize(i.n);
                float2 p=i.local.xy+float2(-.76*sign(i.local.x),-.2)*(i.local.z-.1)*smoothstep(.03,.09,abs(i.local.x));
                half grain=hash(floor(p*1870))-.5;
                half mottling=noise(170*p)+noise(p*553)-1;
                half key=saturate(dot(n,normalize(half3(.69,.58,.59))));
                half edge=saturate(.60+i.local.x*8.4+i.local.y*1.2);
                half tint=.03+1.48*key*edge;
                if(i.tint.a>.85)
                    return half4(i.tint.rgb*(.44+.47*_Awake+.57*grain),1);
                if(i.tint.a>.3)
                    tint=.18+.84*abs(n.z)*edge;
                half3 shade=i.tint.rgb*(tint*(1+.47*mottling+.49*grain)+.065*grain);
                return half4(shade*_Awake*half3(.94,.99,1.045),1);
            }
            ENDCG
        }
    }
}
