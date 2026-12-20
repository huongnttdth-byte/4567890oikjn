Shader "CuuThien/CelestialEnergy" {
 SubShader { Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" } Cull Off ZWrite Off Blend SrcAlpha One
 Pass { CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 struct app { float4 vertex:POSITION; fixed4 color:COLOR; float2 uv:TEXCOORD0; };
 struct v2f { float4 pos:SV_POSITION; fixed4 color:COLOR; float2 uv:TEXCOORD0; };
 v2f vert(app v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.color=v.color;o.uv=v.uv;return o;}
 fixed4 frag(v2f i):SV_Target { half edge=saturate(1-abs(i.uv.y*2-1)); return fixed4(i.color.rgb,i.color.a*edge); }
 ENDCG }
 } Fallback Off
}
