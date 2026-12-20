Shader "CuuThien/CelestialFeather" {
 SubShader { Tags { "RenderType"="Opaque" "Queue"="Geometry" } Cull Off
 Pass { CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 struct app { float4 vertex:POSITION; float3 normal:NORMAL; fixed4 color:COLOR; };
 struct v2f { float4 pos:SV_POSITION; half3 normal:TEXCOORD0; fixed4 color:COLOR; UNITY_FOG_COORDS(1) };
 #pragma multi_compile_fog
 v2f vert(app v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.normal=UnityObjectToWorldNormal(v.normal);o.color=v.color;UNITY_TRANSFER_FOG(o,o.pos);return o;}
 fixed4 frag(v2f i):SV_Target { half light=.72+.28*abs(dot(normalize(i.normal),normalize(half3(.35,.75,-.55))));fixed4 c=fixed4(i.color.rgb*light,1);UNITY_APPLY_FOG(i.fogCoord,c);return c; }
 ENDCG }
 } Fallback Off
}
