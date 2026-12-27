using UnityEngine;
namespace CuuThien {
 public static class EnhancedUI {
  static Texture2D panel,normal,pressed,round,roundActive;static GUIStyle action,center;
  static Texture2D Make(int w,int h,bool circular,bool hot){var tex=new Texture2D(w,h,TextureFormat.RGBA32,false);tex.wrapMode=TextureWrapMode.Clamp;tex.filterMode=FilterMode.Bilinear;var px=new Color[w*h];for(int y=0;y<h;y++)for(int x=0;x<w;x++){float u=(x+.5f)/w,v=(y+.5f)/h;float r=new Vector2(u*2-1,v*2-1).magnitude;float edge=circular?1-r:Mathf.Min(Mathf.Min(u,1-u),Mathf.Min(v,1-v));Color c=Color.Lerp(hot?new Color(.14f,.35f,.39f,.98f):new Color(.025f,.075f,.115f,.94f),new Color(.12f,.22f,.26f,.94f),v);if(edge<(circular?.065f:.045f))c=new Color(.81f,.65f,.32f,.94f);if(circular)c.a*=Mathf.SmoothStep(0,1,Mathf.Clamp01(edge*55));px[y*w+x]=c;}tex.SetPixels(px);tex.Apply(false,true);return tex;}
  public static void Panel(Rect r){if(!panel)panel=Make(128,128,false,false);GUI.DrawTexture(r,panel);}
  public static GUIStyle Action(){if(action==null){normal=Make(128,64,false,false);pressed=Make(128,64,false,true);action=new GUIStyle(GUI.skin.button){fontSize=20,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter,wordWrap=true};action.normal.background=normal;action.normal.textColor=new Color(.95f,.94f,.83f);action.hover.background=pressed;action.hover.textColor=Color.white;action.active.background=pressed;action.active.textColor=Color.white;action.border=new RectOffset(6,6,6,6);}return action;}
  public static void TouchButton(Rect r,string label,GUIStyle font,bool active){if(!round){round=Make(128,128,true,false);roundActive=Make(128,128,true,true);}float sx=GameInput.StickXScale;float size=Mathf.Min(r.height,r.width/sx);Rect icon=new Rect(r.center.x-size*sx/2,r.center.y-size/2,size*sx,size);GUI.DrawTexture(icon,active?roundActive:round);if(center==null)center=new GUIStyle(font){fontSize=16,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter,wordWrap=true};GUI.Label(r,label,center);}
 }
}
