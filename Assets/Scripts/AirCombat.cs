using UnityEngine;
namespace CuuThien {
 // A visible sword projectile whose swept segment determines actual damage.
 public sealed class SwordQi : MonoBehaviour {
  Game game; Vector3 direction; float damage,age; Color tint; const float Speed=65, Lifetime=.95f; static Material trailMat; static Mesh blade;
  public static void Launch(Game g,Vector3 p,Vector3 d,float amount,Color c){var obj=Art.MeshObj("Flying sword qi",null,blade?blade:(blade=Art.Blade(2.8f,.45f)),Art.Mat(c,true));obj.transform.SetPositionAndRotation(p,Quaternion.LookRotation(d));var trail=obj.AddComponent<TrailRenderer>();if(!trailMat)trailMat=new Material(Resources.Load<Shader>("CelestialEnergy"));trail.sharedMaterial=trailMat;trail.startWidth=.9f;trail.endWidth=0;trail.time=.19f;trail.startColor=c;trail.endColor=new Color(c.r,c.g,c.b,0);var b=obj.AddComponent<SwordQi>();b.game=g;b.direction=d.normalized;b.damage=amount;b.tint=c;}
  void Update(){if(!game){Destroy(gameObject);return;}if(game.paused)return;float dt=Time.deltaTime;age+=dt;Vector3 a=transform.position,b=a+direction*Speed*dt;float best=1.01f;EnemyAI hit=null;foreach(var e in game.enemies){if(!e||e.dead||!e.gameObject.activeInHierarchy||(e.boss&&!game.data.bossUnlocked))continue;Vector3 ab=b-a;float t=Mathf.Clamp01(Vector3.Dot(e.transform.position-a,ab)/Mathf.Max(.00001f,ab.sqrMagnitude));if(t<best&&Vector3.Distance(a+ab*t,e.transform.position)<e.radius+.85f){hit=e;best=t;}}
   if(Physics.Linecast(a,b,out RaycastHit wall,~0,QueryTriggerInteraction.Ignore)&&wall.collider!=game.player.cc&&wall.distance<(b-a).magnitude*best){Destroy(gameObject);return;}if(hit){hit.Hit(damage);game.fx.Pulse(a+(b-a)*best,1.5f,tint);Destroy(gameObject);return;}transform.position=b;if(age>Lifetime)Destroy(gameObject);
  }
 }
}
