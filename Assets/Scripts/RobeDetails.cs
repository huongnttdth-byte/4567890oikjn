using UnityEngine;
using System.Collections.Generic;
namespace CuuThien {
 public sealed class RobeDetails : MonoBehaviour {
  Transform[] panels; Avatar avatar;
  public static void Add(Avatar a){var r=a.body.gameObject.AddComponent<RobeDetails>();r.avatar=a;r.panels=new Transform[4];Color trim=new Color(.92f,.74f,.39f);for(int i=0;i<4;i++){float angle=45+i*90;var t=new GameObject("Silk skirt panel").transform;t.SetParent(a.body,false);t.localPosition=new Vector3(0,-.18f,0);t.localRotation=Quaternion.Euler(0,angle,0);r.panels[i]=t;var v=new List<Vector3>();var tr=new List<int>();for(int y=0;y<=7;y++){float f=y/7f;float w=Mathf.Lerp(.22f,.37f,f);for(int x=0;x<=4;x++){float u=x/4f;v.Add(new Vector3((u*2-1)*w,-f*.95f,.26f+.13f*f+Mathf.Sin(u*Mathf.PI)*.035f));if(y<7&&x<4){int k=y*5+x;tr.AddRange(new[]{k,k+5,k+1,k+1,k+5,k+6,k+1,k+5,k,k+6,k+5,k+1});}}}var m=new Mesh();m.SetVertices(v);m.SetTriangles(tr,0);m.RecalculateNormals();Art.MeshObj("Layered robe",t,m,Art.Mat(a.cloth*.78f+new Color(.07f,.07f,.07f,0)));Art.Beam("Gold hem",t,new Vector3(-.35f,-.94f,.39f),new Vector3(.35f,-.94f,.39f),.023f,trim);}
  for(int s=-1;s<=1;s+=2){Art.Beam("Embroidered lapel",a.body,new Vector3(s*.27f,.47f,.27f),new Vector3(-s*.18f,-.16f,.28f),.035f,trim);Art.Part("Shoulder armor",PrimitiveType.Sphere,a.body,new Vector3(s*.38f,.43f,0),new Vector3(.37f,.13f,.42f),new Color(.13f,.19f,.27f));}Art.Part("Jade belt jewel",PrimitiveType.Sphere,a.body,new Vector3(0,-.25f,.31f),new Vector3(.17f,.17f,.09f),Color.cyan,false,true);}
  void LateUpdate(){if(avatar==null)return;float f=avatar.sword&&avatar.sword.gameObject.activeSelf?1:avatar.wingL&&avatar.wingL.gameObject.activeSelf?1:0;for(int i=0;i<panels.Length;i++){float a=45+i*90;panels[i].localRotation=Quaternion.Euler((Mathf.Sin(Time.time*5+i)*3+f*12)*Mathf.Cos(a*Mathf.Deg2Rad),a,Mathf.Sin(Time.time*4+i)*3);}}
 }
}
