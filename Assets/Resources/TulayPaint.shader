Shader "Tulay/Painted detail"
{
    Properties
    {
        _MainTex ("Fabric or portrait", 2D) = "white" {}
        _SecondFace ("Secondary portrait", 2D) = "white" {}
        _Features ("Portrait blend and proportions", Vector) = (0,0,0,0)
        _ResidentCloth ("Resident fabric", Color) = (0,0,0,0)
        _Tint ("Tint", Color) = (1,1,1,1)
        _Skin ("Portrait edge", Color) = (.65,.42,.29,1)
    }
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
            #pragma multi_compile_local __ FABRIC PORTRAIT CANOPY WINDOW BARK
            #include "UnityCG.cginc"
            sampler2D _MainTex, _SecondFace;
            float4 _Features, _ResidentCloth;
            float4 _Tint, _Skin;
            float3 _DinnerLight, _BedroomLight, _YardLight;
            float _TulayNight;
            struct Out
            {
                float4 pos : SV_POSITION;
                half3 color : COLOR0;
                float2 uv : TEXCOORD0;
                UNITY_FOG_COORDS(1)
            };

            half localLight(float3 light, float3 p, float3 n)
            {
                float3 delta = light-p;
                float d = dot(delta,delta);
                return saturate(0.62 + 0.38*dot(n,delta)*rsqrt(d+0.01))/(1+0.24*d);
            }

            Out vert(appdata_full v)
            {
                Out o;
                float3 p = mul(unity_ObjectToWorld,v.vertex).xyz;
                half3 n = UnityObjectToWorldNormal(v.normal);
                #if defined(PORTRAIT)
                    // The face texture already carries fine nose and eyelid shading.
                    n = normalize(lerp(n,normalize(_WorldSpaceCameraPos-p),.59));
                #endif
                half sun = saturate(dot(n,half3(.49,.68,-.54)));
                #if defined(WINDOW)
                    half glow = saturate(1.18 - abs(p.y-1.55)*.75);
                    o.color = lerp(half3(.23,.31,.30),half3(.91,.50,.17)*glow,_TulayNight);
                #elif defined(CANOPY)
                    // The baked canopy also contains rocks. Only move high leaves.
                    float motion = saturate((p.y-1.7)*.17) * saturate((v.color.g-v.color.r)*12);
                    float breeze = sin(p.z*.56 + p.x*.23 + _Time.y*1.35);
                    float flutter = sin(dot(p,float3(2.7,3.1,1.8)) + _Time.y*3.7);
                    p.x += motion*(.096*breeze+.022*flutter);
                    p.z += motion*.038*sin(p.x*.7 + _Time.y*1.1);
                    half mottling = .94+.06*sin(p.x*4+p.y*5)*sin(p.z*4-p.y*3);
                    o.color = v.color.rgb * lerp(half3(1.04,.96,.73),half3(.19,.30,.42),_TulayNight)
                        * (.76+.34*sun)*mottling;
                #else
                    half warm = localLight(_DinnerLight,p,n) + localLight(_BedroomLight,p,n)
                              + localLight(_YardLight,p,n);
                    half3 diffuse = lerp(half3(.62,.55,.49)+sun*half3(.50,.43,.32),
                                        half3(.19,.27,.36)+sun*half3(.13,.20,.27),_TulayNight);
                    if(p.z < -900) diffuse += half3(.28,.205,.14);
                    diffuse += half3(1,.78,.54) * warm * lerp(.54,1.13,_TulayNight);
                    #if defined(FABRIC) || defined(PORTRAIT)
                        half edge = 1-saturate(dot(n,normalize(_WorldSpaceCameraPos-p)));
                        o.color = _Tint.rgb * (diffuse+half3(.055,.085,.10)+edge*edge*half3(.13,.14,.15));
                    #else
                        o.color = v.color.rgb * lerp(diffuse,half3(1,1,1),v.color.a);
                    #endif
                #endif
                o.pos = mul(UNITY_MATRIX_VP,float4(p,1));
                o.uv = v.texcoord.xy;
                #if defined(CANOPY)
                    float3 plantPos=v.vertex.xyz;
                    o.uv=float2(plantPos.x+.43*plantPos.z,plantPos.y+.57*plantPos.z)*1.8;
                #endif
                #if defined(BARK)
                    o.uv = float2((p.x*.87+p.z*.52)*15,p.y*1.8);
                #endif
                UNITY_TRANSFER_FOG(o,o.pos);
                return o;
            }

            fixed4 frag(Out i) : SV_Target
            {
                half3 c = i.color;
                #if defined(CANOPY)
                    half grain=tex2D(_MainTex,i.uv).r-.5;
                    c*=1+grain*half3(.46,.35,.21);
                #endif
                #if defined(FABRIC) || defined(PORTRAIT)
                    float2 portraitUV = i.uv;
                    #if defined(PORTRAIT)
                        portraitUV.x += (i.uv.x-.5)*_Features.y*saturate(1-abs(i.uv.y-.52)*4);
                        portraitUV.y += _Features.z*sin(i.uv.y*6.283)*.32;
                    #endif
                    half3 tex = tex2D(_MainTex,portraitUV).rgb;
                    #if defined(FABRIC)
                        half grain = dot(tex,half3(.3,.59,.11));
                        tex = lerp(tex,_ResidentCloth.rgb*(.86+.49*grain),_ResidentCloth.a);
                    #endif
                    #if defined(PORTRAIT)
                        tex = lerp(tex,tex2D(_SecondFace,portraitUV).rgb,_Features.x);
                        // Blend before the photo backdrop reaches the jaw or temple.
                        half width = lerp(.205,.345,smoothstep(.04,.36,i.uv.y));
                        half mask = 1-smoothstep(width-.085,width,abs(i.uv.x-.5));
                        mask *= smoothstep(.01,.105,i.uv.y);
                        tex = lerp(_Skin.rgb,tex*half3(.97,.92,.88),mask);
                    #endif
                    c *= tex;
                #endif
                #if defined(BARK)
                    float grain = i.uv.x + .41*sin(i.uv.y*2.3+i.uv.x*.24);
                    half ridges = sin(grain*2.1) * sin(grain*.77+i.uv.y);
                    half furrow = smoothstep(.68,.99,sin(grain*3.6+i.uv.y*.53));
                    c *= 1.04 + .12*ridges - .22*furrow;
                #endif
                UNITY_APPLY_FOG(i.fogCoord,c);
                return fixed4(c,1);
            }
            ENDCG
        }
        UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
    }
}
