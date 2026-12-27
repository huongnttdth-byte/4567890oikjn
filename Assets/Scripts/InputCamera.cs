using UnityEngine;
using System.Collections.Generic;
namespace CuuThien {
 public class GameInput {
 public bool Mobile=>Application.isMobilePlatform; public Vector2 touchMove,touchLook; readonly HashSet<string> held=new HashSet<string>();readonly Dictionary<string,int> pressed=new Dictionary<string,int>();
 public Vector2 Move=>Mobile?touchMove:new Vector2((Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.A)?1:0),(Input.GetKey(KeyCode.W)?1:0)-(Input.GetKey(KeyCode.S)?1:0));
 public bool Down(string a,KeyCode k)=>Mobile?(pressed.TryGetValue(a,out int frame)&&Time.frameCount==frame):Input.GetKeyDown(k);public bool Hold(string a,KeyCode k)=>Mobile?held.Contains(a):Input.GetKey(k);
 // Fixed joystick in HUD coordinates. Compensate for the stretched HUD matrix
 // so the ring and its touch area remain circular on wide phones.
 public static Vector2 StickCenter=>new Vector2(140,570);
 public static float StickXScale=>720f*Screen.width>0? (1280f*Screen.height)/(720f*Screen.width):1f;
 const float StickRadius=84f, DeadZone=.13f;
 int stickFinger=-1; readonly Dictionary<int,string> roles=new Dictionary<int,string>();
 static Vector2 StickDelta(Vector2 p)=>new Vector2((p.x-StickCenter.x)/StickXScale,StickCenter.y-p.y);
 public void Tick(bool active){
  if(!Mobile)return;
  touchMove=Vector2.zero;touchLook=Vector2.zero;
  var prev=new HashSet<string>(held);held.Clear();
  if(!active){roles.Clear();stickFinger=-1;pressed.Clear();return;}
  var live=new HashSet<int>();
  foreach(Touch t in Input.touches){
   if(t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled)continue;
   int id=t.fingerId;live.Add(id);
   Vector2 p=new Vector2(t.position.x*1280f/Screen.width,(Screen.height-t.position.y)*720f/Screen.height);
   if(t.phase==TouchPhase.Began){
    string role="ignore";
    if(stickFinger<0&&StickDelta(p).magnitude<=StickRadius+12){stickFinger=id;role="stick";}
    else {foreach(var kv in Buttons)if(kv.Value.Contains(p)){role=kv.Key;break;}
     if(role=="ignore"&&p.x>330&&p.y>220&&p.x<865)role="look";}
    roles[id]=role;
   }
   if(!roles.TryGetValue(id,out string kind))continue;
   if(kind=="stick"){
    Vector2 raw=StickDelta(p)/StickRadius;float length=raw.magnitude;
    if(length>DeadZone)touchMove=raw.normalized*Mathf.Clamp01((length-DeadZone)/(1-DeadZone));
   }else if(kind=="look")touchLook+=t.deltaPosition*(.16f*720f/Screen.height);
   else if(Buttons.ContainsKey(kind)){held.Add(kind);if(!prev.Contains(kind))pressed[kind]=Time.frameCount;}
  }
  foreach(int id in new List<int>(roles.Keys))if(!live.Contains(id)){roles.Remove(id);if(id==stickFinger)stickFinger=-1;}
 }
 public static readonly Dictionary<string,Rect> Buttons=new Dictionary<string,Rect>{{"attack",new Rect(1130,570,115,115)},{"skill",new Rect(1010,575,105,80)},{"dodge",new Rect(1135,465,110,80)},{"jump",new Rect(1015,470,105,80)},{"descend",new Rect(1015,380,105,75)},{"boost",new Rect(1135,375,110,75)},{"sword",new Rect(890,575,105,80)},{"wing",new Rect(890,480,105,80)},{"teleport",new Rect(890,390,105,75)},{"interact",new Rect(890,300,105,75)},{"brake",new Rect(1015,290,105,75)}};
 }
 public class CameraSystem:MonoBehaviour {public Game game; public float yaw,pitch=16;Camera cam;public void Init(Game g){game=g;cam=gameObject.AddComponent<Camera>();cam.nearClipPlane=.12f;cam.farClipPlane=6800;cam.clearFlags=CameraClearFlags.Skybox;cam.backgroundColor=new Color(.35f,.55f,.68f);gameObject.AddComponent<AudioListener>();gameObject.tag="MainCamera";}
 void LateUpdate(){if(!game||!game.Ready||!game.player)return;if(game.Intro){float a=Time.unscaledTime*.14f;var focus=new Vector3(0,8,20);transform.position=focus+new Vector3(Mathf.Sin(a)*48,24,Mathf.Cos(a)*48);transform.LookAt(focus);return;}if(!game.paused){Vector2 look=game.input.Mobile?game.input.touchLook:(Input.GetMouseButton(1)?new Vector2(Input.GetAxisRaw("Mouse X")*3,Input.GetAxisRaw("Mouse Y")*3):Vector2.zero);yaw+=look.x;pitch=Mathf.Clamp(pitch-look.y,game.input.Mobile&&game.player.flight>0?-65:-18,65);if(look.sqrMagnitude>.001f)game.player.looked=true;}var p=game.player.transform.position+Vector3.up*.65f;var rot=Quaternion.Euler(pitch,yaw,0);float dist=game.player.flight==2&&!game.data.basicWingSelected?19:game.player.flight>0?14:6.8f;Vector3 dir=rot*Vector3.back; if(Physics.SphereCast(p,.2f,dir,out RaycastHit hit,dist,~0,QueryTriggerInteraction.Ignore)&&hit.collider!=game.player.cc)dist=Mathf.Max(1,hit.distance-.25f);transform.position=Vector3.Lerp(transform.position,p+dir*dist,1-Mathf.Exp(-Time.deltaTime*12));transform.rotation=rot;cam.fieldOfView=Mathf.Lerp(cam.fieldOfView,game.player.flight>0&&game.input.Hold("boost",KeyCode.LeftShift)?85:65,Time.deltaTime*4);}
 }
}
