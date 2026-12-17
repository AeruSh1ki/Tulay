Shader "Tulay/Drainage"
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
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            float _TulayRain, _TulayNight;
            struct Output
            {
                float4 position:SV_POSITION;
                float3 flow:TEXCOORD0;
                UNITY_FOG_COORDS(1)
            };
            Output vert(appdata_full v)
            {
                Output o;
                float outlet=v.color.a;
                float taper=lerp(1,1-smoothstep(.65,1,v.texcoord.x),outlet);
                v.vertex.y+=.068*_TulayRain*taper;
                o.position=UnityObjectToClipPos(v.vertex);
                o.flow=float3(v.texcoord.xy,outlet);
                UNITY_TRANSFER_FOG(o,o.position);
                return o;
            }
            half4 frag(Output i):SV_Target
            {
                float u=i.flow.x;
                float v=i.flow.y;
                float phase=u*104-_Time.y*5;
                float rapid=sin(phase-_Time.y*4+v*9);
                float wave=lerp(sin(phase+sin(v*17+u*46)*1.7),rapid,_TulayRain*.82);
                float chop=sin(phase*2.7+v*25+wave*2);
                float fall=i.flow.z*(1-smoothstep(.14,.32,u));
                float edge=abs(v*2-1);
                float bubbles=smoothstep(.94,1.46,wave*.72+chop*.61+fall*.54+_TulayRain*.41);
                half3 tint=lerp(half3(.24,.25,.165),half3(.135,.29,.31),i.flow.z);
                tint+=.047*wave+.029*chop-.075*edge;
                tint=lerp(tint,half3(.81,.85,.79),bubbles*(.25+.45*fall+.3*_TulayRain));
                half4 color=half4(tint*lerp(half3(1,.96,.87),half3(.21,.3,.41),_TulayNight),1);
                UNITY_APPLY_FOG(i.fogCoord,color);
                return color;
            }
            ENDCG
        }
    }
}
