Shader "Tulay/Spillway sky"
{
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float _TulayNight;
            struct Out { float4 clip:SV_POSITION; float3 ray:TEXCOORD0; };

            Out vert(float4 p:POSITION)
            {
                Out o;
                o.clip=UnityObjectToClipPos(p);
                o.ray=p.xyz;
                return o;
            }

            float hash(float2 p)
            {
                float3 p3=frac(p.xyx*float3(.1031,.1030,.0973));
                p3+=dot(p3,p3.yzx+33.33);
                return frac((p3.x+p3.y)*p3.z);
            }

            float cloud(float2 p)
            {
                float2 f=frac(p), u=f*f*(3-2*f), i=floor(p);
                return lerp(lerp(hash(i),hash(i+float2(1,0)),u.x),
                            lerp(hash(i+float2(0,1)),hash(i+1),u.x),u.y);
            }

            half4 frag(Out i):SV_Target
            {
                float3 d=normalize(i.ray);
                float height=saturate(d.y);
                float2 p=d.xz*2.5/(.13+height)+_Time.y*float2(.009,.002);
                half cover=cloud(p)*.56+cloud(p*2.65)*.29+cloud(p*7.9)*.15;
                half thick=smoothstep(.33,.72,cover)*smoothstep(.01,.17,height);
                half3 horizon=lerp(half3(.91,.65,.405),half3(.18,.25,.29),_TulayNight);
                half3 zenith=lerp(half3(.21,.305,.365),half3(.017,.031,.068),_TulayNight);
                half3 sky=lerp(horizon,zenith,smoothstep(-.08,.54,height));
                float r=length(d-normalize(float3(.245,.212,1)));
                half disk=1-smoothstep(.026,.028,r);
                half halo=.017/(.025+r*r*4);
                sky+=lerp(half3(1,.77,.47),half3(.53,.69,.73),_TulayNight)*(disk+halo);
                half3 cloudColor=lerp(half3(.93,.735,.55),half3(.17,.24,.29),_TulayNight);
                cloudColor*=1.18-.81*cover;
                return half4(lerp(sky,cloudColor,thick*.89),1);
            }
            ENDCG
        }
    }
}
