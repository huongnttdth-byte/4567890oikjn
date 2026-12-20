using UnityEngine;
namespace CuuThien {
 public static class FlightJoystickHUD {
 static Texture2D ring,knob;
 static Texture2D Circle(bool outer){
  const int size=192; var tex=new Texture2D(size,size,TextureFormat.RGBA32,false);tex.name=outer?"Joystick ring":"Joystick knob";tex.wrapMode=TextureWrapMode.Clamp;tex.filterMode=FilterMode.Bilinear;
  var pixels=new Color[size*size];for(int y=0;y<size;y++)for(int x=0;x<size;x++){
   float r=new Vector2((x+.5f)/size*2-1,(y+.5f)/size*2-1).magnitude;
   float edge=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.985f,1,r));
   float line=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.955f,.98f,r));
   Color c=Color.Lerp(outer?new Color(.07f,.18f,.19f,.56f):new Color(.63f,.76f,.75f,.64f),new Color(.87f,.96f,.95f,.91f),line);c.a*=edge;pixels[y*size+x]=c;
  }tex.SetPixels(pixels);tex.Apply(false,true);return tex;
 }
 public static void Draw(Vector2 move,bool flying,GUIStyle label){
  if(!ring)ring=Circle(true);if(!knob)knob=Circle(false);
  Vector2 c=GameInput.StickCenter;float sx=GameInput.StickXScale;
  GUI.DrawTexture(new Rect(c.x-84*sx,c.y-84,168*sx,168),ring);
  GUIStyle centered=new GUIStyle(label){alignment=TextAnchor.MiddleCenter,fontSize=20};
  GUI.Label(new Rect(c.x-125,c.y-114,250,27),flying?"Điều khiển phi hành":"Di chuyển",centered);
  GUI.Label(new Rect(c.x-15*sx,c.y-78,30*sx,25),"▲",centered);
  GUI.Label(new Rect(c.x-15*sx,c.y+53,30*sx,25),"▼",centered);
  GUI.Label(new Rect(c.x-78*sx,c.y-13,25*sx,26),"◀",centered);
  GUI.Label(new Rect(c.x+53*sx,c.y-13,25*sx,26),"▶",centered);
  Vector2 k=c+new Vector2(move.x*50*sx,-move.y*50);
  GUI.DrawTexture(new Rect(k.x-31*sx,k.y-31,62*sx,62),knob);
 }
 }
}
