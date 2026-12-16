Shader "Tulay/Golden vessel"
{
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_local __ CANVAS
            #include "UnityCG.cginc"
            struct Out
            {
                float4 clip:SV_POSITION;
                float4 tint:COLOR;
                float3 p:TEXCOORD0;
                float3 n:TEXCOORD1;
                float2 uv:TEXCOORD2;
            };
            Out vert(appdata_full v)
            {
                Out o;
                float3 p=v.vertex.xyz;
                #if defined(CANVAS)
                    // The spars and corners stay pinned while the panels breathe.
                    float tension=sin(v.texcoord.x*3.14159)*sin(v.texcoord.y*3.14159);
                    float wind=sin(_Time.y*1.6+p.x*.88+p.y*.56);
                    p.z+=tension*(wind*.19+sin(p.x*9+_Time.y*3)*.041);
                    p.y+=tension*.055*wind;
                #endif
                o.clip=UnityObjectToClipPos(float4(p,1));
                o.p=p; o.n=UnityObjectToWorldNormal(v.normal);
                o.tint=v.color; o.uv=v.texcoord.xy;
                return o;
            }
            half4 frag(Out i):SV_Target
            {
                float3 n=normalize(i.n);
                float3 p=i.p;
                half3 c=i.tint.rgb;
                #if defined(CANVAS)
                    float2 uv=i.uv;
                    float hem=saturate(min(uv.y,1-uv.y)*20);
                    float pleat=uv.x*14+.093*sin(3.6*uv.y+p.y*.67)+.04*sin(p.x*4+_Time.y);
                    float linen=.029*sin(pleat*6.28)+.013*sin(pleat*20)+.012*sin(pleat*38+p.y*4);
                    float seam=1-smoothstep(.006,.068,abs(frac(pleat)-.5));
                    float belly=sin(uv.x*3.14159)*sin(uv.y*3.14159);
                    float shade=.64+.24*belly+.13*abs(n.z)+.11*sin(p.x*1.65+p.y+_Time.y*.38);
                    float silk=shade+linen-.113*seam-.12*(1-hem);
                    // Folds catch warm, nearly white highlights along the curved belly.
                    c=lerp(half3(.41,.204,.092),c,saturate((silk-.46)*1.73));
                    c+=half3(.17,.17,.19)*smoothstep(.82,1.04,silk);
                #else
                    float sheen=abs(dot(n,normalize(float3(-.23,.66,-.8))));
                    float warm=.54+.39*sheen+.09*sin(p.x*2.6+p.y*1.1);
                    float3 timber=(c+half3(.008,.012,.029))*(.66+.30*sheen+.07*sin(p.y*55));
                    float3 gold=c*warm+half3(.39,.30,.15)*pow(sheen,8);
                    c=lerp(timber,gold,step(.3,i.tint.a));
                    c=lerp(c,i.tint.rgb,step(.93,i.tint.a));
                    c+=half3(.014,.031,.041)*saturate(.39-p.y);
                #endif
                return half4(c,1);
            }
            ENDCG
        }
    }
}
