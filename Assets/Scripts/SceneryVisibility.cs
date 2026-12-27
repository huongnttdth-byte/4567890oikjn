using System.Collections.Generic;
using UnityEngine;
namespace CuuThien {
 // Distant decorative foliage is culled without changing collision or gameplay.
 public sealed class SceneryVisibility : MonoBehaviour {
  Game game; float next; readonly List<Renderer> details=new List<Renderer>();
  public void Init(Game g){game=g;foreach(var r in GetComponentsInChildren<Renderer>()){string n=r.gameObject.name;if(n=="Pine crown"||n=="Trunk"||n=="Branch"||n=="Gilt capital"||n=="Jade lantern base"||n=="Lantern pole"||n=="Spirit lantern"||n=="Cloud sea"||n=="Cloud bank")details.Add(r);}}
  void Update(){if(!game||!game.Ready||!game.player||Time.unscaledTime<next)return;next=Time.unscaledTime+.6f;float max=new[]{180f,350f,650f,1100f}[Mathf.Clamp(game.data.quality,0,3)];Vector3 p=game.player.transform.position;foreach(var r in details){if(!r)continue;float range=r.gameObject.name.StartsWith("Cloud")?max*3:max;bool show=(r.bounds.center-p).sqrMagnitude<range*range;if(r.enabled!=show)r.enabled=show;}}
 }
}
