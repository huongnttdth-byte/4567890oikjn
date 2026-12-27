Shader "CuuThien/SpiritSky" {
 Properties { _SkyTint("Sky",Color)=(.35,.57,.72,1) _GroundColor("Ground",Color)=(.55,.62,.66,1) _AtmosphereThickness("Atmosphere",Float)=1.2 }
 SubShader { Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" } Cull Off ZWrite Off
 Pass { CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 struct appdata { float4 vertex:POSITION; }; struct v2f { float4 pos:SV_POSITION; float3 dir:TEXCOORD0; };
 fixed4 _SkyTint,_GroundColor; float _AtmosphereThickness;
 v2f vert(appdata v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.dir=v.vertex.xyz;return o;}
 fixed4 frag(v2f i):SV_Target {float3 d=normalize(i.dir);float h=saturate(d.y);float sun=pow(saturate(dot(d,normalize(float3(-.45,.55,.45)))),70);float3 c=lerp(_GroundColor.rgb,_SkyTint.rgb,pow(h,.55));return fixed4(c+sun*float3(.9,.55,.24),1);}
 ENDCG }
 }
}
