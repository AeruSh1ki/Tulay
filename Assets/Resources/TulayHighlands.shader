Shader "Tulay/Highlands"
{
    Properties { _MainTex ("Forest grain", 2D) = "gray" {} }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry+15" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float _TulayRain, _TulayNight;
            struct Out
            {
                float4 pos:SV_POSITION;
                float3 world:TEXCOORD0;
                half3 normal:TEXCOORD1;
            };
            Out vert(appdata_base v)
            {
                Out o;
                o.pos=UnityObjectToClipPos(v.vertex);
                o.world=mul(unity_ObjectToWorld,v.vertex).xyz;
                o.normal=UnityObjectToWorldNormal(v.normal);
                return o;
            }

            half4 frag(Out i):SV_Target
            {
                float3 p=i.world;
                float2 uv=p.xz+float2(.34,.53)*p.y;
                half canopy=tex2D(_MainTex,uv*.042).r-.5;
                half grove=tex2D(_MainTex,uv*.008).r-.5;
                half sun=saturate(dot(normalize(i.normal),half3(.61,.62,-.49)));
                half light=saturate(.11+.69*sun+.84*canopy+.77*grove);
                half3 foothills=lerp(half3(.09,.21,.12),half3(.41,.53,.20),light);
                half3 ridge=lerp(half3(.105,.184,.218),half3(.25,.405,.315),light);
                half3 c=lerp(foothills,ridge,smoothstep(19,85,p.y+grove*22));

                // The village's exponential fog is opaque at the summit. Give the
                // ridge a separate aerial perspective and a moving cap of cloud.
                float range=length(p-_WorldSpaceCameraPos);
                half haze=saturate(.11+.00052*range+.29*(1-smoothstep(0,29,p.y)));
                c=lerp(c,half3(.58,.685,.741),haze);
                float2 wind=float2(_Time.y*.002,-_Time.y*.0009);
                half billow=tex2D(_MainTex,p.xz*.004+wind).r-.5;
                half wisp=tex2D(_MainTex,uv*.018+wind*2).r-.5;
                half mist=smoothstep(84,113,p.y+billow*54+wisp*26+_TulayRain*27);
                c=lerp(c,half3(.8,.84,.86)+billow*.22,mist*.91);
                c=lerp(c,half3(.39,.46,.49),_TulayRain*.73);
                c=lerp(c,c*half3(.12,.215,.32),_TulayNight);
                return half4(c,1);
            }
            ENDCG
        }
    }
}
