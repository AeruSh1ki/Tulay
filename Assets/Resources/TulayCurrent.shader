Shader "Tulay/Village Current"
{
    Properties { _MainTex ("Ripple slopes", 2D) = "gray" {} }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf BlinnPhong noforwardadd
        #pragma target 3.0
        sampler2D _MainTex;
        struct Input { float2 uv_MainTex; };

        void surf(Input IN, inout SurfaceOutput o)
        {
            // U follows the bends (11.35 world metres per tile). V spans 0..2.
            float2 p = IN.uv_MainTex;
            float bank = smoothstep(.65, 1, abs(p.y - 1));
            float t = _Time.y;
            float2 drift = float2(p.x - .155*t, p.y*.42);
            float2 shallows = float2(p.x - .085*t, p.y*.55);
            float a = tex2D(_MainTex, drift).g - .5;
            float b = tex2D(_MainTex, shallows).g - .5;
            float slope = lerp(a, b, bank);
            float2 fine = float2(p.x*1.87 - .32*t, p.y*.93 + slope*.035);
            float ripple = tex2D(_MainTex, fine).g - .5;
            float crest = slope + .43*ripple;
            float foam = smoothstep(.09, .19, crest + .045*bank);
            float sheen = saturate(.38 + 2.2*crest);
            half3 water = lerp(half3(.075,.175,.19), half3(.34,.49,.51), sheen);
            o.Albedo = lerp(water, half3(.78,.84,.79), foam);
            o.Emission = o.Albedo * (.055 + .12*foam);
            o.Specular = .28;
            o.Gloss = .09 + .26*sheen;
            o.Alpha = 1;
        }
        ENDCG
    }
}
