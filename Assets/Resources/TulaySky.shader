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
            #pragma multi_compile_local __ RIVER
            #include "UnityCG.cginc"
            float _TulayNight, _TulayRain, _TulayDusk;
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

            #if defined(RIVER)
            float3 riverSky(float3 d)
            {
                float h=max(d.y,0);
                float2 p=d.xz*2.35/(.24+h)+_Time.y*float2(.007,.001);
                float cover=cloud(p)*.49+cloud(p*2.65)*.28+cloud(p*6.2)*.15+cloud(p*13.7)*.08;
                float clouds=smoothstep(.315,.68,cover);
                float3 blue=lerp(float3(.22,.36,.52),float3(.012,.045,.116),smoothstep(.035,.54,h));
                float3 sky=blue+float3(.58,.188,.034)*exp(-abs(h-.085)*13);
                float3 edge=lerp(float3(.89,.54,.30),float3(.40,.53,.75),smoothstep(0,.37,h));
                float3 vapor=lerp(edge,float3(.035,.067,.13),smoothstep(.34,.685,cover));
                sky=lerp(sky,vapor,clouds*.93);
                float3 delta=d-normalize(float3(-.459,.473,1));
                float radius=length(delta);
                float crater=cloud(delta.xy*113)*.28+cloud(delta.xy*277)*.17;
                float disk=1-smoothstep(.028,.030,radius);
                sky+=float3(.52,.61,.8)*.005/(.006+radius*radius);
                sky=lerp(sky,float3(1,.989,.90)-crater*.54,disk);
                float az=atan2(d.x,d.z);
                float height=.037+.057*cloud(float2(8*az,2))+.018*cloud(float2(26*az,5));
                sky=lerp(sky,float3(.089,.142,.198),1-smoothstep(height-.003,height,h));
                float mist=exp(-abs(h-.017)*44)*(.17+.65*cloud(float2(az*25,6+h*41)));
                return lerp(sky,float3(.585,.657,.718),mist);
            }
            #endif

            half4 frag(Out i):SV_Target
            {
                float3 d=normalize(i.ray);
                #if defined(RIVER)
                return half4(riverSky(d),1);
                #else
                float height=saturate(d.y);
                float2 p=d.xz*2.5/(.13+height)+_Time.y*float2(.009,.002);
                half cover=cloud(p)*.56+cloud(p*2.65)*.29+cloud(p*7.9)*.15;
                half thick=smoothstep(.33,.72,cover)*smoothstep(.01,.17,height);
                half3 horizon=lerp(lerp(half3(.78,.85,.91),half3(.91,.65,.405),_TulayDusk),half3(.18,.25,.29),_TulayNight);
                half3 zenith=lerp(half3(.21,.46,.71),half3(.017,.031,.068),_TulayNight);
                half3 sky=lerp(horizon,zenith,smoothstep(-.08,.54,height));
                float r=length(d-normalize(float3(.245,.212,1)));
                half disk=1-smoothstep(.026,.028,r);
                half halo=.017/(.025+r*r*4);
                sky+=lerp(half3(1,.77,.47),half3(.53,.69,.73),_TulayNight)*(disk+halo);
                half3 cloudColor=lerp(lerp(half3(1.08,1.12,1.14),half3(.93,.735,.55),_TulayDusk),half3(.17,.24,.29),_TulayNight);
                cloudColor*=1.18-.81*cover;
                half3 storm=lerp(half3(.38,.43,.46),half3(.08,.12,.15),_TulayNight);
                return half4(lerp(lerp(sky,cloudColor,thick*.89),storm*(1.25-cover*.65),_TulayRain*.86),1);
                #endif
            }
            ENDCG
        }
    }
}
