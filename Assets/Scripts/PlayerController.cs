using UnityEngine;
namespace CuuThien {
 public class PlayerController : MonoBehaviour {
 public CharacterController cc; public Avatar avatar; public Game game; public int flight; public float hp=100,qi=100,invuln,attackAnim; public float MaxHP=>100+game.data.realm*25; public float MaxQi=>100+game.data.realm*15; public Vector3 move; float vertical; Vector3 flightVelocity; public bool moved,looked,jumped,ran,boosted,rose,turned,landed,dodged; public int combo; public float nextAttack,nextSkill,nextDodge; public bool OnGround=>cc.isGrounded;
 public void Init(Game g){game=g;avatar=Avatar.Create("Tu si",null,World.Spawn,new Color(.12f,.49f,.58f));avatar.root.SetParent(transform,false);avatar.root.localPosition=Vector3.zero;cc=gameObject.AddComponent<CharacterController>();cc.height=2.5f;cc.radius=.46f;cc.center=Vector3.zero;hp=MaxHP;qi=MaxQi;}
 void Update(){if(!game||game.paused)return;float dt=Time.deltaTime;invuln=Mathf.Max(0,invuln-dt);qi=Mathf.Min(MaxQi,qi+dt*(flight>0?3:8));var input=game.input;Vector2 axis=input.Move;Vector3 f=Quaternion.Euler(0,game.cam.yaw,0)*Vector3.forward;Vector3 r=Quaternion.Euler(0,game.cam.yaw,0)*Vector3.right;move=Vector3.ClampMagnitude(f*axis.y+r*axis.x,1);if(move.sqrMagnitude>.02f){moved=true;transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(move),dt*12);}
 if(input.Down("sword",KeyCode.F))ToggleFlight(1);if(input.Down("wing",KeyCode.G))ToggleFlight(2);if(input.Down("jump",KeyCode.Space)&&flight==0&&cc.isGrounded){vertical=8;jumped=true;}
 bool boost=input.Hold("boost",KeyCode.LeftShift);if(boost&&move.magnitude>.1f){if(flight>0)boosted=true;else ran=true;}
 if(flight>0){float y=(input.Hold("jump",KeyCode.Space)?1:0)-(input.Hold("descend",KeyCode.LeftControl)?1:0);if(y>0)rose=true;if(Mathf.Abs(axis.x)>.1f)turned=true;float speed=flight==1?54:game.data.basicWingSelected?38:50;if(boost&&qi>4){speed*=2.5f;qi=Mathf.Max(0,qi-dt*4);}if(input.Hold("brake",KeyCode.X))speed*=.17f;// Mobile joystick steers in 3D relative to the camera; PC retains its old controls.
 Vector3 desired=move;
 if(input.Mobile){Vector3 aim=Quaternion.Euler(game.cam.pitch,game.cam.yaw,0)*Vector3.forward;
 desired=Vector3.ClampMagnitude(aim*axis.y+r*axis.x,1);}
 if(Mathf.Abs(y)>.01f){desired.y=y*.85f;if(input.Mobile)desired=Vector3.ClampMagnitude(desired,1);}
 if(desired.y>.08f)rose=true;
 vertical=desired.y*speed;
 bool braking=input.Hold("brake",KeyCode.X)||desired.sqrMagnitude<.001f;
 flightVelocity=Vector3.MoveTowards(flightVelocity,desired*speed,dt*(braking?360:180));
 cc.Move(flightVelocity*dt);}else{vertical=cc.isGrounded&&vertical<0?-2:vertical-22*dt;cc.Move((move*(boost?9:5.2f)+Vector3.up*vertical)*dt);}
 if(input.Down("dodge",KeyCode.Q)&&Time.time>=nextDodge&&qi>=10){qi-=10;invuln=.45f;nextDodge=Time.time+1.1f;cc.Move((move.sqrMagnitude>.01f?move:transform.forward)*4);dodged=true;game.fx.Pulse(transform.position,2,Color.cyan);game.audio.Play(2);}
 if(input.Down("attack",KeyCode.Mouse0))Attack(false);if(input.Down("skill",KeyCode.E))Attack(true);if(input.Down("teleport",KeyCode.T))game.TryTeleport();
 if(transform.position.y<-120||transform.position.y>World.Ceiling||Mathf.Abs(transform.position.x)>World.HalfExtent||Mathf.Abs(transform.position.z)>World.HalfExtent){Warp(World.Spawn);flight=0;game.Note("Đã trở về điểm an toàn.");}
 attackAnim=Mathf.Max(0,attackAnim-dt*2.8f);avatar.basicWing=game.data.basicWingSelected;avatar.wingQuality=game.data.quality;avatar.Animate((flight>0?flightVelocity.magnitude:move.magnitude*(boost?8:5)),flight,attackAnim,axis.x,boost);}
 public void ToggleFlight(int mode){if(mode==1&&!game.data.sword||mode==2&&!game.data.wings){game.Note("Chưa mở khóa phương tiện.");return;}if(flight==mode){flight=0;vertical=0;flightVelocity=Vector3.zero;landed=true;}else{flight=mode;flightVelocity=Vector3.zero;if(game.input.Mobile)game.cam.pitch=0;cc.Move(Vector3.up*1.4f);game.fx.Pulse(transform.position,2,Color.cyan);if(mode==2&&!game.data.basicWingSelected){game.fx.Pulse(transform.position,3,new Color(1,.74f,.25f));game.Note("Long Phượng Thiên Dực — khai dực!");}game.audio.Play(2);}}
 public void Attack(bool skill){if(skill){if(Time.time<nextSkill||qi<22)return;nextSkill=Time.time+4;qi-=22;game.skills++;}else{if(Time.time<nextAttack)return;combo=Time.time-nextAttack<.65f?combo%3+1:1;nextAttack=Time.time+.38f;game.attacks++;}attackAnim=1;float range=skill?15:4.8f;game.fx.Slash(transform.position+transform.forward*1.3f,transform.rotation,skill?5:2,skill?new Color(.32f,.82f,1):new Color(1,.79f,.28f));game.audio.Play(skill?1:0);foreach(var e in game.enemies.ToArray()){if(!e||e.dead)continue;Vector3 delta=e.transform.position-transform.position;if(delta.magnitude<=range+e.radius&&(skill||Vector3.Dot(transform.forward,delta.normalized)>.05f))e.Hit((skill?38:16+combo*3)+game.data.realm*5+game.data.weapon*3);}}
 public void Hit(float d){if(invuln>0||game.paused)return;hp-=d;invuln=.25f;game.fx.Pulse(transform.position,1,Color.red);if(hp<=0){game.trial?.Abort("Trọng thương — độ kiếp thất bại.");hp=MaxHP;qi=MaxQi;flight=0;Warp(World.Spawn);game.Note("Trọng thương: hồi sinh tại Thanh Vân.");game.ResetEnemies();}}
 public void Warp(Vector3 p){cc.enabled=false;transform.position=p;cc.enabled=true;vertical=0;flightVelocity=Vector3.zero;avatar?.ClearWingTrails();}
 }
}
