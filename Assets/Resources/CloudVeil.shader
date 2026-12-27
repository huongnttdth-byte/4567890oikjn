Shader "CuuThien/CloudVeil" {
 Properties { _Color("Tint",Color)=(.85,.92,1,.55) }
 SubShader { Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" } Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Back
 Pass { CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_fog
 #include "UnityCG.cginc"
 fixed4 _Color;
 struct v2f { float4 pos:SV_POSITION; float3 normal:TEXCOORD0; float3 view:TEXCOORD1; float3 p:TEXCOORD2; UNITY_FOG_COORDS(3) };
 v2f vert(appdata_base v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.p=v.vertex.xyz;o.normal=v.normal;o.view=ObjSpaceViewDir(v.vertex);UNITY_TRANSFER_FOG(o,o.pos);return o;}
 fixed4 frag(v2f i):SV_Target { float rim=abs(dot(normalize(i.normal),normalize(i.view))); float n=.5+.5*sin(i.p.x*16+sin(i.p.z*14)+_Time.y*.15)*sin(i.p.y*12+i.p.z*9);fixed4 c=fixed4(_Color.rgb*(.85+.15*n),_Color.a*smoothstep(.06,.82,rim)*(.65+.35*n));UNITY_APPLY_FOG(i.fogCoord,c);return c;}
 ENDCG }
 }
}
