Shader "Tulay/ShopInk" {
 Properties { _MainTex ("Font", 2D) = "white" {} }
 SubShader {
  Tags { "Queue"="Transparent" "RenderType"="Transparent" }
  Pass {
   ZTest LEqual ZWrite Off Cull Back
   Blend SrcAlpha OneMinusSrcAlpha
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   sampler2D _MainTex;
   struct Ink { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; fixed4 tint:COLOR; };
   Ink vert(appdata_full v) {
    Ink o;
    o.pos=UnityObjectToClipPos(v.vertex);
    o.uv=v.texcoord.xy;
    o.tint=v.color;
    return o;
   }
   fixed4 frag(Ink i):SV_Target {
    return fixed4(i.tint.rgb,i.tint.a*tex2D(_MainTex,i.uv).a);
   }
   ENDCG
  }
 }
}
