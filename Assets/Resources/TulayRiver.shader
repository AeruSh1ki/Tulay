Shader "Tulay/River"
{
    Properties { _Reflection ("Ship",2D) = "black" {} }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _Reflection;
            float4x4 _ReflectionVP;
            float3 _Ship;
            struct Out { float4 clip:SV_POSITION; float3 p:TEXCOORD0; float4 reflected:TEXCOORD1; };
            Out vert(appdata_base v)
            {
                Out o;
                o.clip=UnityObjectToClipPos(v.vertex);
                o.p=mul(unity_ObjectToWorld,v.vertex).xyz;
                o.reflected=mul(_ReflectionVP,float4(o.p,1));
                return o;
            }

            float hash(float2 v)
            {
                float3 p=frac(float3(v.xyx)*.1031);
                p+=dot(p,p.yzx+33.33);
                return frac((p.x+p.y)*p.z);
            }
            float water(float2 p)
            {
                float2 k=floor(p),f=frac(p);
                f=f*f*(3-2*f);
                return lerp(lerp(hash(k),hash(k+float2(1,0)),f.x),
                            lerp(hash(k+float2(0,1)),hash(k+1),f.x),f.y);
            }

            half4 frag(Out i):SV_Target
            {
                float2 p=i.p.xz-_Ship.xz;
                float t=_Time.y;
                float slow=water(p*float2(.48,3.7)+float2(.25*t,-.81*t));
                float fast=water(p*float2(1.6,13)+float2(-.52*t,t+slow));
                float chop=.54*slow+.46*fast;
                float2 offset=float2(fast-.5,chop-.5);
                float2 uv=.5+.5*i.reflected.xy/max(i.reflected.w,.01);
                float wave=saturate(.34-p.y*.06);
                uv+=offset*float2(.061,.29)*wave;
                float3 r=tex2D(_Reflection,saturate(uv)).rgb;
                float valid=saturate(42*min(min(uv.x,1-uv.x),min(uv.y,1-uv.y)));
                float3 base=lerp(float3(.018,.058,.105),float3(.19,.33,.46),chop*chop);
                float2 ray=(i.p.xz-_WorldSpaceCameraPos.xz);
                float x=_WorldSpaceCameraPos.x-_Ship.x+ray.x*(_Ship.z-_WorldSpaceCameraPos.z)/max(ray.y,.1);
                x+=(fast-.5)*2.4;
                float streak=smoothstep(.505,.83,chop);
                float moon=1-smoothstep(.015,.13,abs(ray.x/max(.1,ray.y)+.50+.069*offset.x));
                float glint=pow(.5+.5*cos(x*3.75-2),5);
                float pool=(1-smoothstep(8.3,11.2,abs(x)))*smoothstep(1.1,4,-p.y);
                base+=float3(.53,.68,.88)*moon*streak;
                base+=float3(1,.55,.153)*pool*(.065+.94*glint)*streak;
                base+=r*valid*(.46+.41*fast);
                base+=float3(.075,.074,.069)*smoothstep(.69,.86,fast);
                float foam=1-smoothstep(0,.2,abs(abs(p.x)-9.46)+.06*fast);
                base+=float3(.30,.37,.41)*foam*saturate(1-abs(p.y)*.32);
                float haze=max(smoothstep(7,41,p.y),smoothstep(31,72,length(ray)));
                base=lerp(base,float3(.089,.142,.198),haze);
                return half4(base,1);
            }
            ENDCG
        }
    }
}
