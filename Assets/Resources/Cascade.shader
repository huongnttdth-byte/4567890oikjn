Shader "CuuThien/Cascade" {
 Properties { _Color("Tint",Color)=(.35,.79,.94,.8) }
 SubShader { Tags { "Queue"="Transparent" "RenderType"="Transparent" } Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
 Pass { CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_fog
 #include "UnityCG.cginc"
 fixed4 _Color;
 struct v2f { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; UNITY_FOG_COORDS(1) };
 v2f vert(appdata_base v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord.xy;UNITY_TRANSFER_FOG(o,o.pos);return o;}
 fixed4 frag(v2f i):SV_Target {float a=i.uv.x;float b=i.uv.y+_Time.y*.8;float streak=pow(.5+.5*sin(a*76+sin(b*23)*1.6),3);float foam=pow(.5+.5*sin(b*71+a*16),6);float edge=smoothstep(0,.13,a)*smoothstep(0,.13,1-a);fixed4 c=fixed4(lerp(_Color.rgb,float3(.92,.99,1),saturate(streak*.65+foam*.45)),edge*_Color.a);UNITY_APPLY_FOG(i.fogCoord,c);return c;}
 ENDCG }
 }
}
