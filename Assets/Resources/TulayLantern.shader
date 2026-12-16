Shader "Tulay/Lamp haze"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Cull Off ZWrite Off Blend One One
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Out { float4 clip:SV_POSITION; float2 uv:TEXCOORD0; half3 rgb:COLOR; };
            Out vert(appdata_full v)
            {
                Out o;
                o.clip=UnityObjectToClipPos(v.vertex);
                o.uv=v.texcoord.xy*2-1;
                o.rgb=v.color.rgb*(.96+.04*sin(_Time.y*6.1+v.vertex.x*.9));
                return o;
            }
            half4 frag(Out i):SV_Target
            {
                half d=dot(i.uv,i.uv);
                return half4(i.rgb*(.45*saturate(1-d)/(1+24*d)),0);
            }
            ENDCG
        }
    }
}
