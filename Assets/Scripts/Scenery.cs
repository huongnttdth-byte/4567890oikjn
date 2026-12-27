using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;
namespace CuuThien {
 public static class Scenery {
  static Material rock,cloud,water;
  static Material Get(ref Material m,string shader,Color c){if(!m){m=new Material(Resources.Load<Shader>(shader));m.color=c;}return m;}
  public static Material Rock=>Get(ref rock,"MountainSurface",new Color(.28f,.47f,.34f));
  public static void Cloud(GameObject g){var r=g.GetComponent<Renderer>();r.sharedMaterial=Get(ref cloud,"CloudVeil",new Color(.86f,.93f,1,.62f));r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;}
  public static void Cascade(Transform parent,Vector3 top,float h,float w){var v=new List<Vector3>();var uv=new List<Vector2>();var tri=new List<int>();for(int y=0;y<=16;y++){float t=y/16f;float width=w*(1+.4f*t);for(int x=0;x<=8;x++){float u=x/8f;v.Add(new Vector3((u-.5f)*width,-t*h,Mathf.Sin(u*6.28f+t*3)*w*.09f));uv.Add(new Vector2(u,1-t*h/40));if(y<16&&x<8){int k=y*9+x;tri.AddRange(new[]{k,k+9,k+1,k+1,k+9,k+10});}}}var m=new Mesh();m.SetVertices(v);m.SetUVs(0,uv);m.SetTriangles(tri,0);m.RecalculateNormals();m.RecalculateBounds();var g=Art.MeshObj("Flowing celestial waterfall",parent,m,Get(ref water,"Cascade",new Color(.31f,.72f,.91f,.87f)));g.transform.position=top;g.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;}
  public static void Decorate(World w){for(int i=1;i<World.Sites.Length;i++){Vector3 p=World.Sites[i];Color c=i==6?new Color(1,.71f,.18f):new Color(.25f,.85f,1);for(int j=0;j<4;j++){float a=j*Mathf.PI*.5f;Vector3 q=p+new Vector3(Mathf.Cos(a)*26,0,Mathf.Sin(a)*26);Art.Part("Jade lantern base",PrimitiveType.Cylinder,w.transform,q-Vector3.up*.8f,new Vector3(2,.9f,2),new Color(.26f,.37f,.39f));Art.Beam("Lantern pole",w.transform,q,q+Vector3.up*4,.28f,new Color(.3f,.35f,.32f));Art.MeshObj("Spirit lantern",w.transform,Art.Blade(2,.55f),Art.Mat(c,true)).transform.SetPositionAndRotation(q+Vector3.up*4.2f,Quaternion.Euler(-90,0,0));}var ring=Art.MeshObj("Sky landmark halo",w.transform,Art.Ring(i==6?58:31,.18f),Art.Mat(c,true));ring.transform.position=p+Vector3.up*28;ring.AddComponent<Spin>();}}
 }
}
