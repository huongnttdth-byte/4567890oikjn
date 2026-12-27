Shader "CuuThien/MountainSurface" {
 Properties { _Color("Tint",Color)=(.5,.6,.5,1) }
 SubShader { Tags { "RenderType"="Opaque" } LOD 200
 CGPROGRAM
 #pragma surface surf Lambert addshadow
 #pragma target 3.0
 fixed4 _Color;
 struct Input { float3 worldPos; float3 worldNormal; };
 void surf(Input IN, inout SurfaceOutput o) {
  float3 p=IN.worldPos; float slope=saturate((IN.worldNormal.y-.23)*1.5);
  float bands=.5+.5*sin(p.y*.085+sin(p.x*.041)*1.8+sin(p.z*.062));
  float grain=.5+.5*sin(p.x*.73+sin(p.z*.51)*2)*sin(p.y*.61+p.z*.43);
  float3 rock=lerp(float3(.20,.28,.32),float3(.47,.51,.48),bands*.65+grain*.12);
  float3 moss=lerp(_Color.rgb*.72,_Color.rgb*1.35,bands*.55+grain*.18);
  float snow=smoothstep(520,720,p.y)*saturate((IN.worldNormal.y-.45)*2);
  o.Albedo=lerp(lerp(rock,moss,slope),float3(.76,.85,.89),snow);o.Alpha=1;
 }
 ENDCG }
 Fallback "Diffuse"
}
