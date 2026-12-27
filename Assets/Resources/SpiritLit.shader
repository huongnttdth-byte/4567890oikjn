Shader "CuuThien/SpiritLit" {
 Properties { _Color("Tint",Color)=(1,1,1,1) _EmissionColor("Emission",Color)=(0,0,0,0) }
 SubShader { Tags { "RenderType"="Opaque" } LOD 200
 CGPROGRAM
 #pragma surface surf Lambert addshadow
 #pragma target 3.0
 fixed4 _Color; half4 _EmissionColor;
 struct Input { float3 worldPos; };
 void surf(Input IN, inout SurfaceOutput o) { o.Albedo=_Color.rgb; o.Emission=_EmissionColor.rgb; o.Alpha=1; }
 ENDCG
 }
 FallBack "Diffuse"
}
