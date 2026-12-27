using UnityEngine;
using System.Collections.Generic;
namespace CuuThien {
 public class FarmRegion {
  public string name, enemy; public Vector3 center; public Color color; public int tier; public bool air;
  public FarmRegion(string n,string e,Vector3 p,Color c,int t,bool a=false){name=n;enemy=e;center=p;color=c;tier=t;air=a;}
  public int XP=>25+tier*15; public int Stones=>8+tier*5; public float Respawn=>12+tier*2;
 }
 public class FarmSystem {
  public static readonly FarmRegion[] Regions={
   new FarmRegion("Thanh Vân Cốc","Sơn Yêu",new Vector3(-32,1.4f,48),new Color(.33f,.68f,.34f),0),
   new FarmRegion("Rừng Trúc Huyền Âm","Trúc Linh Hộ Vệ",World.Sites[1]+new Vector3(0,0,9),new Color(.18f,.72f,.53f),1),
   new FarmRegion("Vân Thác Thiên Tuyền","Thủy Linh",World.Sites[2]+new Vector3(0,0,9),new Color(.18f,.69f,1),2),
   new FarmRegion("Thanh Vân Ngoại Môn","Kiếm Khôi",World.Sites[3]+new Vector3(0,0,9),new Color(.85f,.57f,.24f),3),
   new FarmRegion("Kiếm Đài Trên Mây","Vân Dực Kiếm Linh",World.Sites[4]+new Vector3(0,3,9),new Color(.75f,.87f,1),4,true),
   new FarmRegion("Phù Không Đảo Quần","Lôi Vũ Thiên Yêu",World.Sites[5]+new Vector3(0,5,9),new Color(.68f,.32f,1),5,true),
   new FarmRegion("Thiên Môn Đỉnh","Thiên Môn Hộ Pháp",World.Sites[6]+new Vector3(29,0,18),new Color(1,.72f,.18f),6),
   new FarmRegion("Địa cung","U Minh Quỷ Vệ",new Vector3(950,-80.5f,-756),new Color(.65f,.23f,.65f),7),
   new FarmRegion("Long Phượng Đảo","Kim Vũ Linh Thú",World.Sites[7]+new Vector3(0,4,10),new Color(1,.66f,.19f),8,true),
   new FarmRegion("Lôi Vân Thiên Vực","Tử Lôi Ma Linh",World.Sites[8]+new Vector3(0,5,10),new Color(.53f,.24f,1),9,true),
   new FarmRegion("Cửu Thiên Tiên Cung","Tiên Cung Kiếm Vệ",World.Sites[9]+new Vector3(0,0,10),new Color(.55f,.9f,1),10),
   new FarmRegion("Vạn Giới Thiên Đài","Vạn Giới Hộ Linh",World.Sites[10]+new Vector3(0,4,10),new Color(1,.42f,.15f),11,true)};
  class Slot {public EnemyAI mob; public Vector3 home; public float ready;}
  readonly Game game; readonly List<Slot>[] slots=new List<Slot>[Regions.Length]; public int target=-1; public int near=-1; float nextScan;
  public FarmSystem(Game g){game=g;for(int i=0;i<Regions.Length;i++){var region=Regions[i];slots[i]=new List<Slot>();for(int j=0;j<6;j++){float a=j*Mathf.PI/3;slots[i].Add(new Slot{home=region.center+new Vector3(Mathf.Cos(a)*9,region.air?(j%2)*4:0,Mathf.Sin(a)*9)});}var ring=Art.MeshObj("Farm marker "+region.name,g.world.transform,Art.Ring(13,.12f),Art.Mat(region.color,true));ring.transform.position=region.center-Vector3.up*(region.air?4:1.7f);}}
  public void Tick(){if(Time.time<nextScan)return;nextScan=Time.time+.35f;near=-1;float best=60;for(int i=0;i<Regions.Length;i++){var r=Regions[i];float d=Vector3.Distance(game.player.transform.position,r.center);if(d<best){best=d;near=i;}bool load=d<150&&(i<10||game.data.realm>=6);foreach(var s in slots[i]){if(!load){if(s.mob&&s.mob.gameObject.activeSelf){s.mob.ResetFight();s.mob.gameObject.SetActive(false);}continue;}if(!s.mob){s.mob=game.SpawnEnemy(s.home,false);s.mob.ConfigureFarm(i,r); }else if(s.mob.dead){if(Time.time>=s.ready)s.mob.RespawnFarm();}else if(!s.mob.gameObject.activeSelf)s.mob.gameObject.SetActive(true);}}}
  public void Killed(EnemyAI e){foreach(var s in slots[e.farmRegion])if(s.mob==e){s.ready=Time.time+Regions[e.farmRegion].Respawn;break;}}
  public string Status(){if(near>=0){int live=0;foreach(var s in slots[near])if(s.mob&&!s.mob.dead)live++;if(near>=10&&game.data.realm<6)return "Cần thăng thiên để săn quái Tiên Giới.";return "Bãi farm: "+Regions[near].enemy+" • "+live+"/6 quái";}return "";}
  public string TargetHint(){if(target<0)return "";var p=target==Regions.Length?HeavenTrial.Center:Regions[target].center;var d=p-game.player.transform.position;string n=target==Regions.Length?"Đài Độ Kiếp":Regions[target].name;float bearing=Mathf.DeltaAngle(game.cam.yaw,Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg);string arrow=Mathf.Abs(bearing)<22?"↑":Mathf.Abs(bearing)>158?"↓":bearing>0?"→":"←";return arrow+" "+n+" • "+d.magnitude.ToString("0")+" m • Δ cao "+d.y.ToString("+0;-0;0")+" m\nX "+p.x.ToString("0")+" / Z "+p.z.ToString("0");}
 }
 public class HeavenTrial {
  public static readonly Vector3 Center=new Vector3(1250,3002,1450);public const int CostXP=500,CostStones=200,StrikeCount=9;
  readonly Game game; public bool active; public int resolved; float timer; Vector3 impact; float radius; GameObject warning; readonly Color violet=new Color(.65f,.31f,1),gold=new Color(1,.76f,.25f);
  bool armed; public HeavenTrial(Game g){game=g;var t=g.world.transform;var p=Center-Vector3.up*2;Art.Part("Heaven ascension island",PrimitiveType.Cylinder,t,p-Vector3.up*2,new Vector3(92,2,92),new Color(.23f,.24f,.39f),true);Art.Part("Tribulation court",PrimitiveType.Cylinder,t,p-Vector3.up*.25f,new Vector3(84,.25f,84),new Color(.31f,.32f,.46f),true);for(int i=0;i<3;i++){var ring=Art.MeshObj("Tribulation array",t,Art.Ring(12+i*12,.20f),Art.Mat(i%2==0?gold:violet,true));ring.transform.position=p+Vector3.up*.08f;}for(int i=0;i<8;i++){float a=i*Mathf.PI/4;Vector3 q=p+new Vector3(Mathf.Cos(a)*39,0,Mathf.Sin(a)*39);Art.Part("Heaven pillar",PrimitiveType.Cylinder,t,q+Vector3.up*7,new Vector3(2.8f,7,2.8f),new Color(.31f,.34f,.49f),true);var crystal=Art.MeshObj("Thunder crystal",t,Art.Blade(9,1.4f),Art.Mat(violet,true));crystal.transform.SetPositionAndRotation(q+Vector3.up*18,Quaternion.Euler(-90,0,0));}var gate=Art.MeshObj("Ascension gate",t,Art.Ring(10,.45f),Art.Mat(gold,true));gate.transform.SetPositionAndRotation(p+new Vector3(0,12,-32),Quaternion.Euler(90,0,0));}
  public bool Nearby=>Vector3.Distance(game.player.transform.position,Center)<38;
  public string Status=>active?"Thiên kiếp "+Mathf.Min(resolved+1,9)+"/9 • "+(armed?"NÉ VÙNG SÉT!":"Tích tụ thiên lôi"):game.data.realm>=6?"Đã thăng thiên":"Độ kiếp: Hóa Giới + 500 EXP + 200 linh thạch";
  public void Start(){if(active)return;if(!Nearby||Mathf.Abs(game.player.transform.position.y-Center.y)>12){game.Note("Hãy hạ xuống Đài Độ Kiếp, cao 3.002 m.");return;}if(game.data.realm>=6){game.Note("Đã thăng thiên thành công.");return;}if(game.data.step<10||game.data.realm<5||game.data.xp<CostXP||game.data.stones<CostStones){game.Note("Cần xong tân thủ, Hóa Giới, 500 EXP và 200 linh thạch.");return;}active=true;resolved=0;armed=false;timer=1.4f;game.fx.Portal(Center);game.audio.Play(3);game.Note("Cửu Trọng Thiên Kiếp bắt đầu!");}
  public void Tick(){if(!active)return;Vector3 p=game.player.transform.position;Vector2 delta=new Vector2(p.x-Center.x,p.z-Center.z);if(delta.magnitude>39||Mathf.Abs(p.y-Center.y)>16){Abort("Rời trận pháp — độ kiếp thất bại.");return;}timer-=Time.deltaTime;if(timer>0)return;if(!armed){impact=new Vector3(p.x,Center.y-1.8f,p.z);radius=resolved<3?4.5f:resolved<6?6.5f:9f;warning=game.fx.Warning(impact,radius);armed=true;timer=resolved<3?1.65f:resolved<6?1.4f:1.15f;game.audio.Play(2);return;}ClearWarning();armed=false;Lightning(impact);Vector2 d=new Vector2(p.x-impact.x,p.z-impact.z);if(d.magnitude<=radius)game.player.Hit(30+resolved*5);if(!active)return;resolved++;if(resolved>=StrikeCount){Complete();return;}timer=resolved<6?1.2f:.85f;}
  void Lightning(Vector3 p){Color c=resolved<3?new Color(.32f,.74f,1):resolved<6?violet:gold;for(int j=0;j<3;j++){Vector3 a=p+Vector3.up*65;for(int i=0;i<7;i++){Vector3 b=i==6?p:p+Vector3.up*(65*(6-i)/7f)+new Vector3(Random.Range(-5f,5f),0,Random.Range(-5f,5f));var beam=Art.Beam("Heavenly thunder",null,a,b,j==0?.36f:.14f,j==0?Color.white:c,true);var life=beam.AddComponent<FxLife>();life.duration=.23f; a=b;}}game.fx.Pulse(p,radius,c);game.fx.Impact(p,3,c);game.audio.Play(3);}
  void ClearWarning(){if(warning)Object.Destroy(warning);warning=null;}
  public void Abort(string reason){if(!active)return;active=false;armed=false;ClearWarning();game.Note(reason);}
  void Complete(){if(!active||game.data.realm!=5)return;if(game.data.xp<CostXP||game.data.stones<CostStones){Abort("Không đủ tài nguyên thăng thiên.");return;}active=false;ClearWarning();game.data.xp-=CostXP;game.data.stones-=CostStones;game.data.realm=6;game.data.wings=true;game.data.basicWingSelected=false;game.player.hp=game.player.MaxHP;game.player.qi=game.player.MaxQi;game.fx.Portal(Center);game.fx.Pulse(Center,14,gold);game.audio.Play(1);game.Note("THĂNG THIÊN THÀNH CÔNG — Thiên Tiên!");game.Save(false);}
 }
}
